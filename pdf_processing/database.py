
import sqlite3
import hashlib
import json
from pathlib import Path


# Store PDF processing data separately from the billing database.
DB_PATH = Path(__file__).parent / "processed_reports.db"


def get_file_hash(pdf_path):
    # Generate a unique fingerprint for the PDF file.
    sha256 = hashlib.sha256()

    with open(pdf_path, "rb") as file:
        for chunk in iter(lambda: file.read(4096), b""):
            sha256.update(chunk)

    return sha256.hexdigest()


def initialize_database():
    # Create the database and required tables.
    with sqlite3.connect(DB_PATH) as connection:
        connection.execute("""
            CREATE TABLE IF NOT EXISTS reports (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                file_hash TEXT UNIQUE NOT NULL,
                business_date TEXT NOT NULL,
                outlet TEXT NOT NULL,
                category TEXT NOT NULL,
                exported TEXT NOT NULL,
                total_rows INTEGER NOT NULL,
                total_quantity INTEGER NOT NULL,
                total_sales REAL NOT NULL
            )
        """)

        connection.execute("""
            CREATE TABLE IF NOT EXISTS report_sales (
                id INTEGER PRIMARY KEY AUTOINCREMENT,
                report_id INTEGER NOT NULL,
                item TEXT NOT NULL,
                quantity INTEGER NOT NULL,
                unit_price REAL NOT NULL,
                amount REAL NOT NULL,
                FOREIGN KEY (report_id) REFERENCES reports(id)
            )
        """)


def save_report(pdf_path, report_data):
    # Never store reports that have not passed validation.
    if report_data.get("status") != "VALID":
        raise ValueError("Cannot store an invalid report.")

    # Identify the PDF so the same file cannot be stored twice.
    file_hash = get_file_hash(pdf_path)

    with sqlite3.connect(DB_PATH) as connection:
        # Check whether this exact PDF was already processed.
        existing = connection.execute(
            "SELECT id FROM reports WHERE file_hash = ?",
            (file_hash,)
        ).fetchone()

        if existing:
            return "DUPLICATE: Report already processed."

        totals = report_data["totals"]

        # Save the report metadata and validated totals.
        cursor = connection.execute("""
            INSERT INTO reports (
                file_hash, business_date, outlet, category,
                exported, total_rows, total_quantity, total_sales
            )
            VALUES (?, ?, ?, ?, ?, ?, ?, ?)
        """, (
            file_hash,
            report_data["business_date"],
            report_data["outlet"],
            report_data["category"],
            report_data["exported"],
            totals["rows"],
            totals["quantity"],
            totals["sales"]
        ))

        report_id = cursor.lastrowid

        # Save each extracted sales record.
        connection.executemany("""
            INSERT INTO report_sales (
                report_id, item, quantity, unit_price, amount
            )
            VALUES (?, ?, ?, ?, ?)
        """, [
            (
                report_id,
                sale["item"],
                sale["quantity"],
                sale["unit_price"],
                sale["amount"]
            )
            for sale in report_data["sales"]
        ])

    return "SUCCESS: Validated report stored."


if __name__ == "__main__":
    # Initialize the separate reporting database.
    initialize_database()

    print(f"Database ready: {DB_PATH}")
