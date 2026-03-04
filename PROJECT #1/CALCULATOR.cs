using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PROJECT__1
{
    public partial class CALCULATOR_FORM : Form
    {
        public CALCULATOR_FORM()
        {
            InitializeComponent();
        }
        string total;
        int num1;
        int num2;
        int result;
        string option;

        private void CALCULATOR_FORM_Load(object sender, EventArgs e)
        {

        }

        private void BUTTON_1_Click(object sender, EventArgs e)
        {
            TEXT_BOX_TOTAL.Text = TEXT_BOX_TOTAL.Text + BUTTON_1.Text;
        }

        private void BUTTON_2_Click(object sender, EventArgs e)
        {
            TEXT_BOX_TOTAL.Text = TEXT_BOX_TOTAL.Text + BUTTON_2.Text;
        }

        private void BUTTON_3_Click(object sender, EventArgs e)
        {
            TEXT_BOX_TOTAL.Text = TEXT_BOX_TOTAL.Text + BUTTON_3.Text;
        }

        private void BUTTON_4_Click(object sender, EventArgs e)
        {
            TEXT_BOX_TOTAL.Text = TEXT_BOX_TOTAL.Text + BUTTON_4.Text;
        }
        private void BUTTON_5_Click(object sender, EventArgs e)
        {
            TEXT_BOX_TOTAL.Text = TEXT_BOX_TOTAL.Text + BUTTON_5.Text;
        }
        private void BUTTON_6_Click(object sender, EventArgs e)
        {
            TEXT_BOX_TOTAL.Text = TEXT_BOX_TOTAL.Text + BUTTON_6.Text;
        }

        private void BUTTON_7_Click(object sender, EventArgs e)
        {
            TEXT_BOX_TOTAL.Text = TEXT_BOX_TOTAL.Text + BUTTON_7.Text;
        }

        private void BUTTON_8_Click(object sender, EventArgs e)
        {
            TEXT_BOX_TOTAL.Text = TEXT_BOX_TOTAL.Text + BUTTON_8.Text;
        }

        private void BUTTON_9_Click(object sender, EventArgs e)
        {
            TEXT_BOX_TOTAL.Text = TEXT_BOX_TOTAL.Text + BUTTON_9.Text;
        }

        private void BUTTON_0_Click(object sender, EventArgs e)
        {
            TEXT_BOX_TOTAL.Text = TEXT_BOX_TOTAL.Text + BUTTON_0.Text;
        }

        private void ADDITION_BUTTON_Click(object sender, EventArgs e)
        {
            option = "+";
            num1 = int.Parse(TEXT_BOX_TOTAL.Text);
            TEXT_BOX_TOTAL.Clear();
        }
        private void SUBTRACTION_BUTTON_Click(object sender, EventArgs e)
        {
            option = "-";
            num1 = int.Parse(TEXT_BOX_TOTAL.Text);
            TEXT_BOX_TOTAL.Clear();
        }

        private void MULTIPLICATION_BUTTON_Click(object sender, EventArgs e)
        {
            option = "*";
            num1 = int.Parse(TEXT_BOX_TOTAL.Text);
            TEXT_BOX_TOTAL.Clear();
        }
        private void DIVISION_BUTTON_Click(object sender, EventArgs e)
        {
            option = "/";
            num1 = int.Parse(TEXT_BOX_TOTAL.Text);
            TEXT_BOX_TOTAL.Clear();
        }
        private void EQUAL_BUTTON_Click(object sender, EventArgs e)
        {
            num2 = int.Parse(TEXT_BOX_TOTAL.Text);
            if (option == "+")
                result = num1 + num2;
            if (option == "-")
                result = num1 - num2;
            if (option == "*")
                result = num1 * num2;
            if (option == "/")
                result = num1 / num2;

            TEXT_BOX_TOTAL.Text = result + "";
            option = "";
        }

        private void CLEAR_BUTTON_Click(object sender, EventArgs e)
        {
            TEXT_BOX_TOTAL.Text = ("");
        }

        private void EXIT_BUTTON_Click(object sender, EventArgs e)
        {
            EMAIL_FORM BACK_TO_EMAIL = new EMAIL_FORM();
            BACK_TO_EMAIL.Show();
        }
    }
}