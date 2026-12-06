using SimpleStudentManagementSystemScreen.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
namespace SimpleStudentManagementSystemScreen
{
    public partial class frmMainScreen : Form
    {
        private frmAddNewStudent FrmAddNewStudent = new frmAddNewStudent();
        private frmViewStudentDetails frmViewStudentDetails = new frmViewStudentDetails();
        private frmUpdateStudent frmUpdateStudent = new frmUpdateStudent();
        private frmMessageBox frmMessageBox = new frmMessageBox();
        private clsStudent student = new clsStudent();
        private bool IsStudentsListEmpty()
        {
            return lvwStudentsList.Items.Count == 0;
        }
        private void LoadDefualtData()
        {
            if(IsStudentsListEmpty())
            {
                return;
            }

            lvwStudentsList.Items[0].Selected = true;
            lvwStudentsList.Items[0].Focused = true;
            lvwStudentsList.Focus();

        }
        private void UpdateTotalStudents(uint TotalStudents) 
        {
            lblStudentNumbers.Text = TotalStudents.ToString();
        }
        private void AddStudentDataIntoListViewItem(clsStudent student)
        {
            ListViewItem item = new ListViewItem(student._ID.Trim());
            item.SubItems.Add(student._Name.Trim());
            item.SubItems.Add(student._Gender.Trim());
            item.SubItems.Add(student._Brithdate.ToString("MM/dd/yyyy").Trim());
            item.SubItems.Add(student._Department.Trim());
            item.SubItems.Add(student._AcademicLevel.Trim());
            item.SubItems.Add(student._PhoneNumber.Trim());
            item.SubItems.Add(student._Status.Trim());
            item.SubItems[7].ForeColor = Color.Red;
            lvwStudentsList.Items.Add(item);

        }
        private void UpdateShowedStudnts()
        {
            lblShowedStudents.Text = "Showing " + lvwStudentsList.Items.Count + " of " + lblStudentNumbers.Text;
        }
        private void LoadStudentsIntoStudentsViewList()
        {
            lvwStudentsList.Items.Clear();
            List<clsStudent> students = student.GetAllStudents();
           
            foreach(clsStudent student in students)
            {
                AddStudentDataIntoListViewItem(student);
            }

            UpdateTotalStudents(Convert.ToUInt32(students.Count));
            UpdateShowedStudnts();
        }

        public frmMainScreen()
        {
            InitializeComponent();
            FrmAddNewStudent.StartPosition = FormStartPosition.CenterParent;
         
        }
        private void DefualFiltertValues()
        {
            cmbAdemicLevelFilter.SelectedIndex = 0;
            cmbDepartmentsFilter.SelectedIndex = 0;
        }
        private void frmMainScreen_Load(object sender, EventArgs e)
        {
            Image RefreshIcon = Properties.Resources.RefreshIcon;
            btnRefresh.Image = new Bitmap(RefreshIcon, 16, 16);

            Image PlusIcon_20x20 = Properties.Resources.PlusIcon_20x20;

            btnAddNewStudent.Image = new Bitmap(PlusIcon_20x20, 15, 15);

            Image EyeIcon_1_20x20 = Properties.Resources.EyeIcon_1_20x20;

            btnViewFullDetials.Image = new Bitmap(EyeIcon_1_20x20, 20, 20);

            LoadStudentsIntoStudentsViewList();
            LoadDefualtData();
            DefualFiltertValues();
        }
        private void FoucsOnNewStudent()
        {
            int index = lvwStudentsList.Items.Count - 1;
            lvwStudentsList.Items[index].Selected = true;
            lvwStudentsList.Items[index].Focused = true;
            lvwStudentsList.Focus();
        }
        private void AddNewStudent()
        {
            FrmAddNewStudent.ShowDialog(this);
            LoadStudentsIntoStudentsViewList();
            FoucsOnNewStudent();
        }
        private void btnAddNewStudent_Click(object sender, EventArgs e)
        {
            AddNewStudent();

        }
        private void ShowStudentInfo()
        {
            pbStudentImage.ImageLocation = student._PhotoLocation;
            txtStudentName.Text = student._Name;
            txtBrithdate.Text = student._Brithdate.ToString("MM/dd/yyyy");
            txtEmail.Text = student._Email;
            txtDepartment.Text = student._Department;
            txtStudentID.Text = student._ID;
            txtAge.Text = student.GetAge();
            txtPhoneNumber.Text = student._PhoneNumber;
            txtAdemicLevel.Text = student._AcademicLevel;
            txtStatus.Text = student._Status;
            txtGender.Text = student._Gender;
            txtEnrollmentDate.Text = student._EnrollmentDate.ToString("MM/dd/yyyy");
        }
        private void lvwStudentsList_ItemSelectionChanged(object sender, ListViewItemSelectionChangedEventArgs e)
        {
            if(e.IsSelected)
            {
                student = student.Find(e.Item.SubItems[0].Text);

                if(student.IsEmpty())
                {
                    Application.Exit();
                }
                else
                {
                    ShowStudentInfo();
                }
            }
        }
        private void ViewStudentDetails()
        {
            student = frmViewStudentDetails.ShowScreen(student);
            ShowStudentInfo();
            LoadStudentsIntoStudentsViewList();
        }
        private void btnViewFullDetials_Click(object sender, EventArgs e)
        {
            ViewStudentDetails();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDefualtData();
        }

