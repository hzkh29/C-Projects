/*
 *  Project Name:      Car Service Shop Reservation
 *  Author:            Hezekiah Cua
 *  Date:              October 2025
 *  Description:       A car service shop application
*/

using System.Collections.ObjectModel;
using System.Linq.Expressions;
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

namespace Assignment3
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Updates the listview whenever a user creates an action
        // like new, update, and remove
        private ObservableCollection<Service> service = new ObservableCollection<Service>();
        public MainWindow()
        {
            InitializeComponent();
            // Sets the title of program
            this.Title = "Car Service Job Order Form";

            
            // Connects the listview to the temporary list of Service objects
            // while the app is running
            ServiceListView.ItemsSource = service;

            // Add values to the car make combo box
            cmbxMake.Items.Add("Toyota");
            cmbxMake.Items.Add("Honda");
            cmbxMake.Items.Add("Ford");
            cmbxMake.Items.Add("Nissan");
            cmbxMake.Items.Add("Chevrolet");
            cmbxMake.Items.Add("Hyundai");
            cmbxMake.Items.Add("Kia");

            // Add values to the car year combo box
            // sorry sir hardcoded
            cmbxYear.Items.Add("2025");
            cmbxYear.Items.Add("2024");
            cmbxYear.Items.Add("2023");
            cmbxYear.Items.Add("2022");
            cmbxYear.Items.Add("2021");
            cmbxYear.Items.Add("2020");
            cmbxYear.Items.Add("2019");
            cmbxYear.Items.Add("2018");
            cmbxYear.Items.Add("2017");
            cmbxYear.Items.Add("2016");
            cmbxYear.Items.Add("2015");
            cmbxYear.Items.Add("2014");
            cmbxYear.Items.Add("2013");
            cmbxYear.Items.Add("2012");
            cmbxYear.Items.Add("2011");
            cmbxYear.Items.Add("2010");
            cmbxYear.Items.Add("2009");
            cmbxYear.Items.Add("2008");
            cmbxYear.Items.Add("2007");
            cmbxYear.Items.Add("2006");                      
        }

        // Constant variables the prices of each service
        // used for the computation
        private const double priceEngineChangeOil = 60;
        private const double priceTransmissionOilChange = 120;
        private const double priceAirFilterChange = 40.5;
        private const double taxRate = 0.13;

        // Add function, adding the entered values to the listview
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            // Assign the variables to their appropriate textboxes
            // and combo boxes
            string firstName, lastName, carModel, carColour, carMake;
            int phoneNumber, carYear;

            // Validation part for each of the textboxes
            try
            {
                // Inputs are entered on the textboxes and validated
                firstName = txtFirstName.Text.Trim();
                if (txtFirstName.Text.Trim() == "")
                {
                    MessageBox.Show("Hello, please fill out all the fields.");
                    return;
                }
                
                lastName = txtLastName.Text.Trim();
                if (txtLastName.Text.Trim() == "")
                {
                    MessageBox.Show("Hello, please fill out all the fields.");
                    return;
                }
                phoneNumber = Convert.ToInt32(txtPhoneNumber.Text);
                if (txtPhoneNumber.Text == "")
                {
                    MessageBox.Show("Hello, please fill out all the fields.");
                    return;
                }
                carModel = txtModel.Text.Trim();
                if (txtModel.Text.Trim() == "")
                {
                    MessageBox.Show("Hello, please fill out all the fields.");
                    return;
                }
                carColour = txtColour.Text.Trim();
                if (txtColour.Text.Trim() == "")
                {
                    MessageBox.Show("Hello, please fill out all the fields.");
                    return;
                }

                // Inputs are picked through each combo box's dropdowns
                // and validated
                carYear = Convert.ToInt32(cmbxYear.Text);
                carMake = cmbxMake.Text;
            }
            // If the entered number is not a valid input, error message appears
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numbers for Phone Number.");
                return;
            }       
            catch (OverflowException)
            {
                MessageBox.Show("The number you entered reached the maximum range.");
                return;
            }
            // If the entered number is not a valid for whatever reason, error message appears
            catch (Exception)
            {
                MessageBox.Show("Please enter a valid input.");
                return;
            }               

            // A new object (or in this case "Service") 
            // and they are stored here
            var newService = new Service();
            // setter = value
            newService.FirstName = firstName;
            newService.LastName = lastName;
            newService.PhoneNumber = phoneNumber;
            newService.CarMake = carMake;  
            newService.CarModel = carModel;
            newService.CarYear = carYear;
            newService.CarColour = carColour;

            // Adding the new entered (or collected) job service order to the listview
            service.Add(newService);
            // Message popup will say the job order
            // has been successfully added
                MessageBox.Show("New service order has been added successfully.");
            clearForm();

        }

        // Calculate function
        private void calculateCost()
        {
            double subtotal = 0;
            // if the change engine oil is checked, add the cost to the subtotal
            if (chbxEngineOilChange.IsChecked == true)
            {
                subtotal += priceEngineChangeOil;
            }
            // if the change transmission oil is checked, add the cost to the subtotal
            if (chbxTransmissionOilChange.IsChecked == true)
            {
                subtotal += priceTransmissionOilChange;
            }
            // if the air filter change is checked, add its cost to the subtotal
            if (chbxAirFilterChange.IsChecked == true)
            {
                subtotal += priceAirFilterChange;
            }
            // add the subtotal to the class
            double total = subtotal + (subtotal * taxRate);

            txtCost.Text = total.ToString("F2");
        }

        // New button that clears the fields except the listview
        private void btnNew_Click(object sender, RoutedEventArgs e)
        {
            clearForm();
        }


        // Removes all current selected row from the listview
        // by creating a temporary variable
        private void btnRemove_Click(object sender, RoutedEventArgs e)
        {
            
            if (ServiceListView.SelectedItem is Service removeRow)
            {
                service.Remove(removeRow);
                clearForm();

            }
        }


        // Remove all button, clears the fields and the whole listview
        private void btnRemoveAll_Click(object sender, RoutedEventArgs e)
        {
            service.Clear();
            clearForm();
        }

        
        private void clearForm()
        {
            // Clear all input fields
            txtFirstName.Clear();
            txtLastName.Clear();
            txtPhoneNumber.Clear();
            txtModel.Clear();
            txtColour.Clear();
            txtCost.Clear();

            // Sets the comboxes to null
            cmbxMake.SelectedIndex = -1;
            cmbxYear.SelectedIndex = -1;

            // Sets the checkboxes to unchecked
            chbxEngineOilChange.IsChecked = false;
            chbxTransmissionOilChange.IsChecked = false;
            chbxAirFilterChange.IsChecked = false;

            // Deselect any selected ListView item
            ServiceListView.SelectedIndex = -1;
        }

        // The clicker event that identifies
        // when checkbox is checked or unchecked,
        // then it updates the calculation
        private void Service_CheckedChanged(object sender, RoutedEventArgs e)
        {
            calculateCost();
        }

   
        // The clicker when you try to click other entries in the listview
        private void ServiceListView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            // If the user clicks on nothing, it returns
            if (ServiceListView.SelectedItem == null)
                return;

            Service selected = (Service)ServiceListView.SelectedItem;

            txtFirstName.Text = selected.FirstName;
            txtLastName.Text = selected.LastName;
            txtPhoneNumber.Text = selected.PhoneNumber.ToString();
            cmbxMake.Text = selected.CarMake;
            txtModel.Text = selected.CarModel;
            cmbxYear.Text = selected.CarYear.ToString();
            txtColour.Text = selected.CarColour;
        }

        // Saves the edits inputs 
        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            { // If the user selects nothing, it just returns
                // and saves it
                if (ServiceListView.SelectedItem == null)
                    return;

                // Creates the new object that will be updated
                Service toupdate = (Service)ServiceListView.SelectedItem;

                toupdate.FirstName = txtFirstName.Text;
                toupdate.LastName = txtLastName.Text;
                toupdate.PhoneNumber = Convert.ToInt32(txtPhoneNumber.Text);
                toupdate.CarMake = cmbxMake.Text;
                toupdate.CarModel = txtModel.Text;
                toupdate.CarYear = Convert.ToInt32(cmbxYear.Text);
                toupdate.CarColour = txtColour.Text;

                // Refreshes the entry / object on the listview
                ServiceListView.Items.Refresh();

                // Clears the form
                clearForm();

                // Sets the selected index to -1
                ServiceListView.SelectedIndex = -1;

                // Shows a message that the updates what success
                MessageBox.Show("The service record has been updated successfully!");


            }
        }

        // Close the program
        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }




    }
}
