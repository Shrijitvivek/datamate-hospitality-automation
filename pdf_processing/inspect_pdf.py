from pypdf import PdfReader

# Path to the latest PDF exported by the sample application.
pdf_path = r"C:\Users\infocreon\Desktop\Datamate-Hospitality-Automation\pdf_processing\invalid_test.pdf"

# Open the PDF.
reader = PdfReader(pdf_path)

# Print the number of pages.
print(f"Total pages: {len(reader.pages)}")

# Extract and display text from every page.
for page_number, page in enumerate(reader.pages, start=1):
    print(f"\n--- PAGE {page_number} ---")
    print(page.extract_text())