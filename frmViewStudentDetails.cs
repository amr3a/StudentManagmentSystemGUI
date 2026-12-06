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
    public partial class frmViewStudentDetails : Form
    {
        clsStudent student = new clsStudent();
        frmUpdateStudent UpdateStudentScreen = new frmUpdateStudent();
        public frmViewStudentDetails()
        {
            InitializeComponent();
        }
        public void SetStudentData()
        {
            lblStudentName.Text = student._Name;
            lblStudentID.Text = student._ID;
            pbStudentImage.ImageLocation = student._PhotoLocation;
            lblStudentBrithdate.Text = student._Brithdate.ToString("MM/dd/yyyy");
            lblStudentEmail.Text = student._Email;
            lblStudentDepartment.Text = student._Department;
            lblStudentAge.Text = student.GetAge() + " years old";
            lblStudentPhoneNumber.Text = student._PhoneNumber;
            lblStudentAcademicLevel.Text = student._AcademicLevel;
            lblStudentStatus.Text = student._Status;
            lblStudentGender.Text = student._Gender;
            lblStudentAddress.Text = student._Address;
            lblStudentEnrollmentDate.Text = student._EnrollmentDate.ToString("MM/dd/yyyy");
        }
        public bool ShowScreen(clsStudent Student)
        {
            student = Student;
            SetStudentData();
            this.ShowDialog();
            Student = student;

            return UpdateStudentScreen.IsDataUpdated;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEditStudent_Click(object sender, EventArgs e)
        {
            this.Close();
            student = UpdateStudentScreen.ShowScreen(student);
        }
    }
}
