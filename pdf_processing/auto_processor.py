
import time
import json
import msvcrt
from pathlib import Path

from process_pdf import process_pdf
from database import initialize_database, save_report


# Read the same configuration used by UiPath.
PROJECT_DIR = Path(__file__).resolve().parent.parent
CONFIG_PATH = PROJECT_DIR / "UiPathAutomation" / "config.json"

with open(CONFIG_PATH, "r", encoding="utf-8-sig") as file:
    config = json.load(file)

PDF_FOLDER = Path(config["output_folder"])

# Track successfully processed or permanently invalid files.
processed_files = {}

# Prevent multiple processor instances.
LOCK_PATH = Path(__file__).parent / "processor.lock"


def acquire_lock():
    """Allow only one PDF processor instance at a time."""

    lock_file = open(LOCK_PATH, "a+b")

    if LOCK_PATH.stat().st_size == 0:
        lock_file.write(b"0")
        lock_file.flush()

    lock_file.seek(0)

    try:
        msvcrt.locking(lock_file.fileno(), msvcrt.LK_NBLCK, 1)
        return lock_file
    except OSError:
        lock_file.close()
        raise RuntimeError(
            "Another PDF processor is already running."
        )


def get_file_signature(pdf_path):
    """Identify a file by its size and modification time."""

    file_info = pdf_path.stat()
    return file_info.st_size, file_info.st_mtime_ns


def process_new_pdfs():
    """Find and process newly exported PDF reports."""

    for pdf_path in PDF_FOLDER.glob("*.pdf"):

        try:
            first_signature = get_file_signature(pdf_path)

            if first_signature[0] == 0:
                continue

            time.sleep(2)

            second_signature = get_file_signature(pdf_path)

            if first_signature != second_signature:
                continue

            if processed_files.get(pdf_path) == second_signature:
                continue

            print(f"\nPDF detected: {pdf_path.name}")

            result = process_pdf(pdf_path)

            if result.get("status") != "VALID":
                print("Rejected: PDF validation failed.")

                processed_files[pdf_path] = second_signature
                continue

            storage_result = save_report(pdf_path, result)
            print(storage_result)

            if (
                "SUCCESS" in storage_result
                or "DUPLICATE" in storage_result
            ):
                processed_files[pdf_path] = second_signature

            else:
                print("Storage unsuccessful. Will retry.")

        except Exception as error:
            print(f"Processing failed: {pdf_path.name}")
            print(error)
            print("Will retry during the next scan.")


if __name__ == "__main__":

    try:
        if not PDF_FOLDER.is_dir():
            raise RuntimeError(
                f"Configured PDF folder not found: {PDF_FOLDER}"
            )

        processor_lock = acquire_lock()

        initialize_database()

        print("Automatic PDF processor started.")
        print(f"Monitoring folder: {PDF_FOLDER}")
        print("Single processor lock acquired.")

        while True:
            process_new_pdfs()
            time.sleep(5)

    except RuntimeError as error:
        print(error)

    except KeyboardInterrupt:
        print("\nPDF processor stopped.")

    finally:
        if "processor_lock" in locals():
            processor_lock.seek(0)
            msvcrt.locking(
                processor_lock.fileno(),
                msvcrt.LK_UNLCK,
                1
            )
            processor_lock.close()