        private bool IsThereSelectedSTudentsInList()
        {
            return lvwStudentsList.SelectedItems.Count == 0;
        }
        private void viewToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ViewStudentDetails();
        }
        private void EditToolStripMenuItem_Click(object sender, EventArgs e)
        {
            student = frmUpdateStudent.ShowScreen(student);
            ShowStudentInfo();
        }
        private void deleteStudentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmMessageBox.ShowScreen(student);
            LoadStudentsIntoStudentsViewList();
            LoadDefualtData();
        }
        private void cmsStudentItem_Opening(object sender, CancelEventArgs e)
        {
            if (lvwStudentsList.SelectedItems.Count == 0)
            {
                viewToolStripMenuItem.Visible = false;
                EditToolStripMenuItem.Visible = false;
                deleteStudentToolStripMenuItem.Visible = false;

            }
            else
            {
                viewToolStripMenuItem.Visible = true;
                EditToolStripMenuItem.Visible = true;
                deleteStudentToolStripMenuItem.Visible = true;
            }
        }

        private void addStudentsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            AddNewStudent();
        }
        void ChangeTextBoxValue(System.Windows.Forms.TextBox textBox)
        {
           
            if(textBox.Text == textBox.Tag.ToString())
            {
                textBox.ForeColor = Color.Black;
                textBox.Text = "";
               
            }
            else if(textBox.Text == "")
            {
                textBox.ForeColor = Color.DarkGray;
                textBox.Text = textBox.Tag.ToString();
                
            }

        }
        private void MakeTextBoxEmpty(object sender, EventArgs e)
        {
            ChangeTextBoxValue((System.Windows.Forms.TextBox)sender); 
        }

        private void AssignTextBoxDefualtValue(object sender, EventArgs e)
        {
            ChangeTextBoxValue((System.Windows.Forms.TextBox)sender);
        }

        private void FilterStudentsByDepartment()
        {
            lvwStudentsList.Items.Clear();
            List<clsStudent> students = student.GetAllStudents();

            foreach (clsStudent student in students)
            {
                if(cmbDepartmentsFilter.SelectedItem.ToString() == student._Department)
                    AddStudentDataIntoListViewItem(student);
            }
            UpdateShowedStudnts();
        }
        private void cmbDepartmentsFilter_SelectedValueChanged(object sender, EventArgs e)
        {
            if(cmbDepartmentsFilter.SelectedItem.ToString().Trim() == "All Departments".Trim())
            {
                LoadStudentsIntoStudentsViewList();
            }
            else
            {
                FilterStudentsByDepartment();
            }
           
        }
        private void FilterStudentsByAcademicLevels()
        {
            lvwStudentsList.Items.Clear();
            List<clsStudent> students = student.GetAllStudents();

            foreach (clsStudent student in students)
            {
                if (cmbAdemicLevelFilter.SelectedItem.ToString() == student._AcademicLevel)
                    AddStudentDataIntoListViewItem(student);
            }
            UpdateShowedStudnts();
        }
        private void cmbAdemicLevelFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbAdemicLevelFilter.SelectedItem.ToString().Trim() == "All Levels".Trim())
            {
                LoadStudentsIntoStudentsViewList();
            }
            else
            {
                FilterStudentsByAcademicLevels();
            }
        }
        private void SearchByName()
        {
            lvwStudentsList.Items.Clear();
            List<clsStudent> students = student.GetAllStudents();

            foreach (clsStudent student in students)
            {
                if (student._Name.IndexOf(txtNameFilter.Text) != -1)
                    AddStudentDataIntoListViewItem(student);
            }
            UpdateShowedStudnts();
        }
        private void txtNameFilter_TextChanged(object sender, EventArgs e)
        {
            if(txtNameFilter.Text == txtNameFilter.Tag.ToString() || txtNameFilter.Text == "")
            {
                LoadStudentsIntoStudentsViewList();
            }
            else
                SearchByName();
        }
        private void SearchByStudentID()
        {
            lvwStudentsList.Items.Clear();
            List<clsStudent> students = student.GetAllStudents();

            foreach (clsStudent student in students)
            {
                if (student._ID.IndexOf(txtStudentIDFilter.Text) != -1)
                    AddStudentDataIntoListViewItem(student);
            }
            UpdateShowedStudnts();
        }
        private void txtStudentIDFilter_TextChanged(object sender, EventArgs e)
        {
            if (txtStudentIDFilter.Text == txtStudentIDFilter.Tag.ToString() || txtStudentIDFilter.Text == "")
            {
                LoadStudentsIntoStudentsViewList();
            }
            else
                SearchByStudentID();
        }
    }
}
