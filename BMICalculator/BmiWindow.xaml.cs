/*
 *      Project Name:     BMI Calculator
 *      Author:           Hezekiah Cua
 *      Date:             December 2025
 *      Description:      A calculator that computes a user's BMI 
*/


using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace BMICalculator
{
    public partial class BmiWindow : Window
    {
        public BmiWindow()
        {
            InitializeComponent();

            // Launches the app at the center of the screen
            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
        }

        private void btnCalculate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                // Checks for an empty field
                if (txtWeight.Text == "" || txtHeight.Text == "")
                {
                    MessageBox.Show("Please enter both weight and height.");
                    return;
                }

                // Variables for the weight and height
                double weight;
                double height;

                // Parses the entered values into double
                bool weightOk = double.TryParse(txtWeight.Text, out weight);
                bool heightOk = double.TryParse(txtHeight.Text, out height);

                // If the entered values cannot be parsed into double,
                // an error message appears
                if (!weightOk || !heightOk)
                {
                    MessageBox.Show("Please enter valid numbers for weight and height.");
                    return;
                }

                // If the height is zero, an error message appears
                if (height == 0)
                {
                    MessageBox.Show("Height cannot be zero.");
                    return;
                }

                // Computation for the BMI
                double bmi = weight / (height * height);
                // Prints the result into 2 decimal places
                txtResult.Text = bmi.ToString("0.00");

                // Variable for the category
                string category;

                // Conditions for each type of category

                if (bmi < 18.5)
                {
                    category = "Underweight";
                }
                else if (bmi < 25)
                {
                    category = "Normal weight";
                }
                else if (bmi < 30)
                {
                    category = "Overweight";
                }
                else
                {
                    category = "Obese";
                }

                txtCategory.Text = category;
            }
            // Catches any other errors
            catch (Exception)
            {
                
                MessageBox.Show("An unexpected error occurred. Please try again.");
            }
        }

        // Clears the fields
        private void btnBMIClear_Click(object sender, RoutedEventArgs e)
        {
            txtWeight.Clear();
            txtHeight.Clear();
            txtResult.Text = "";
            txtCategory.Text = "";
        }

        // Logs the user out and returns to the login page
        private void btnLogout_Click(object sender, RoutedEventArgs e)
        {
            MainWindow loginWindow = new MainWindow();
            loginWindow.Show();
            this.Close();
        }
        
    }
}