using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentCRUD
{
    public partial class Dashboard : Form
    {
        public Dashboard()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterStudent registerForm = new RegisterStudent();
            registerForm.ShowDialog();
        }

        private void btnStudent_Click(object sender, EventArgs e)
        {
          StudentList registerForm = new StudentList();
            registerForm.ShowDialog();
        }
    }
}
