
import time
from pathlib import Path

from process_pdf import process_pdf
from database import initialize_database, save_report

# Folder where UiPath exports PDF reports.
PDF_FOLDER = Path.home() / "Downloads"

# Track files already checked during this run.
processed_files = set()


def process_new_pdfs():
    """Find and process newly exported PDF reports."""

    for pdf_path in PDF_FOLDER.glob("*.pdf"):

        # Skip files already checked during this run.
        if pdf_path in processed_files:
            continue

        try:
            # Wait until the PDF has finished exporting.
            first_size = pdf_path.stat().st_size
            time.sleep(2)
            second_size = pdf_path.stat().st_size

            if first_size != second_size:
                continue

            print(f"\nNew PDF detected: {pdf_path.name}")

            # Extract and validate PDF data.
            result = process_pdf(pdf_path)

            if result.get("status") != "VALID":
                print("Rejected: PDF validation failed.")
                processed_files.add(pdf_path)
                continue

            # Store the validated report and prevent duplicates.
            storage_result = save_report(pdf_path, result)
            print(storage_result)

            processed_files.add(pdf_path)

        except Exception as error:
            print(f"Processing failed: {pdf_path.name}")
            print(error)
            processed_files.add(pdf_path)


if __name__ == "__main__":
    initialize_database()

    print("Automatic PDF processor started.")
    print(f"Monitoring folder: {PDF_FOLDER}")

    while True:
        process_new_pdfs()
        time.sleep(5)
