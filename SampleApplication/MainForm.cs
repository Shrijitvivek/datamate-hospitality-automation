
using System; // Provides basic C# features.
using System.Drawing; // Provides sizes, positions, fonts and colours.
using System.Windows.Forms; // Provides Windows Forms controls.

namespace HospitalityDemo
{
    public class MainForm : Form
    {
        public MainForm()
        {
            // Configure the dashboard window.
            Text = "Hospitality Reporting System - Dashboard";
            Size = new Size(700, 450);
            StartPosition = FormStartPosition.CenterScreen;

            // Create the dashboard title.
            Label title = new Label();
            title.Text = "Main Dashboard";
            title.Font = new Font("Arial", 20, FontStyle.Bold);
            title.Location = new Point(250, 50);
            title.AutoSize = true;

            // Create the Billing button.
            Button billingButton = new Button();
            billingButton.Text = "Billing";
            billingButton.Location = new Point(280, 130);
            billingButton.Size = new Size(120, 40);

            // Open the billing screen when clicked.
            billingButton.Click += (sender, e) =>
            {
                BillingForm billing = new BillingForm();
                billing.ShowDialog();
            };

            // Create the Reports button.
            Button reportsButton = new Button();
            reportsButton.Text = "Reports";
            reportsButton.Location = new Point(280, 190);
            reportsButton.Size = new Size(120, 40);

            // Open the report screen when clicked.
            reportsButton.Click += (sender, e) =>
            {
                BarSalesForm report = new BarSalesForm();
                report.Show();
            };

            // Create the Logout button.
            Button logoutButton = new Button();
            logoutButton.Text = "Logout";
            logoutButton.Location = new Point(280, 250);
            logoutButton.Size = new Size(120, 40);

            // Restart the application when logging out.
            logoutButton.Click += (sender, e) =>
            {
                Application.Restart();
            };

            // Add all controls to the dashboard.
            Controls.Add(title);
            Controls.Add(billingButton);
            Controls.Add(reportsButton);
            Controls.Add(logoutButton);
        }
    }
}
