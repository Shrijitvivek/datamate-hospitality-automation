
using QuestPDF.Fluent; // Provides PDF document creation methods.
using QuestPDF.Helpers; // Provides PDF colours and styling.
using QuestPDF.Infrastructure; // Provides PDF configuration and container types.
using Microsoft.Data.Sqlite; // Provides SQLite database connectivity.
using System; // Provides date and decimal data types.
using System.Collections.Generic; // Allows storing multiple sales records.
using System.Drawing; // Provides positions, fonts and colours.
using System.Windows.Forms; // Provides Windows Forms controls.
using DrawingSize = System.Drawing.Size; // Avoids a naming conflict with QuestPDF.

namespace HospitalityDemo // Groups the application classes.
{
    public class BarSalesForm : Form // Creates the Bar Sales Report window.
    {
        private class SalesRecord // Represents one sales record.
        {
            public DateTime Date; // Stores the business date.
            public string Outlet = string.Empty; // Stores the outlet.
            public string Category = string.Empty; // Stores the category.
            public string Item = string.Empty; // Stores the item name.
            public int Quantity; // Stores the quantity sold.
            public decimal UnitPrice; // Stores the unit price.
        }

        // Stores sales records loaded from the SQLite database.
        private List<SalesRecord> salesData = new List<SalesRecord>();

        // Loads all sales records from SQLite whenever the report is generated.
        private void LoadSalesData()
        {
            salesData.Clear(); // Removes previously loaded records.

            // Opens a connection to the existing hospitality database.
            using var connection = new SqliteConnection("Data Source=hospitality.db");
            connection.Open();

            // Reads all stored sales records.
            string query = @"
                SELECT BusinessDate, Outlet, Category, Item, Quantity, UnitPrice
                FROM Sales
                ORDER BY Id;";

            using var command = new SqliteCommand(query, connection);
            using var reader = command.ExecuteReader();

            // Converts each database row into a SalesRecord object.
            while (reader.Read())
            {
                salesData.Add(new SalesRecord
                {
                    Date = DateTime.Parse(reader.GetString(0)), // Reads business date.
                    Outlet = reader.GetString(1), // Reads outlet.
                    Category = reader.GetString(2), // Reads category.
                    Item = reader.GetString(3), // Reads item name.
                    Quantity = reader.GetInt32(4), // Reads quantity.
                    UnitPrice = Convert.ToDecimal(reader.GetDouble(5)) // Reads unit price.
                });
            }
        }

