# Simple Student Management System
A Windows Forms application built with C# to manage student records through a simple and 
user-friendly graphical interface.

---

## Project Overview

Simple Student Management System provides a straightforward way to manage student records through a desktop application. It implements the fundamental CRUD (Create, Read, Update, and Delete) operations, enabling users to add new students, browse their records in a ListView, view detailed information about individual students, update existing records, and delete them when needed. The application brings these operations together in a simple graphical interface, making student record management more organized and accessible.

The screenshots below illustrate the application's interface and demonstrate its main functionalities.
1. Main Screen
<img width="1920" height="1080" alt="SimpleStudentManagementSystemScreen_LaenRd9YnL" src="https://github.com/user-attachments/assets/5dbcb56d-8e35-4020-88ae-d6983e595498" />

2. Add New Student Screen
<img width="1920" height="1080" alt="jSU1AuOIsP" src="https://github.com/user-attachments/assets/56b1d94a-604c-4414-8699-fa2408690070" />
<img width="1920" height="1080" alt="EdDiKm0Wn8" src="https://github.com/user-attachments/assets/e2f7e4b8-dd1d-424a-b7b1-2240505b1f58" />


1. View Full Details
<img width="1920" height="1080" alt="TZBRBcR1SG" src="https://github.com/user-attachments/assets/798b8737-e6e3-4033-83f4-605e000bfe3f" />


2. Edit Student Screen
<img width="1920" height="1080" alt="ftOHrOVrYc" src="https://github.com/user-attachments/assets/ebf9a2db-4b35-43e5-870b-20a7537e01dc" />


1. Delete Student 
<img width="1920" height="1080" alt="8Sg8Gk5eL8" src="https://github.com/user-attachments/assets/8c16a5af-f25e-46bb-a924-74ee699aa8e6" />


---
## Project Structure
```text
SimpleStudentManagementSystem/
│
├── Classes/
│   └── clsStudent.cs
│
├── Forms/
│   ├── frmAddNewStudent.cs
│   ├── frmMainScreen.cs
│   ├── frmMessageBox.cs
│   ├── frmUpdateStudent.cs
│   └── frmViewStudentDetails.cs
│
├── Resources/
│   ├── Data/
│   │   └── StudentsData.json
│   ├── Icons/
│   └── Images/
│
├── Properties/
├── References/
│
├── App.config
├── AppIcon.ico
├── Program.cs
└── README.md
```
### Directory Description

| Directory / File | Description |
|---|---|
| `Classes/` | Contains the student class and its properties. |
| `Forms/` | Contains the application's forms and user interfaces. |
| `Resources/Data/` | Stores student records in JSON format. |
| `Resources/Icons/` | Contains icons used throughout the application. |
| `Resources/Images/` | Stores images used by the application. |
| `Properties/` | Contains project properties and application settings. |
| `References/` | Contains references to external libraries and assemblies. |
| `App.config` | Contains application configuration settings. |
| `AppIcon.ico` | Defines the application's icon. |
| `Program.cs` | Contains the application entry point. |

---
