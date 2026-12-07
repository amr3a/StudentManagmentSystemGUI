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
    public partial class frmAddNewStudent : Form
    {
        private clsStudent student = new clsStudent();
        public frmAddNewStudent()
        {
            InitializeComponent();
        }
        private void GetDefaultImage()
        {
            if (cmbNewGender.SelectedItem.ToString() == "Male" || cmbNewGender.SelectedIndex == -1)
            {
                pbNewImage.ImageLocation = Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\..\", "Resources", "Images", "MaleStudent.jpg"));

            }
            else
            {
                pbNewImage.ImageLocation = Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\..\", "Resources", "Images", "FemaleStudent.jpg"));
            }
        }
        private void LoadDefualtData()
        {
            txtNewFirstName.Text = "";
            txtNewSecondName.Text = "";
            txtNewThirdName.Text = "";
            txtNewFourthName.Text = "";

            txtNewEmail.Text = "";
            txtNewPhoneNumber.Text = "";
            txtNewAddress.Text = "";

            cmbNewGender.SelectedIndex = 0;
            cmbNewDepartments.SelectedIndex = 0;
            cmbNewAdemicLevel.SelectedIndex = 0;
            cmbNewStatus.SelectedIndex = 0;

            dtpNewBrithdate.Value = new DateTime(2000, 1, 1);
            dtpNewEnrollmentDate.Value = new DateTime(2026, 9, 15); ;

        }
        public clsStudent ShowScreen()
        {
            LoadDefualtData();
            this.ShowDialog();
            return student;
        }
        private void btnBrowse_Click(object sender, EventArgs e)
        {
            if(ofdBrowseStudentImage.ShowDialog() == DialogResult.OK)
            {
                pbNewImage.ImageLocation = ofdBrowseStudentImage.FileName;
            }
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            GetDefaultImage();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string FullName = txtNewFirstName.Text + " " + txtNewSecondName.Text + " " + txtNewThirdName.Text + " " + txtNewFourthName.Text;
            clsStudent NewStudent = new clsStudent(FullName,dtpNewBrithdate.Value,cmbNewGender.SelectedItem.ToString(),
                txtNewEmail.Text, txtNewPhoneNumber.Text, txtNewAddress.Text,cmbNewDepartments.SelectedItem.ToString(),
                cmbNewAdemicLevel.SelectedItem.ToString(), dtpNewEnrollmentDate.Value,cmbNewStatus.SelectedItem.ToString(), 
                pbNewImage.ImageLocation.ToString());

            NewStudent.AddNew();
            student = NewStudent;
            this.Close();

        }

        private void cmbNewGender_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(ofdBrowseStudentImage.FileName == "")
            {
                GetDefaultImage();
            }
            
        }
    }
}
