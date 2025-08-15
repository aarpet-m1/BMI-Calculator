using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BMI_Category
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int feet, inches, pounds;
            double bmi, state;
            int i = 0;
            bool valid1 = int.TryParse(textBox1.Text, out feet);
            bool valid2 = int.TryParse(textBox2.Text, out inches);
            bool valid3 = int.TryParse(textBox3.Text, out pounds);

            //Check for Valid inputs:
            if (!valid1 || (Convert.ToDouble(textBox1.Text) <= 0))
            {
                MessageBox.Show("Input a valid integer for 'Feet'");
                textBox1.Text = "0";
                textBox4.Text = "";
            }
            else
            if (!valid2 || (Convert.ToDouble(textBox2.Text) < 0))
            {
                MessageBox.Show("Input a valid integer for 'Inches'");
                textBox2.Text = "0";
                textBox4.Text = "";
            }
            else
            if (!valid3 || (Convert.ToDouble(textBox3.Text) <= 0))
            {
                MessageBox.Show("Input a valid integer for 'Pounds'");
                textBox2.Text = "0";
                textBox4.Text = "";
            }
            else
            if (valid1 && valid2 && valid3)
            {
                //Convert over to Feet if Inches is over 12:
                if (inches >= 12)
                {
                    i = 0;
                    while (i < (inches / 12))
                    {
                        feet++;
                        inches -= 12;
                        i++;
                    }
                    textBox1.Text = Convert.ToString(feet);
                    textBox2.Text = Convert.ToString(inches);
                }
                //BMI Calculation:
                inches += (feet * 12);
                bmi = (703 * pounds) / (Math.Pow(inches, 2));
                textBox4.Text = Convert.ToString(Math.Round(bmi, 1));

                //when done with the calculation for 'bmi' set that as the conditions for 'state':
                state = bmi;
                switch (state)
                {
                    case double s when s < 18.5:
                        MessageBox.Show("You are: Underweight.");
                        break;
                    case double s when s >= 18.5 && s <= 24.9:
                        MessageBox.Show("You are: Normal Weight.");
                        break;
                    case double s when s >= 25 && s <= 29.9:
                        MessageBox.Show("You are: Overweight.");
                        break;
                    case double s when s >= 30:
                        MessageBox.Show("You are: Obesity.");
                        break;
                    default:
                        break;
                }
            }
        }
    }
}
