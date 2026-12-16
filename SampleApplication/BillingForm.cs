
using System; // Provides dates, unique IDs and event handling.
using System.Drawing; // Provides positions, sizes and fonts.
using System.Globalization; // Provides safe number formatting.
using System.Windows.Forms; // Provides Windows Forms controls.
using Microsoft.Data.Sqlite; // Provides SQLite database access.

namespace HospitalityDemo
{
    public class BillingForm : Form
    {
        private DateTimePicker businessDatePicker;
        private ComboBox outletComboBox;
        private TextBox itemTextBox;
        private ComboBox categoryComboBox;
        private NumericUpDown quantityInput;
        private NumericUpDown unitPriceInput;
        private Label amountLabel;

        public BillingForm()
        {
            // Configure the billing window.
            Text = "Post New Bill";
            Size = new Size(500, 520);
            StartPosition = FormStartPosition.CenterScreen;

            // Business date field. Defaults to the demo date.
            AddLabel("Business Date:", 40, 40);

            businessDatePicker = new DateTimePicker();
            businessDatePicker.Location = new Point(190, 35);
            businessDatePicker.Width = 220;
            businessDatePicker.Format = DateTimePickerFormat.Short;
            businessDatePicker.Value = new DateTime(2026, 12, 11);
            Controls.Add(businessDatePicker);

            // Outlet selection.
            AddLabel("Outlet:", 40, 90);

            outletComboBox = new ComboBox();
            outletComboBox.Location = new Point(190, 85);
            outletComboBox.Width = 220;
            outletComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            outletComboBox.Items.AddRange(new object[]
            {
                "Bar",
                "Restaurant"
            });
            outletComboBox.SelectedIndex = 0;
            Controls.Add(outletComboBox);

            // Item name field.
            AddLabel("Item:", 40, 140);

            itemTextBox = new TextBox();
            itemTextBox.Location = new Point(190, 135);
            itemTextBox.Width = 220;
            Controls.Add(itemTextBox);

            // Category selection.
            AddLabel("Category:", 40, 190);

            categoryComboBox = new ComboBox();
            categoryComboBox.Location = new Point(190, 185);
            categoryComboBox.Width = 220;
            categoryComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
            categoryComboBox.Items.AddRange(new object[]
            {
                "Spirits",
                "Beer",
                "Food"
            });
            categoryComboBox.SelectedIndex = 0;
            Controls.Add(categoryComboBox);

            // Quantity input.
            AddLabel("Quantity:", 40, 240);

            quantityInput = new NumericUpDown();
            quantityInput.Location = new Point(190, 235);
            quantityInput.Width = 220;
            quantityInput.Minimum = 1;
            quantityInput.Maximum = 100000;
            quantityInput.Value = 1;
            Controls.Add(quantityInput);

            // Unit price input.
            AddLabel("Unit Price (₹):", 40, 290);

            unitPriceInput = new NumericUpDown();
            unitPriceInput.Location = new Point(190, 285);
            unitPriceInput.Width = 220;
            unitPriceInput.Minimum = 0;
            unitPriceInput.Maximum = 1000000;
            unitPriceInput.DecimalPlaces = 2;
            unitPriceInput.Value = 300;
            unitPriceInput.ValueChanged += (sender, e) => UpdateAmount();
            Controls.Add(unitPriceInput);

            // Display the automatically calculated total.
            AddLabel("Total Amount:", 40, 340);

            amountLabel = new Label();
            amountLabel.Location = new Point(190, 340);
            amountLabel.AutoSize = true;
            amountLabel.Font = new Font("Arial", 11, FontStyle.Bold);
            Controls.Add(amountLabel);

            quantityInput.ValueChanged += (sender, e) => UpdateAmount();

            // Create the Post Bill button.
            Button postButton = new Button();
            postButton.Text = "Post Bill";
            postButton.Location = new Point(190, 390);
            postButton.Size = new Size(120, 40);
            postButton.Click += (sender, e) => PostBill();
            Controls.Add(postButton);

            // Show the initial calculated amount.
            UpdateAmount();
        }

        // Creates and adds a label to the billing screen.
        private void AddLabel(string text, int x, int y)
        {
            Label label = new Label();
            label.Text = text;
            label.Location = new Point(x, y);
            label.AutoSize = true;
            Controls.Add(label);
        }

        // Calculates the total whenever quantity or price changes.
        private void UpdateAmount()
        {
            decimal total = quantityInput.Value * unitPriceInput.Value;
            amountLabel.Text = "₹" + total.ToString("N2", CultureInfo.InvariantCulture);
        }

        // Saves the bill as a new record in the shared SQLite database.
        private void PostBill()
        {
            // Check that an item name has been entered.
            if (string.IsNullOrWhiteSpace(itemTextBox.Text))
            {
                MessageBox.Show("Please enter an item name.");
                return;
            }

            // Read the billing details.
            string billId = Guid.NewGuid().ToString();
            string businessDate = businessDatePicker.Value.ToString("yyyy-MM-dd");
            string outlet = outletComboBox.Text;
            string item = itemTextBox.Text.Trim();
            string category = categoryComboBox.Text;
            int quantity = (int)quantityInput.Value;
            decimal unitPrice = unitPriceInput.Value;
            decimal amount = quantity * unitPrice;
            string createdAt = DateTimeOffset.Now.ToString("O");

            try
            {
                // Open the same database used by the reporting screen.
                using (SqliteConnection connection =
                    new SqliteConnection("Data Source=hospitality.db"))
                {
                    connection.Open();

                    // Insert the bill using parameters to avoid SQL injection.
                    string sql = @"
                        INSERT INTO Sales
                        (BillId, BusinessDate, Outlet, Item, Category,
                         Quantity, UnitPrice, Amount, CreatedAt)
                        VALUES
                        (@BillId, @BusinessDate, @Outlet, @Item, @Category,
                         @Quantity, @UnitPrice, @Amount, @CreatedAt);";

                    using (SqliteCommand command =
                        new SqliteCommand(sql, connection))
                    {
                        command.Parameters.AddWithValue("@BillId", billId);
                        command.Parameters.AddWithValue("@BusinessDate", businessDate);
                        command.Parameters.AddWithValue("@Outlet", outlet);
                        command.Parameters.AddWithValue("@Item", item);
                        command.Parameters.AddWithValue("@Category", category);
                        command.Parameters.AddWithValue("@Quantity", quantity);
                        command.Parameters.AddWithValue("@UnitPrice", unitPrice);
                        command.Parameters.AddWithValue("@Amount", amount);
                        command.Parameters.AddWithValue("@CreatedAt", createdAt);

                        command.ExecuteNonQuery();
                    }
                }

                // Confirm that the bill was saved.
                MessageBox.Show(
                    "Bill posted successfully!\n\n" +
                    "Item: " + item + "\n" +
                    "Quantity: " + quantity + "\n" +
                    "Total: ₹" + amount.ToString("N2"),
                    "Bill Saved"
                );

                // Clear the item field for the next bill.
                itemTextBox.Clear();
                quantityInput.Value = 1;
                unitPriceInput.Value = 300;
                UpdateAmount();
            }
            catch (Exception ex)
            {
                // Display database errors instead of silently losing the bill.
                MessageBox.Show(
                    "Unable to save the bill.\n" + ex.Message,
                    "Database Error"
                );
            }
        }
    }
}
