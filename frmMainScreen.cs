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
namespace SimpleStudentManagementSystemScreen
{
    public partial class frmMainScreen : Form
    {
        private frmAddNewStudent FrmAddNewStudent = new frmAddNewStudent();
        private clsStudent student = new clsStudent();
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
        private void LoadStudentsIntoStudentsViewList()
        {
            lvwStudentsList.Items.Clear();
            List<clsStudent> students = student.GetAllStudents();
           
            foreach(clsStudent student in students)
            {
                AddStudentDataIntoListViewItem(student);
            }

            UpdateTotalStudents(Convert.ToUInt32(students.Count));
        }

        public frmMainScreen()
        {
            InitializeComponent();
            FrmAddNewStudent.StartPosition = FormStartPosition.CenterParent;
         
        }

        private void frmMainScreen_Load(object sender, EventArgs e)
        {
            Image RefreshIcon = Properties.Resources.RefreshIcon;
            btnRefresh.Image = new Bitmap(RefreshIcon, 16, 16);

            Image PlusIcon_20x20 = Properties.Resources.PlusIcon_20x20;

            btnAddNewStudent.Image = new Bitmap(PlusIcon_20x20, 15, 15);

            LoadStudentsIntoStudentsViewList();
        }

        private void btnAddNewStudent_Click(object sender, EventArgs e)
        {
            FrmAddNewStudent.ShowDialog(this);
            LoadStudentsIntoStudentsViewList();
        }

        
    }
}
