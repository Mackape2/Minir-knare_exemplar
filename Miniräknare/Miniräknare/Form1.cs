using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Miniräknare
{
    public partial class Form1 : Form
    {
        float answer = 0;

        char previous_Symbol = '0';

        
        public Form1()
        {
            InitializeComponent();
        }

//User input
//______________________________________________

        //Hides and reveales the history field
        private void HistoryBtn_Click(object sender, EventArgs e)
        {
            if (listBox1.Visible == false)
                listBox1.Visible = true;
            else
                listBox1.Visible = false;
        }

        //Adds clicked number to the numberfield
        private void Add_Number_Click(object sender, EventArgs e)
        {
            Button button = sender as Button;

            //Adds the value of the inputs text to the number field
            textBox1.Text += button.Text;
        }


        //Function for when user presses Equals
        private void Equals_Click(object sender, EventArgs e)
        {
            Calculate();


            //Adds the total to the history field
            listBox1.Items.Add(answer);

            //Resets values 
            answer = 0;
            previous_Symbol = '0';
            
            //The value total changes in the calculation, so changing it again corrects it
            Change_Ans();  

        }

        //Called when user submits a opertor input
        private void Operators_Click(object sender, EventArgs e)
        {
            Button pressed_button = sender as Button;

            //Converts senders text form string to char
            char new_symbol = pressed_button.Text.ToCharArray()[0];

            //Checks if an operator has been submitted previously.
            if(previous_Symbol != '0')
            {
                Calculate();
            
                
            }

            //If the value is the first value in the equation, update total.
            else
            {
                answer = float.Parse(textBox1.Text);
            }
            //Update memoriesed operator
            previous_Symbol = new_symbol;   
            Change_Ans();

        }

//Callable functions
//_________________________________________________________



        //Called to calculate the input value with the memoriesed value
        private void Calculate()
        {
            float new_Value = float.Parse(textBox1.Text);
            
            //Checks what symbol has been memoriesed and calculates after
            switch (previous_Symbol)
            {
                case '+':
                    answer = answer + new_Value;
                    break;
                case '-':

                    answer = answer - new_Value;
                    break;

                case '*':
                    answer = answer * new_Value;
                    break;

                case '/':
                    answer = answer / new_Value;
                    break;
                default:
                    break;

            }
            
            //Calls function to update memoriesed value's visual
            Change_Ans();
        }

        
        private void Change_Ans()
        {
            //Showcases the current value of the equation
            label1.Text = "Ans: " + answer.ToString();

            //Resets inputfield
            textBox1.Text = "";
        }

    }
}
