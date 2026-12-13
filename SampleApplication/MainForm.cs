using System; // Provides basic C# features.
using System.Drawing; // Provides sizes, positions, fonts and colours.
using System.Windows.Forms; // Provides Windows Forms controls.

namespace HospitalityDemo // Groups our application classes.
{
    public class MainForm : Form // Creates the dashboard window.
    {
        public MainForm() // Runs when the dashboard is created.
        {
            Text = "Hospitality Reporting System - Dashboard"; // Sets window title.
            Size = new Size(700, 450); // Sets window width and height.
            StartPosition = FormStartPosition.CenterScreen; // Centres the window.

            Label title = new Label(); // Creates a title label.
            title.Text = "Main Dashboard"; // Sets the title text.
            title.Font = new Font("Arial", 20, FontStyle.Bold); // Makes the title bold.
            title.Location = new Point(250, 50); // Sets title position.
            title.AutoSize = true; // Adjusts label size automatically.

            Button reportsButton = new Button(); // Creates the Reports button.
            reportsButton.Text = "Reports"; // Sets button text.
            reportsButton.Location = new Point(280, 150); // Sets button position.
            reportsButton.Size = new Size(120, 40); // Sets button dimensions.
            reportsButton.Click += (sender, e) => // Runs when Reports is clicked.
            {
                BarSalesForm report = new BarSalesForm(); // Creates the report window.
                report.Show(); // Opens the report window.
            };

            Button logoutButton = new Button(); // Creates the Logout button.
            logoutButton.Text = "Logout"; // Sets button text.
            logoutButton.Location = new Point(280, 220); // Sets button position.
            logoutButton.Size = new Size(120, 40); // Sets button dimensions.

            logoutButton.Click += (sender, e) => // Runs when Logout is clicked.
            {
                Application.Restart(); // Closes and restarts the application.
            };

            Controls.Add(title); // Adds the title to the dashboard.
            Controls.Add(reportsButton); // Adds the Reports button.
            Controls.Add(logoutButton); // Adds the Logout button.
        }
    }
}
