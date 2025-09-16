namespace Assignment4._2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            string userId = txtUserId.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (userId == "Teacher" && password == "Admin")
            {
                MessageBox.Show("Login Successful!");
                FormMain formMain = new FormMain();
                formMain.Show();
                this.Hide(); // Hide login form
            }
            else
            {
                MessageBox.Show("Invalid credentials. Try again.");
            }
        }

        private void txtUserId_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {

        }

        
    }
}
    

