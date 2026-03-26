/*
 *      Project Name:     BMI Calculator
 *      Author:           Hezekiah Cua
 *      Date:             December 2025
 *      Description:      A calculator that computes a user's BMI 
*/

using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace BMICalculator
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            // Opens the app at the center of the screen
            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;

         
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Get the values entered by the user
                string username = txtUsername.Text.Trim();
                string password = txtPassword.Password.Trim();

                // Validations

                // Checks if the entered value is empty
                if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
                {
                    MessageBox.Show("Please enter both username and password.");
                    return;
                }

                // Check if the values matches the master password
                if (username == "officialtrainee" && password == "behealthy2025")
                {
                    // If the login credential matches, it will open the BMI app window
                    BmiWindow bmiWindow = new BmiWindow();
                    bmiWindow.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Invalid username or password.");
                }
            }

            // Checks for any other type of errors
            catch (Exception ex)            
            {
                
                MessageBox.Show("Something went wrong. Please try again.");
               
            }
        }

        // Clears the forms
        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            txtPassword.Clear();
            txtUsername.Clear();
        }

        // Closes the app
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}