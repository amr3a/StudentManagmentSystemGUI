using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Newtonsoft.Json;
using System.Windows.Forms;
namespace SimpleStudentManagementSystemScreen
{
   
    public class clsStudent
    {
        private string FilePath = Path.GetFullPath(Path.Combine(Application.StartupPath, @"..\..\", "Resources", "Data", "StudentsData.json"));

        public enum enGender 
        { 
            UnSpecified = 0,
            Male = 1,
            Female = 2
        }
        public enum enDepartment
        {
            UnSpecified = 0,
            AllDepartments,
            ComputerScience,
            InformationTechnology,
            SoftwareEngineering,
            ElectricalEngineering,
            BusinessAdministration,
            Architecture
        }
        public enum enAcdemicLevel
        {
            UnSpecified = 0,
            AllLevels,
            FirstLevel,
            SecondLevel,
            ThirdLevel,
            FourthLevel,
            Postgraduated,
        }
        public enum enStatus 
        {
            UnSpecified =0,
            Active = 1,
            Inactive,
            Suspended,
            Graduated,
        }

        public string _ID { get; set; }
        public string _Name { get; set; }
        public DateTime _Brithdate { get; set; }
        public string _Gender { get; set; }
        public string _Email { get; set; }
        public string _PhoneNumber { get; set; }
        public string _Address { get; set; }
        public string _Department { get; set; }
        public string _AcademicLevel { get; set; }
        public DateTime _EnrollmentDate { get; set; }
        public string _Status { get; set; }
        public string _PhotoLocation { get; set; }
        public clsStudent()
        {
            this._ID = "ST-000";
            this._Name = "";
            this._Brithdate = DateTime.Today;
            this._Email = "";
            this._PhoneNumber = "";
            this._Address = "";
            this._Department = "";
            this._AcademicLevel = "";
            this._EnrollmentDate = DateTime.Today;
            this._Status = "";
            this._PhotoLocation = "";
        }
        private void _SaveStudentDataIntoFile(List<clsStudent> students)
        {
            string WriteJson = JsonConvert.SerializeObject(students, Formatting.Indented);
            File.WriteAllText(FilePath, WriteJson);
        }
        private List<clsStudent> _LoadStudentsDataFromFile()
        {
            string ReadJson = File.ReadAllText(FilePath);
            List<clsStudent> students = new List<clsStudent>();
            if (string.IsNullOrEmpty(ReadJson))
            {
                return students;
            }

            students = JsonConvert.DeserializeObject<List<clsStudent>>(ReadJson);

            return students;
        }
        public bool IsEmpty()
        {
            return this._ID == "ST-000";
        }
        public string GetAge()
        {
            int age = DateTime.Today.Year - _Brithdate.Year;

            if(DateTime.Today.Month < _Brithdate.Month)
            {
                age--;
            }
            else if (DateTime.Today.Month == _Brithdate.Month && DateTime.Today.Day < _Brithdate.Day)
            {
                age--;
            }

            return age.ToString();
        }
        public clsStudent(string name,DateTime brithdate, string gender, string email, 
            string phoneNumber, string address, string department, string academicLevel,
            DateTime enrollmentData, string status, string photoLocation)
        {
            this._ID = "ST-000";
            this._Name = name;
            this._Brithdate = brithdate;
            this._Gender = gender;
            this._Email = email;
            this._PhoneNumber = phoneNumber;
            this._Address = address;
            this._Department = department;
            this._AcademicLevel = academicLevel;
            this._EnrollmentDate = enrollmentData;
            this._Status = status;
            this._PhotoLocation = photoLocation;
          
        }
        private void GenerateID(string PreStudentID)
        {
            int Num = Convert.ToInt32(PreStudentID.Remove(0, 6)) + 1;

            this._ID += Num;
        }
        public void AddNew()
        {
            List<clsStudent> students = _LoadStudentsDataFromFile();
            if (students.Count == 0)
            {
              this._ID += "1";
            }
            else
            {
                GenerateID(students.Last()._ID);
            }

            students.Add(this);

            _SaveStudentDataIntoFile(students);
        }
        public List<clsStudent> GetAllStudents()
        {
            return _LoadStudentsDataFromFile();
        }
        public clsStudent Find(string ID)
        {
            List<clsStudent> students = GetAllStudents();

            foreach(clsStudent student in students) 
            {
                if (student._ID == ID)
                    return student;
                
            }

            return new clsStudent();
        }
        public bool Update()
        {
            List<clsStudent> students = GetAllStudents();
            bool DataUpdated = false;
            for (int i = 0; i < students.Count; i++)
            {
                if (students[i]._ID == this._ID)
                {
                    students[i] = this;
                    DataUpdated = true;
                }
            }

            _SaveStudentDataIntoFile(students);

            return DataUpdated;
        }

        public bool Delete()
        {
            List<clsStudent> students = GetAllStudents();
            bool DataIsDeleted = false;
            for (int i = 0; i < students.Count; i++)
            {
                if (students[i]._ID == this._ID)
                {
                    students.Remove(students[i]);
                    DataIsDeleted = true;
                }
            }

            _SaveStudentDataIntoFile(students);

            return DataIsDeleted;
        }
    }
}
