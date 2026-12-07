using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimpleStudentManagementSystemScreen
{
    public partial class frmMessageBox : Form
    {
        private clsStudent student = new clsStudent();
        public frmMessageBox()
        {
           
            InitializeComponent();
            btnNo.Focus();
        }

        public void ShowScreen(clsStudent student)
        {
            this.student = student;
            this.ShowDialog();

        }
        private void btnNo_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnYes_Click(object sender, EventArgs e)
        {
            this.student.Delete();
            this.Close();
        }
    }
}