        public BarSalesForm() // Runs when the report window opens.
        {
            QuestPDF.Settings.License = LicenseType.Community; // Selects the QuestPDF Community licence.
            Text = "Bar Sales Report"; // Sets the window title.
            Size = new DrawingSize(850, 650); // Sets the window dimensions.
            StartPosition = FormStartPosition.CenterScreen; // Centres the window.

            Label title = new Label(); // Creates the report heading.
            title.Text = "Bar Sales Report"; // Sets the heading text.
            title.Font = new Font("Arial", 20, FontStyle.Bold); // Makes the heading bold.
            title.Location = new Point(300, 20); // Sets the heading position.
            title.AutoSize = true; // Fits the label to its text.

            Label fromLabel = new Label(); // Creates the From Date label.
            fromLabel.Text = "From Date:"; // Sets its text.
            fromLabel.Location = new Point(40, 90); // Sets its position.
            fromLabel.AutoSize = true; // Fits the label to its text.

            DateTimePicker fromDate = new DateTimePicker(); // Creates the start-date picker.
            fromDate.Name = "fromDate"; // Sets its automation-friendly name.
            fromDate.Location = new Point(130, 85); // Sets its position.
            fromDate.Value = new DateTime(2026, 12, 11); // Sets the default date.

            Label toLabel = new Label(); // Creates the To Date label.
            toLabel.Text = "To Date:"; // Sets its text.
            toLabel.Location = new Point(420, 90); // Sets its position.
            toLabel.AutoSize = true; // Fits the label to its text.

            DateTimePicker toDate = new DateTimePicker(); // Creates the end-date picker.
            toDate.Name = "toDate"; // Sets its automation-friendly name.
            toDate.Location = new Point(490, 85); // Sets its position.
            toDate.Value = new DateTime(2026, 12, 11); // Sets the default date.

            Label outletLabel = new Label(); // Creates the Outlet label.
            outletLabel.Text = "Outlet:"; // Sets its text.
            outletLabel.Location = new Point(40, 145); // Sets its position.
            outletLabel.AutoSize = true; // Fits the label to its text.

            ComboBox outlet = new ComboBox(); // Creates the Outlet dropdown.
            outlet.Name = "outlet"; // Sets its automation-friendly name.
            outlet.Location = new Point(130, 140); // Sets its position.
            outlet.Width = 200; // Sets dropdown width.
            outlet.DropDownStyle = ComboBoxStyle.DropDownList; // Allows selection only.
            outlet.Items.AddRange(new string[] { "Bar", "Restaurant" }); // Adds outlet choices.
            outlet.SelectedIndex = 0; // Selects Bar by default.

            Label categoryLabel = new Label(); // Creates the Category label.
            categoryLabel.Text = "Category:"; // Sets its text.
            categoryLabel.Location = new Point(420, 145); // Sets its position.
            categoryLabel.AutoSize = true; // Fits the label to its text.

            ComboBox category = new ComboBox(); // Creates the Category dropdown.
            category.Name = "category"; // Sets its automation-friendly name.
            category.Location = new Point(490, 140); // Sets its position.
            category.Width = 200; // Sets dropdown width.
            category.DropDownStyle = ComboBoxStyle.DropDownList; // Allows selection only.
            category.Items.AddRange(new string[] { "All", "Spirits", "Beer", "Food" }); // Adds category choices.
            category.SelectedIndex = 0; // Selects All by default.

            Button generateButton = new Button(); // Creates the Generate Report button.
            generateButton.Name = "generateButton"; // Sets its automation-friendly name.
            generateButton.Text = "Generate Report"; // Sets its text.
            generateButton.Location = new Point(250, 195); // Sets its position.
            generateButton.Size = new DrawingSize(160, 40); // Sets its dimensions.

            Button exportButton = new Button(); // Creates the Export PDF button.
            exportButton.Name = "exportPdfButton"; // Sets its automation-friendly name.
            exportButton.Text = "Export PDF"; // Sets its text.
            exportButton.Location = new Point(430, 195); // Positions it beside Generate Report.
            exportButton.Size = new DrawingSize(140, 40); // Sets its dimensions.
            exportButton.Enabled = false; // Disables export until a report is generated.

            DataGridView preview = new DataGridView(); // Creates the report preview table.
            preview.Name = "reportPreview"; // Sets its automation-friendly name.
            preview.Location = new Point(40, 260); // Sets its position.
            preview.Size = new DrawingSize(750, 230); // Sets its dimensions.
            preview.ReadOnly = true; // Prevents editing report data.
            preview.AllowUserToAddRows = false; // Prevents adding rows manually.
            preview.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; // Fits columns to the table.

            preview.Columns.Add("Item", "Item"); // Adds the Item column.
            preview.Columns.Add("Quantity", "Quantity"); // Adds the Quantity column.
            preview.Columns.Add("UnitPrice", "Unit Price (INR)"); // Adds the Unit Price column.
            preview.Columns.Add("Amount", "Amount (INR)"); // Adds the Amount column.

            Label summary = new Label(); // Creates the report totals label.
            summary.Name = "summary"; // Sets its automation-friendly name.
            summary.Location = new Point(40, 510); // Sets its position.
            summary.Font = new Font("Arial", 11, FontStyle.Bold); // Makes the summary bold.
            summary.AutoSize = true; // Fits the label to its text.

            generateButton.Click += (sender, e) => // Runs when Generate Report is clicked.
            {
                if (fromDate.Value.Date > toDate.Value.Date) // Checks whether the dates are reversed.
                {
                    MessageBox.Show("From Date cannot be after To Date."); // Displays a validation message.
                    return; // Stops report generation.
                }

                try // Handles database loading errors.
                {
                    LoadSalesData(); // Loads the latest records from SQLite.
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Unable to load sales data: " + ex.Message);
                    return; // Stops report generation if database loading fails.
                }

                preview.Rows.Clear(); // Clears the previous report.

                int totalQuantity = 0; // Starts the quantity total at zero.
                decimal totalAmount = 0m; // Starts the sales total at zero.
                int rowCount = 0; // Starts the row count at zero.

                foreach (SalesRecord record in salesData) // Checks every sales record.
                {
                    bool dateMatches = record.Date.Date >= fromDate.Value.Date && record.Date.Date <= toDate.Value.Date; // Checks the date range.
                    bool outletMatches = record.Outlet == outlet.Text; // Checks the selected outlet.
                    bool categoryMatches = category.Text == "All" || record.Category == category.Text; // Checks the selected category.

                    if (dateMatches && outletMatches && categoryMatches) // Keeps records matching all filters.
                    {
                        decimal amount = record.Quantity * record.UnitPrice; // Calculates the sales amount.
                        preview.Rows.Add(record.Item, record.Quantity, record.UnitPrice.ToString("N2"), amount.ToString("N2")); // Adds the record to the preview.
                        totalQuantity += record.Quantity; // Adds to the quantity total.
                        totalAmount += amount; // Adds to the sales total.
                        rowCount++; // Increases the row count.
                    }
                }

                summary.Text = "Rows: " + rowCount + "    Total Quantity: " + totalQuantity + "    Total Sales: INR " + totalAmount.ToString("N2"); // Displays report totals.
                exportButton.Enabled = true; // Enables PDF export after generating the report.
            };

            exportButton.Click += (sender, e) => // Runs when Export PDF is clicked.
            {
                using (SaveFileDialog saveDialog = new SaveFileDialog()) // Opens the save-file dialog.
                {
                    saveDialog.Filter = "PDF Files (*.pdf)|*.pdf"; // Allows PDF files only.
                    saveDialog.FileName = "BarSalesReport.pdf"; // Sets the default filename.
                    saveDialog.Title = "Save Bar Sales Report"; // Sets the dialog title.

                    if (saveDialog.ShowDialog() == DialogResult.OK) // Checks whether the user selected Save.
                    {
                        try // Handles possible PDF export errors.
                        {
                            int totalQuantity = 0; // Starts the exported quantity total.
                            decimal totalAmount = 0m; // Starts the exported sales total.

                            foreach (DataGridViewRow row in preview.Rows) // Reads the visible report rows.
                            {
                                totalQuantity += Convert.ToInt32(row.Cells[1].Value); // Adds the row quantity.
                                totalAmount += Convert.ToDecimal(row.Cells[3].Value); // Adds the row amount.
                            }

                            Document.Create(document => document.Page(page => // Creates the PDF document and page.
                            {
                                page.Margin(30); // Sets page margins.

                                page.Header().Column(header => // Creates the PDF heading.
                                {
                                    header.Item().Text("DATAMATE HOSPITALITY - DEMO").Bold().FontSize(16); // Adds the demo property name.
                                    header.Item().Text("Bar Sales Report").Bold().FontSize(20); // Adds the report title.
                                    header.Item().Text("SYNTHETIC TEST DATA").Bold().FontColor(Colors.Red.Medium); // Marks the data as synthetic.
                                });

                                page.Content().PaddingVertical(15).Column(column => // Creates the PDF body.
                                {
                                    column.Item().Text("Business Date: " + fromDate.Value.ToString("dd MMM yyyy") + " to " + toDate.Value.ToString("dd MMM yyyy")); // Adds the date range.
                                    column.Item().Text("Outlet: " + outlet.Text + "    Category: " + category.Text); // Adds selected filters.
                                    column.Item().Text("Exported: " + DateTimeOffset.Now.ToString("dd MMM yyyy HH:mm:ss zzz")); // Adds export timestamp and offset.
                                    column.Item().Text("Timezone: " + TimeZoneInfo.Local.DisplayName); // Adds the local timezone.

                                    column.Item().PaddingVertical(10).Table(table => // Creates the sales table.
                                    {
                                        table.ColumnsDefinition(columns => // Defines the table columns.
                                        {
                                            columns.RelativeColumn(3); // Sets Item column width.
                                            columns.RelativeColumn(1); // Sets Quantity column width.
                                            columns.RelativeColumn(2); // Sets Unit Price column width.
                                            columns.RelativeColumn(2); // Sets Amount column width.
                                        });

                                        table.Header(header => // Creates the table headings.
                                        {
                                            header.Cell().Element(CellStyle).Text("Item").Bold(); // Adds Item heading.
                                            header.Cell().Element(CellStyle).Text("Quantity").Bold(); // Adds Quantity heading.
                                            header.Cell().Element(CellStyle).Text("Unit Price (INR)").Bold(); // Adds Unit Price heading.
                                            header.Cell().Element(CellStyle).Text("Amount (INR)").Bold(); // Adds Amount heading.
                                        });

                                        foreach (DataGridViewRow row in preview.Rows) // Reads each visible report row.
                                        {
                                            table.Cell().Element(CellStyle).Text(row.Cells[0].Value?.ToString() ?? ""); // Adds item name.
                                            table.Cell().Element(CellStyle).Text(row.Cells[1].Value?.ToString() ?? ""); // Adds quantity.
                                            table.Cell().Element(CellStyle).Text(row.Cells[2].Value?.ToString() ?? ""); // Adds unit price.
                                            table.Cell().Element(CellStyle).Text(row.Cells[3].Value?.ToString() ?? ""); // Adds amount.
                                        }
                                    });

                                    column.Item().PaddingTop(10).Text("Rows: " + preview.Rows.Count + "    Total Quantity: " + totalQuantity + "    Total Sales: INR " + totalAmount.ToString("N2")).Bold(); // Adds report totals.
                                });

                                page.Footer().AlignCenter().Text(text => // Creates the PDF footer.
                                {
                                    text.Span("Page "); // Adds the page label.
                                    text.CurrentPageNumber(); // Adds the current page number.
                                    text.Span(" of "); // Adds the page separator.
                                    text.TotalPages(); // Adds the total page count.
                                });
                            })).GeneratePdf(saveDialog.FileName); // Generates and saves the PDF.

                            MessageBox.Show("PDF exported successfully!"); // Confirms successful export.
                        }
                        catch (Exception ex) // Catches PDF export errors.
                        {
                            MessageBox.Show("PDF export failed: " + ex.Message); // Displays the error.
                        }
                    }
                }
            };

            Controls.Add(title); // Adds the report heading.
            Controls.Add(fromLabel); // Adds the From Date label.
            Controls.Add(fromDate); // Adds the start-date picker.
            Controls.Add(toLabel); // Adds the To Date label.
            Controls.Add(toDate); // Adds the end-date picker.
            Controls.Add(outletLabel); // Adds the Outlet label.
            Controls.Add(outlet); // Adds the Outlet dropdown.
            Controls.Add(categoryLabel); // Adds the Category label.
            Controls.Add(category); // Adds the Category dropdown.
            Controls.Add(generateButton); // Adds the Generate Report button.
            Controls.Add(exportButton); // Adds the Export PDF button.
            Controls.Add(preview); // Adds the report preview table.
            Controls.Add(summary); // Adds the totals summary.
        }

        private static IContainer CellStyle(IContainer container) // Defines the PDF table cell style.
        {
            return container.Border(1).BorderColor(Colors.Grey.Lighten2).Padding(5); // Adds borders and spacing.
        }
    }
}
