
import re
import json
from pathlib import Path
from pypdf import PdfReader

# Import the reporting database functions.
from database import initialize_database, save_report


def process_pdf(pdf_path):
    # Check whether the PDF exists.
    if not Path(pdf_path).is_file():
        raise FileNotFoundError(f"PDF not found: {pdf_path}")

    # Read all text from the PDF.
    reader = PdfReader(pdf_path)
    text = "\n".join(page.extract_text() or "" for page in reader.pages)

    # Reject PDFs with no readable text.
    if not text.strip():
        raise ValueError("PDF contains no readable text.")

    # Check that this is the expected report.
    if "Bar Sales Report" not in text:
        raise ValueError("Invalid report: Bar Sales Report not found.")

    # Extract report metadata.
    business_date = re.search(r"Business Date:\s*(.+)", text)
    outlet = re.search(r"Outlet:\s*(\S+)", text)
    category = re.search(r"Category:\s*(\S+)", text)
    exported = re.search(r"Exported:\s*(.+)", text)

    # Ensure required metadata exists.
    if not all([business_date, outlet, category, exported]):
        raise ValueError("Missing required report metadata.")

    # Extract individual sales rows.
    sales = []
    row_pattern = re.compile(
        r"^(.+?)\s+(\d+)\s+([\d,]+\.\d{2})\s+([\d,]+\.\d{2})$"
    )

    for line in text.splitlines():
        match = row_pattern.match(line.strip())

        if match:
            item, quantity, unit_price, amount = match.groups()

            # Convert extracted values into numeric types.
            quantity = int(quantity)
            unit_price = float(unit_price.replace(",", ""))
            amount = float(amount.replace(",", ""))

            # Validate each sales row.
            if quantity <= 0 or unit_price < 0 or amount < 0:
                raise ValueError(f"Invalid sales row: {line}")

            # Check whether the amount matches quantity times price.
            if round(quantity * unit_price, 2) != round(amount, 2):
                raise ValueError(f"Amount mismatch: {line}")

            # Add the validated item to the sales list.
            sales.append({
                "item": item.strip(),
                "quantity": quantity,
                "unit_price": unit_price,
                "amount": amount
            })

    # Extract the totals printed in the PDF.
    totals = re.search(
        r"Rows:\s*(\d+)\s+Total Quantity:\s*(\d+)\s+"
        r"Total Sales:\s*INR\s*([\d,]+\.\d{2})",
        text
    )

    if not totals:
        raise ValueError("Report totals are missing or invalid.")

    # Read the reported totals.
    reported_rows = int(totals.group(1))
    reported_quantity = int(totals.group(2))
    reported_sales = float(totals.group(3).replace(",", ""))

    # Independently calculate totals from extracted records.
    calculated_rows = len(sales)
    calculated_quantity = sum(row["quantity"] for row in sales)
    calculated_sales = round(sum(row["amount"] for row in sales), 2)

    # Compare calculated values against the PDF totals.
    if calculated_rows != reported_rows:
        raise ValueError("Row count validation failed.")

    if calculated_quantity != reported_quantity:
        raise ValueError("Quantity validation failed.")

    if calculated_sales != round(reported_sales, 2):
        raise ValueError("Sales total validation failed.")

    # Build the structured report result.
    result = {
        "status": "VALID",
        "business_date": business_date.group(1).strip(),
        "outlet": outlet.group(1),
        "category": category.group(1),
        "exported": exported.group(1).strip(),
        "sales": sales,
        "totals": {
            "rows": calculated_rows,
            "quantity": calculated_quantity,
            "sales": calculated_sales
        }
    }

    return result


if __name__ == "__main__":
    # Select the valid fourth sample PDF.
    pdf_path = r"C:\Users\infocreon\Downloads\BarSalesReport_20261215_143219.pdf"

    try:
        # Create the reporting database and its tables.
        initialize_database()

        # Extract and validate the PDF.
        result = process_pdf(pdf_path)

        # Display the extracted report.
        print(json.dumps(result, indent=4))

        # Save the validated report and prevent duplicate processing.
        save_result = save_report(pdf_path, result)
        print(f"\n{save_result}")

    except Exception as error:
        # Display any processing or storage error.
        print(f"\nPDF PROCESSING FAILED: {error}")
