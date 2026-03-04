namespace PROJECT__1
{
    public partial class EMAIL_FORM : Form
    {
        public EMAIL_FORM()
        {
            InitializeComponent();
        }

        private void EMAIL_FORM_Load(object sender, EventArgs e)
        {

        }

        private void TITLE_LABEL_Click(object sender, EventArgs e)
        {

        }

        private void START_BUTTON_Click(object sender, EventArgs e)
        {
            CLICKCART_FORM CLICKCART = new CLICKCART_FORM();
            CLICKCART.Show();
        }

        private void CANCEL_BUTTON_Click(object sender, EventArgs e)
        {
            CALCULATOR_FORM CALCULATOR = new CALCULATOR_FORM();
            CALCULATOR.Show();
        }

        private void LOGOUT_BUTTON_Click(object sender, EventArgs e)
        {
            LOGIN_FORM LOGIN = new LOGIN_FORM();
            LOGIN.Show();
        }

        private void EXIT_BUTTON_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
