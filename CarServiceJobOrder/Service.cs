/*
 *  Project Name:      Car Service Shop Reservation
 *  Author:            Hezekiah Cua
 *  Date:              October 2025
 *  Description:       A car service shop application
*/

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Assignment3
{
    public class Service
    {

        // Public fields

        // The counter that counts how many objects / entries
        // are entered by the user
        public static int count = 0;

        // The number assigned to a service when added to the list
        public readonly int identificationNumber;

        // Private fields
        private string firstName;
        private string lastName;
        private int phoneNumber;
        private string carMake;
        private string carModel;
        private int carYear;
        private string carColour;

      

        // Constructors

        // Default constructor
        public Service()
        {
            count++;
            identificationNumber = count;

        }

        // Parameterized constructor

        public Service(string firstName, string lastName, int phoneNumber, string carMake, string carModel,
                       int carYear, string carColour)
            : this()
        {
            this.firstName = firstName;
            this.lastName = lastName;
            this.phoneNumber = phoneNumber;
            this.carMake = carMake;
            this.carModel = carModel;
            this.carYear = carYear;
            this.carColour = carColour;
        }

        public string FirstName
        {
            get { return firstName; }
            set
            {
                try
                {
                    firstName = value;
                }
                catch (Exception)
                {
                    MessageBox.Show("Invalid input for First Name. Try again.");
                }
            }
        }

        public string LastName
        {
            get { return lastName; }
            set
            {
                try
                {
                    lastName = value;
                }
                catch (Exception)
                {
                    MessageBox.Show("Invalid input for Last Name. Try again.");
                }
            }
        }

        public int PhoneNumber
        {
            get { return phoneNumber; }
            set
            {
                try
                {
                    phoneNumber = value;
                }
                catch (Exception)
                {
                    MessageBox.Show("Invalid input for Phone Number. Try again.");
                }
            }
        }

        public string CarMake
        {
            get { return carMake; }
            set
            {
                try
                {
                    carMake = value;
                }
                catch (Exception)
                {
                    MessageBox.Show("Invalid input for Car Make. Try again.");
                }
            }
        }

        public string CarModel
        {
            get { return carModel; }
            set
            {
                try
                {
                    carModel = value;
                }
                catch (Exception)
                {
                    MessageBox.Show("Invalid input for Car Model. Try again.");
                }
            }
        }

        public int CarYear
        {
            get { return carYear; }
            set
            {
                try
                {
                    carYear = value;
                }
                catch (Exception)
                {
                    MessageBox.Show("Invalid input for Car Year. Try again.");
                }
            }
        }

        public string CarColour
        {
            get { return carColour; }
            set
            {
                try
                {
                    carColour = value;
                }
                catch (Exception)
                {
                    MessageBox.Show("Invalid input for Car Colour. Try again.");
                }
            }
        }

        public int Count
        {
            get { return count; }
        }

        public int IdentificationNumber
        {
            get { return identificationNumber; }
        }



    }
}
