using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsApp29
{
    public partial class DashBoard : Form
    {
        public DashBoard()
        {
            InitializeComponent();
        }

        private void btnRegStud_Click(object sender, EventArgs e)
        {
            new RegisterStud().Show();
            this.Hide();
        }

        private void btnList_Click(object sender, EventArgs e)
        {
            new StudentList().Show();
            this.Hide();
        }

        private void btnOut_Click(object sender, EventArgs e)
        {
            new Form1().Show();
            this.Hide();

        }
    }
}
