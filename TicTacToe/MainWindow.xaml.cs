/*
 *      Program Name:       Tic Tac Toe
 *      Author:             Hezekiah Cua 
 *      Date:               October 2025
 *      Description:        A Tac Tac Toe program for OOP 2 Assignment #2
 * 
*/

using System.Security.Policy;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Navigation;
using System.Windows.Shapes;
using static System.Formats.Asn1.AsnWriter;

namespace assignment2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        // Variables for the player names

        
        int scoreX = 0;
        int scoreO = 0;
        int scoreC = 0;


        // Demo
        // To track of who's player's turn is it
        // Fabian used a string, starts with X
        static string currentCharacter = "X";

        // Demo
        // Creates rthe 2-d array that creates
        // It creates the 3 rows and 3 columns
        private Button[,] myButtons;


        // Demo: 3x3 table
        // This table will store the strings (either X or O)
        // This is where the checking will base
        string[,] table = new string[3, 3]
      {
         //  [0,0] [0,1] [0,2]
             {"","",""},
         //  [1,0] [1,1] [1,2]
             {"","",""},
         //  [2,0] [2,1] [2,2] 
             {"","",""},
      };




        public MainWindow()
        {
            InitializeComponent();
            // Create the 3x3 grid array
            myButtons = new Button[3, 3]
            {
                // Assign the values of each sqaure to the grid
                // which are the buttons, so it'll be easy to 
                // translate to the display that the
                // "clicked button was this cell in grid"
                { btn0, btn1, btn2 },
                { btn3, btn4, btn5 },
                { btn6, btn7, btn8 }
            };

            // Make sure that the buttons are empty
            // so the draw function would work
            
            btn0.Content = "";
            btn1.Content = "";
            btn2.Content = "";
            btn3.Content = "";
            btn4.Content = "";
            btn5.Content = "";
            btn6.Content = "";
            btn7.Content = "";
            btn8.Content = "";

            btn0.IsEnabled = true;
            btn1.IsEnabled = true;
            btn2.IsEnabled = true;
            btn3.IsEnabled = true;
            btn4.IsEnabled = true;
            btn5.IsEnabled = true;
            btn6.IsEnabled = true;
            btn7.IsEnabled = true;
            btn8.IsEnabled = true;
        
        }





        // When the player clicks the square button
        private void btn1_Click(object sender, RoutedEventArgs e)
        {
            // The "sender" is like the launcher that activates the click

            Button? clickedButton = sender as Button;
            

            // Just in case the player clicks something that really has no value
            // it will return
            if (clickedButton == null) return;

            // Use a name for the clicked button to easily identify
            // what was clicked

            // demo: lblButtonClicked.Content = clickedButton.Name;

            // For loop for the finding the row and column
            int foundRow = -1, foundColumn = -1;

            // The loop will continue to run while it's less than 3
            for (int r = 0; r < 3; r++)
            {
                // same goes when checking the column
                for (int c = 0; c < 3; c++)
                {
                    // when the loop finds the row and column 
                    // that matches the "latitude" of the button
                    // it will now be stored in the clickedButton
                    if (myButtons[r, c] == clickedButton)
                    {
                        // foundRow gets the value of the r
                        foundRow = r;
                        // foundColumn gets the value of the c
                        foundColumn = c;
                        // then the loop breaks
                        break;
                    }

                }
                // The outer loop stop when it the "latitude" is found already
                if (foundRow != -1)
                    break;
            }
            // Just in case the the button was not found, it returns just to be safe
            if (foundRow == -1) return;


            // Demo
            // The button is set to X or O once it is clicked
            // Then it is disabled so we player can't click it again
            if (currentCharacter == "X")
            {
                // The button clicked by the player turns to X
                clickedButton.Content = "X";
                // The current character changes to O
                currentCharacter = "O";
                // Then it converts to string to fit the textbox
                txtCurrentPlayer.Text = "O";
                // The button becomes disabled
                clickedButton.IsEnabled = false;
            }
            else
            {   // Same goes for the O Player
                clickedButton.Content = "O";
                currentCharacter = "X";
                txtCurrentPlayer.Text = "X";
                clickedButton.IsEnabled = false;
            }


            // Convert the result to a string
            string letterPlaced = (string)clickedButton.Content;

            // Remember the chosen button into a table
            // Store it in a string
            table[foundRow, foundColumn] = (string)clickedButton.Content;

            if (IsRowAWinner(table) || IsColumnAWinner(table) || IsDiagonalAWinner(table))
            {
                // If Player X is the winner
                if ((string)clickedButton.Content == "X")
                {
                    MessageBox.Show($"{(string)txtXPlayerName.Text} wins!");
                    scoreX += 1;
                    // The appended score is converted to string
                    // so it can be read by the textbox
                    txtXPlayerScore.Text = scoreX.ToString();
                }

                // If Player O is the winner
                else

                {
                    if ((string)clickedButton.Content == "O")
                    MessageBox.Show($"{(string)txtOPlayerName.Text} wins!");
                    scoreO += 1;
                    txtOPlayerScore.Text = scoreO.ToString();


                }

                return;

            }
                      
            
            if (boardIsFull())
            {
                MessageBox.Show($"It's a draw!");
                scoreC = +1;
                txtCPlayerScore.Text = scoreC.ToString();
            }

            return;
        }


        private void ChangePlayer()
        {
            if (currentCharacter == "X")
            {
                currentCharacter = "O";
                txtCurrentPlayer.Text = "O";

            }
            else 
            {
                currentCharacter = "X";
                txtCurrentPlayer.Text = "X";
            }

        }


            // Demo
            // Checks the rows of the table
            static bool IsRowAWinner(string[,] table)
            {
                // Checking the Row 0 - [0,0], [0,1], [0,2]
                // if [0,0] has the same value as [0,1] and [0,2]
                if (table[0, 0] == table[0, 1] && table[0, 1] == table[0, 2] && table[0, 0] != "")
                {
                    return true;
                }
                // Checking the Row 1 - [1,0], [1,1], [1,2]
                // if [1,0] has the same value as [1,1] and [1,2]
                if (table[1, 0] == table[1, 1] && table[1, 1] == table[1, 2] && table[1, 0] != "")
                {
                    return true;
                }
                // Checking the Row 2 - [2,0], [2,1], [2,2]
                // if [2,0] has the same value as [2,1] and [2,2]
                if (table[2, 0] == table[2, 1] && table[2, 1] == table[2, 2] && table[2, 0] != "")
                {
                    return true;
                }
                return false;


            }
            // Checks for the columns of the table
            static bool IsColumnAWinner(string[,] table)
            {
                // Checking for the Columns - [0,0], [1,0], [0,0]
                if (table[0, 0] == table[1, 0] && table[1, 0] == table[2, 0] && table[0, 0] != "")
                    return true;

                // Checking for the Columns - [0,1], [1,1], [2,1]
                if (table[0, 1] == table[1, 1] && table[1, 1] == table[2, 1] && table[0, 1] != "")
                    return true;

                // Checking for Columns - [0,2], [1,2], [2,2]
                if (table[0, 2] == table[1, 2] && table[1, 2] == table[2, 2] && table[0, 2] != "")
                    return true;

                return false;
            }


            // Demo: diagonal checks
            // Checks for the diagonal buttons
            static bool IsDiagonalAWinner(string[,] table)
            {
                // Checking for the diagonals, left to reight
                // [0,0], [1,1], [2,0]
                if (table[0, 0] == table[1, 1] && table[1, 1] == table[2, 2] && table[0, 0] != "")
                {
                    return true;
                }
                // checking for the diagonals, right to left
                // [0,2], [1,1], [2,0]
                if (table[0, 2] == table[1, 1] && table[1, 1] == table[2, 0] && table[0, 2] != "")
                {
                    return true;
                }
                return false;

            }
        

        // Check for draw
        // When the board is full but nobody won
        private bool boardIsFull()
        {
            return btn0.Content != null && btn0.Content.ToString() != "" &&
                   btn1.Content != null && btn1.Content.ToString() != "" &&
                   btn2.Content != null && btn2.Content.ToString() != "" &&
                   btn3.Content != null && btn3.Content.ToString() != "" &&
                   btn4.Content != null && btn4.Content.ToString() != "" &&
                   btn5.Content != null && btn5.Content.ToString() != "" &&
                   btn6.Content != null && btn6.Content.ToString() != "" &&
                   btn7.Content != null && btn7.Content.ToString() != "" &&
                   btn8.Content != null && btn8.Content.ToString() != "";
        }


        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            
        }

        private void btnChoosePlayer_Copy_Click(object sender, RoutedEventArgs e)
        {
            // All the values in the table are cleared
            table[0, 0] = ""; table[0, 1] = ""; table[0, 2] = "";
            table[1, 0] = ""; table[1, 1] = ""; table[1, 2] = "";
            table[2, 0] = ""; table[2, 1] = ""; table[2, 2] = "";

            // All the buttons in the table are cleared
            btn0.Content = ""; 
            btn0.IsEnabled = true;
           
            btn1.Content = ""; 
            btn1.IsEnabled = true;
            
            btn2.Content = ""; 
            btn2.IsEnabled = true;
            
            btn3.Content = ""; 
            btn3.IsEnabled = true;
            
            btn4.Content = ""; 
            btn4.IsEnabled = true;
            
            btn5.Content = ""; 
            btn5.IsEnabled = true;
            
            btn6.Content = ""; 
            btn6.IsEnabled = true;
            
            btn7.Content = ""; 
            btn7.IsEnabled = true;
            
            btn8.Content = ""; 
            btn8.IsEnabled = true;

            currentCharacter = "X";
            
        }

        private void btnExit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void txtXPlayerName_TextChanged(object sender, TextChangedEventArgs e)
        {
            
        }

        private void btnChoosePlayer_Click(object sender, RoutedEventArgs e)
        {
            ChangePlayer();
        }

    }
    
}