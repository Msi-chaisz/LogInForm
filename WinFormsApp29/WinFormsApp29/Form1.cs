namespace WinFormsApp29
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnLog_Click(object sender, EventArgs e)
        {
            string Username = txtUsername.Text.Trim();
            string Password = txtPassword.Text.Trim();

            DBConnect db = new DBConnect();

            try
            {
                db.Open();
                string query = "SELECT COUNT(*) FROM student_list where Username=@usernameValue and Password=@passwordValue";
                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                cmd.Parameters.AddWithValue( "@usernameValue" , Username);
                cmd.Parameters.AddWithValue( "@passwordValue" , Password);

                int Count = Convert.ToInt32(cmd.ExecuteScalar());
                if (Count == 0)
                {
                    MessageBox.Show("Wrong Log In Information!");
                }
                else
                {
                    MessageBox.Show("Log In Successfully!");
                    new DashBoard().Show();
                    this.Hide();
                }
            }

            catch {
            
                MessageBox.Show("Something Went Wrong!");
            }

            finally
            {
                db.Close();
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
