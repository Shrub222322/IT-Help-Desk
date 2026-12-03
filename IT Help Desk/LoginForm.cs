using IT_Help_Desk.User_Files;

namespace IT_Help_Desk
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }
        PasswordHashing pass = new PasswordHashing();
        DBAccess DBAccess = new DBAccess();
       
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void btnLoginOK_Click(object sender, EventArgs e)
        {
            pass.PasswordHashAndStore("Employee", "password", "Employee", "MonkeyV2");
            pass.PasswordHashAndStore("admin", "password", "Tech", "Monkey");
            //DBAccess.ResetDB();
            if (pass.ValidateUser(textBox1.Text, textBox2.Text))
            {
                this.Hide();
                string decided = DBAccess.PullRole(textBox1.Text); // return Admin Tech or Employee
                Decider.Decide(decided);
               



            }
            else
            {
                MessageBox.Show("Invalid username or password.");
            }


        }
    }
}
