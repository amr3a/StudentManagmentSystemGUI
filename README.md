# Simple Student Management System
A Windows Forms application built with C# to manage student records through a simple and 
user-friendly graphical interface.

---

## Project Overview

Simple Student Management System provides a straightforward way to manage student records through a desktop application. It implements the fundamental CRUD (Create, Read, Update, and Delete) operations, enabling users to add new students, browse their records in a ListView, view detailed information about individual students, update existing records, and delete them when needed. The application brings these operations together in a simple graphical interface, making student record management more organized and accessible.

The screenshots below illustrate the application's interface and demonstrate its main functionalities.
1. Main Screen
![SimpleStudentManagementSystemScreen_LaenRd9YnL](assets/SimpleStudentManagementSystemScreen_LaenRd9YnL.png)

2. Add New Student Screen
![jSU1AuOIsP](assets/jSU1AuOIsP.png)

1. View Full Details
![TZBRBcR1SG](assets/TZBRBcR1SG.png)

2. Edit Student Screen
![ftOHrOVrYc](assets/ftOHrOVrYc.png)

1. Delete Student 
![8Sg8Gk5eL8](assets/8Sg8Gk5eL8.png)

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
