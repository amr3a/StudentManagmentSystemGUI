using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SimpleStudentManagementSystemScreen
{
    public partial class frmUpdateStudent : Form
    {
        private clsStudent student = new clsStudent();
        public bool IsDataUpdated = false;
        public frmUpdateStudent()
        {
            InitializeComponent();
        }
        private void GetDefaultImage()
        {
            if (cmbGender.SelectedItem.ToString() == "Male" || cmbGender.SelectedIndex == -1)
            {
                pbImage.ImageLocation = Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\..\", "Resources", "Images", "MaleStudent.jpg"));

            }
            else
            {
                pbImage.ImageLocation = Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\..\", "Resources", "Images", "FemaleStudent.jpg"));
            }
        }
        void SetStudentName(string studentFullName)
        {
            string[] Names = studentFullName.Split(' ');
            txtFirstName.Text = Names[0].Trim();
            txtSecondName.Text = Names[1].Trim();
            txtThirdName.Text = Names[2].Trim();
            txtFourthName.Text = Names[3].Trim();
        }

        public void SetStudentData()
        {
            SetStudentName(student._Name);
            txtStudentID.Text = student._ID;
            pbImage.ImageLocation = student._PhotoLocation;
            dtpBrithdate.Text = student._Brithdate.ToString("MM/dd/yyyy");
            txtEmail.Text = student._Email;
            txtAddress.Text = student._Address;
            cmbDepartments.Text = student._Department;
            txtPhoneNumber.Text = student._PhoneNumber;
            cmbAdemicLevel.Text = student._AcademicLevel;
            cmbStatus.Text = student._Status;
            cmbGender.Text = student._Gender;
            dtpEnrollmentDate.Text = student._EnrollmentDate.ToString("MM/dd/yyyy");
        }
        public clsStudent ShowScreen(clsStudent Student)
        {
            student = Student;
            SetStudentData();
            this.ShowDialog();
           
            return student;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            IsDataUpdated = student.Update();
            this.Close();
        }

        private void UpdateStudentName(object sender, EventArgs e)
        {
            student._Name = txtFirstName.Text + " " + txtSecondName.Text + " " + txtThirdName.Text + " " + txtFourthName.Text;
        }
        private void UpdateStudentPhoneNumber(object sender, EventArgs e)
        {
            student._PhoneNumber = txtPhoneNumber.Text;
        }

        private void UpdateStudentEmail(object sender, EventArgs e)
        {
            student._Email = txtEmail.Text;
        }

        private void UpdateStudentAddress(object sender, EventArgs e)
        {
            student._Address = txtAddress.Text;
        }

        private void UpdateStudentBrithdate(object sender, EventArgs e)
        {
            student._Brithdate = dtpBrithdate.Value;
        }

        private void UpdateStudentEnrollmentDate(object sender, EventArgs e)
        {
            student._EnrollmentDate = dtpEnrollmentDate.Value;
        }

        private void UpdateStudentGender(object sender, EventArgs e)
        {
            student._Gender = cmbGender.SelectedItem.ToString();
        }

        private void UpdateStudentAcademicLevel(object sender, EventArgs e)
        {
            student._AcademicLevel = cmbAdemicLevel.SelectedItem.ToString();
        }

        private void UpdateStudentStatus(object sender, EventArgs e)
        {
            student._Status = cmbStatus.SelectedItem.ToString();
        }

        private void UpdateStudentDepartment(object sender, EventArgs e)
        {
            student._Department = cmbDepartments.SelectedItem.ToString();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            if (ofdBrowseStudentImage.ShowDialog() == DialogResult.OK)
            {
                pbImage.ImageLocation = ofdBrowseStudentImage.FileName;
                student._PhotoLocation = pbImage.ImageLocation;
            }
        }
        private void btnRemove_Click(object sender, EventArgs e)
        {
            GetDefaultImage();
            student._PhotoLocation = pbImage.ImageLocation;
        }

      

      
    }
}
