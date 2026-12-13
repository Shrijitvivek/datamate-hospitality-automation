
using System; // Provides basic features such as events and common data types.
using System.Drawing; // Provides tools for sizes, positions, fonts and colours.
using System.Windows.Forms; // Provides Windows Forms controls such as buttons and textboxes.

namespace HospitalityDemo // Groups the classes belonging to our application.
{
    public partial class Form1 : Form // Creates our main window using the Windows Form class.
    {
        public Form1() // Constructor: runs automatically when Form1 is created.
        {
            InitializeComponent(); // Initializes the form and its default components.

            Text = "Hospitality Reporting System"; // Sets the window title.
            Size = new Size(500, 350); // Sets window width to 500 and height to 350 pixels.
            StartPosition = FormStartPosition.CenterScreen; // Opens the window in the centre of the screen.

            Label title = new Label(); // Creates a label to display the application title.
            title.Text = "Hospitality Reporting System"; // Sets the text displayed in the label.
            title.Font = new Font("Arial", 16, FontStyle.Bold); // Sets the font, size and bold style.
            title.Location = new Point(90, 40); // Sets the label's position (X = 90, Y = 40).
            title.AutoSize = true; // Automatically adjusts the label size to fit its text.

            Label userLabel = new Label(); // Creates a label for the username field.
            userLabel.Text = "Username:"; // Sets the label text.
            userLabel.Location = new Point(80, 120); // Sets the label position.
            userLabel.AutoSize = true; // Adjusts the label size to fit the text.

            TextBox username = new TextBox(); // Creates a textbox where the user enters a username.
            username.Name = "username"; // Gives the textbox an internal name.
            username.Location = new Point(180, 115); // Sets the textbox position.
            username.Width = 200; // Sets the textbox width to 200 pixels.

            Label passwordLabel = new Label(); // Creates a label for the password field.
            passwordLabel.Text = "Password:"; // Sets the label text.
            passwordLabel.Location = new Point(80, 170); // Sets the label position.
            passwordLabel.AutoSize = true; // Adjusts the label size to fit the text.

            TextBox password = new TextBox(); // Creates a textbox for entering the password.
            password.Name = "password"; // Gives the textbox an internal name.
            password.Location = new Point(180, 165); // Sets the textbox position.
            password.Width = 200; // Sets the textbox width.
            password.UseSystemPasswordChar = true; // Hides the password characters while typing.

            Button loginButton = new Button(); // Creates a login button.
            loginButton.Text = "Login"; // Sets the text displayed on the button.
            loginButton.Location = new Point(180, 220); // Sets the button position.
            loginButton.Width = 100; // Sets the button width.

            // This code runs when the user clicks the Login button.
            loginButton.Click += (sender, e) =>
            {
                // Checks whether both entered values match our demo credentials.
                if (username.Text == "admin" &&
                    password.Text == "admin123")
                {
                    // Displays a message if the credentials are correct.
                    MessageBox.Show("Login successful!");

                    MainForm dashboard = new MainForm();
                    dashboard.Show();
                    
                    this.Hide();
                }
                else
                {
                    // Displays a message if either value is incorrect.
                    MessageBox.Show("Invalid username or password.");
                }
            };

            Controls.Add(title); // Adds the title label to the window.
            Controls.Add(userLabel); // Adds the username label to the window.
            Controls.Add(username); // Adds the username textbox to the window.
            Controls.Add(passwordLabel); // Adds the password label to the window.
            Controls.Add(password); // Adds the password textbox to the window.
            Controls.Add(loginButton); // Adds the login button to the window.
        }
    }
}
