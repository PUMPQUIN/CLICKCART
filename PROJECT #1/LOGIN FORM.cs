using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Tracing;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PROJECT__1
{
    public partial class LOGIN_FORM : Form
    {
        public LOGIN_FORM()
        {
            InitializeComponent();
        }

        private void LOGIN_FORM_Load(object sender, EventArgs e)
        {

        }
        private void EMAIL_TEXT_BOX_TextChanged(object sender, EventArgs e)
        {

        }
        private void PASSWORD_TEXT_BOX_TextChanged(object sender, EventArgs e)
        {

        }

        private void LOGIN_BUTTON_Click(object sender, EventArgs e)
        {
            string email = EMAIL_TEXT_BOX.Text;
            string password = PASSWORD_TEXT_BOX.Text;

            if (email == "francizquintin@gmail.com" && password == "12345")
            {
                EMAIL_FORM GAME_FORM = new EMAIL_FORM();
                GAME_FORM.Show();
            }
            else
            {
                MessageBox.Show("Password or Email is Incorrect...");
            }
        }

        private void RESET_BUTTON_Click(object sender, EventArgs e)
        {
            EMAIL_TEXT_BOX.Text = ("");
            PASSWORD_TEXT_BOX.Text = ("");
        }

        private void EMAIL_TEXT_BOX_Enter(object sender, EventArgs e)
        {
            if (EMAIL_TEXT_BOX.Text == "email")
            {
                EMAIL_TEXT_BOX.Text = "";
                EMAIL_TEXT_BOX.ForeColor = Color.Black;
            }
        }

        private void EMAIL_TEXT_BOX_Leave(object sender, EventArgs e)
        {
            if (EMAIL_TEXT_BOX.Text == "")
            {
                EMAIL_TEXT_BOX.Text = "email";
                EMAIL_TEXT_BOX.ForeColor = Color.Silver;
            }
        }

        private void PASSWORD_TEXT_BOX_Enter(object sender, EventArgs e)
        {
            if (PASSWORD_TEXT_BOX.Text == "password")
            {
                PASSWORD_TEXT_BOX.Text = "";
                PASSWORD_TEXT_BOX.ForeColor = Color.Black;
            }
        }

        private void PASSWORD_TEXT_BOX_Leave(object sender, EventArgs e)
        {
            if (PASSWORD_TEXT_BOX.Text == "")
            {
                PASSWORD_TEXT_BOX.Text = "password";
                PASSWORD_TEXT_BOX.ForeColor = Color.Silver;
            }
        }

        private void EXIT_BUTTON_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
