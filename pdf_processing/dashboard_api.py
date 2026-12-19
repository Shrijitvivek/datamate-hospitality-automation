
from pathlib import Path
from datetime import datetime
import sqlite3

from fastapi import FastAPI
from fastapi.responses import FileResponse

# Project paths
PROJECT_ROOT = Path(__file__).resolve().parent.parent
DB_PATH = Path(__file__).resolve().parent / "processed_reports.db"
HTML_PATH = PROJECT_ROOT / "dashboard" / "index.html"

app = FastAPI(title="Hotel Luminara Dashboard")


def get_connection():
    """Connect to the processed reports database."""
    connection = sqlite3.connect(DB_PATH)
    connection.row_factory = sqlite3.Row
    return connection


def get_export_timestamp(exported):
    """Convert the PDF export time into a comparable timestamp."""

    try:
        return datetime.strptime(
            exported.strip(),
            "%d %b %Y %H:%M:%S %z"
        ).timestamp()

    except (ValueError, TypeError, AttributeError):
        return None


@app.get("/")
def home():
    """Serve the visual owner dashboard."""

    if not HTML_PATH.exists():
        return {
            "status": "ERROR",
            "message": "Dashboard HTML file not found"
        }

    return FileResponse(HTML_PATH)


@app.get("/health")
def health():
    """Check database connectivity."""

    try:
        connection = get_connection()
        connection.execute("SELECT 1")
        connection.close()

        return {
            "status": "SUCCESS",
            "database": "Connected"
        }

    except Exception as error:
        return {
            "status": "ERROR",
            "message": str(error)
        }


@app.get("/dashboard")
def get_dashboard():
    """Return the most recently exported valid report."""

    connection = get_connection()

    try:
        reports = connection.execute(
            "SELECT * FROM reports"
        ).fetchall()

        # Select reports with valid export timestamps.
        valid_reports = []

        for report in reports:
            timestamp = get_export_timestamp(
                report["exported"]
            )

            if timestamp is not None:
                valid_reports.append(
                    (timestamp, report["id"], report)
                )

        if not valid_reports:
            return {
                "status": "ERROR",
                "message": "No reports with valid export timestamps found"
            }

        # Select by actual export time, not insertion order.
        report = max(
            valid_reports,
            key=lambda entry: (entry[0], entry[1])
        )[2]

        sales = connection.execute(
            """
            SELECT item, quantity, amount
            FROM report_sales
            WHERE report_id = ?
            ORDER BY amount DESC
            """,
            (report["id"],)
        ).fetchall()

        return {
            "status": "SUCCESS",
            "business_date": report["business_date"],
            "outlet": report["outlet"],
            "category": report["category"],
            "last_successful_refresh": report["exported"],
            "sales_summary": {
                "total_rows": report["total_rows"],
                "total_quantity": report["total_quantity"],
                "total_sales": report["total_sales"]
            },
            "item_breakdown": [
                {
                    "item": row["item"],
                    "quantity_sold": row["quantity"],
                    "sales_amount": row["amount"]
                }
                for row in sales
            ]
        }

    finally:
        connection.close()
