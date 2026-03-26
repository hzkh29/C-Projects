/*
 * Program Name:       Messages Sent Calculator
 * Author:             Hezekiah Cua
 * Date:               September 2025
 * Description:        A calculator that computes the average number of
 *                     messages sent
 */

using System.Linq.Expressions;
using System.Numerics;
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

namespace Assignment1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window


    {// Global Variables
        private TextBox[] myTextBoxes;
        public int counter;
        public int totalMessages;
        public int averageMessages;
        public int wholeNumber = 0;
        
        
        public MainWindow()
        {
            InitializeComponent();
            // The three textboxes were put together in an array so they can be deleted
            // simultaneously once the Reset button is clicked
            myTextBoxes = new TextBox[] { txtMessages, txtMessagesList, txtTotalNumberOfMessages };
        }

        // This method will close the entire window
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            // Closes the application
            this.Close();
        }
        // This method will reset the entire form
        private void btnReset_Click(object sender, RoutedEventArgs e)
        {
            
            // Clears the field of the textboxes
            clearTextBoxes(myTextBoxes);
            // The counter display goes back to Day 1
            lblMessagesCounter.Content = "Day 1";
            // The Enter button becomes clickable again
            btnEnter.IsEnabled = true;
            // The Input field also becomes clickable again
            txtMessages.IsEnabled = true;
            // Gives focus to the input box again
            txtMessages.Focus();
            // Sets the counter back to 0
            counter = 0;
            // Sets the total of inputs back to 0
            totalMessages = 0;
            // Sets the average value back to 0
            averageMessages = 0;


        }

        
        // This method clears the fields
        private void clearTextBoxes(TextBox[] textBoxes)
        {
            // The loop will look for the three texboxes inside the array
            // then clear them one by one until it reaches the end of the array
            for(int index = 0; index < textBoxes.Length; index++)
                {
                textBoxes[index].Clear();
            }
        }
        

        // The method that will add the inputs to the list
        private void btnEnter_Click(object sender, RoutedEventArgs e)
        {
            
            try
            {
                // Set the limit for the number of attempts the user can input
                int maxAttempts = 7;
                                                          
                    // Display of the counter to let the user know
                    // which days have been entered
                    lblMessagesCounter.Content = $"Day  {counter + 1}";

                // Numbers that were entered will be converted stored in a new variable
                // And then will be converted into integers so they can be calculated
                int txtMessagesNowNumbers = int.Parse(txtMessages.Text);

                // If the input is more than 10000
                if (txtMessagesNowNumbers > 10000)
                {
                   // An alert will appear that the input is invalid
                    txtTotalNumberOfMessages.Text = $"Number must not exceed 10,000.";
                   // Set focus back to input
                    txtMessages.Focus();
                    // Stop the execution of the method from happening
                    return;
                }

                if (txtMessagesNowNumbers < 0)
                {
                    // An alert will appear that the input is invalid
                    txtTotalNumberOfMessages.Text = $"Please enter a positive number.";
                    // Set the focus back to the input field
                    txtMessages.Focus();
                    // Stop the execution of the method from happening
                    return;

                }


                // Whenever the user would input, this counter will add up
                counter += 1;

                // The list that will display the numbers entered by the user
                // Also creates a new line whenevever a new number is entered
                txtMessagesList.Text += txtMessages.Text + Environment.NewLine; // $"\n{txtMessages.Text}"

                    // Created a new variable that will store the added up
                    // inputs that were converted into integers
                    totalMessages += txtMessagesNowNumbers;

                    // The calculation to get the average number of messages
                    averageMessages = totalMessages / counter;

                    
                // If the number of inputs matches the number of attempts allowed,
                // considering all the inputs are valid
                if (counter == maxAttempts)
                {
                    // It will show the average number of messages
                    txtTotalNumberOfMessages.Text = $"The average number of messages sent is: " + averageMessages.ToString("F1");
                    // It will disable the input field
                    txtMessages.IsEnabled = false;
                    // It will disable the Enter button
                    btnEnter.IsEnabled = false;
                }


            }
            // Catches if the input is a letter or has a decimal point
            catch (FormatException)
            {
                // Disables the enter button once the invalid input is caught
                txtTotalNumberOfMessages.Text = $"Invalid input. Please enter a valid number.";
                // Set the focus back to the input field
                txtMessages.Focus();
                // Stop the execution of the method from happening
                return;

            }
            // Catches if the input is more than the limit of an integer's value
            catch (OverflowException)
            {
                // Shows an alert, and guides the user why it's invalid
                txtTotalNumberOfMessages.Text = $"Invalid input. The number entered is too large.";
                // Set the focus back to the input field
                txtMessages.Focus();
                // Stop the execution of the method from happening
                return;
            }

            catch (Exception ex)
            {
                // Disables the enter button once the invalid input is caught
                txtTotalNumberOfMessages.Text = $"An unexpected error occurred.";
                // Set the focus back to the input field
                txtMessages.Focus();
                // Stop the execution of the method from happening
                return;
            }
            
        }

       

        private void txtTotalNumberOfMessages_TextChanged(object sender, TextChangedEventArgs e)
        {
             
        }
        private void txtMessages_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void txtMessagesCounter_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}