
from pathlib import Path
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


@app.get("/")
def home():
    """Serve the visual owner dashboard."""
    if not HTML_PATH.exists():
        return {"status": "ERROR", "message": "Dashboard HTML file not found"}

    return FileResponse(HTML_PATH)


@app.get("/health")
def health():
    """Check database connectivity."""
    try:
        connection = get_connection()
        connection.execute("SELECT 1")
        connection.close()

        return {"status": "SUCCESS", "database": "Connected"}

    except Exception as error:
        return {"status": "ERROR", "message": str(error)}


@app.get("/dashboard")
def get_dashboard():
    """Return the latest processed report and item breakdown."""
    connection = get_connection()

    try:
        report = connection.execute(
            """
            SELECT *
            FROM reports
            ORDER BY id DESC
            LIMIT 1
            """
        ).fetchone()

        if report is None:
            return {"status": "ERROR", "message": "No processed reports found"}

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
