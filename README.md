
# Simple Student Management System

## Table of Contents

- [Project Overview](#project-overview)
- [Screenshots](#screenshots)
- [Project Structure](#project-structure)
- [Directory Description](#directory-description)
- [Key Files Description](#key-files-description)
- [Project Documentation](#project-documentation)
- [How to Run](#how-to-run)
- [About the Author](#about-the-author)

---

## Project Overview

Simple Student Management System provides a straightforward way to manage student records through a desktop application. It implements the fundamental CRUD (Create, Read, Update, and Delete) operations, enabling users to add new students, browse their records in a ListView, view detailed information about individual students, update existing records, and delete them when needed.

The application brings these operations together in a simple graphical interface, making student record management more organized and accessible.

---

## Screenshots

<details>
<summary>View Project Screenshots</summary>

### 1. Main Student Screen

![Main Student Screen](ProjectScreenshoots/MainStudent.png)

### 2. Add New Student Screen

![Add New Student Screen](ProjectScreenshoots/AddNewStudentScreen1.png)

### 3. Update Student Screen

![Update Student Screen](ProjectScreenshoots/UpdateScreen.png)

### 4. View Student Details Screen

![View Student Details Screen](ProjectScreenshoots/VeiwStudentDetails.png)

### 5. Delete Student Screen

![Delete Student Screen](ProjectScreenshoots/DeleteScreen.png)

</details>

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

## Key Files Description

### Classes

- **clsStudent.cs:** Defines the Student class and its properties, representing student records in the application.

### Forms

- **frmMainScreen.cs:** Manages the main application interface and provides access to student management operations.
- **frmAddNewStudent.cs:** Handles adding new student records.
- **frmUpdateStudent.cs:** Handles updating existing student information.
- **frmViewStudentDetails.cs:** Displays detailed information about a selected student.
- **frmMessageBox.cs:** Provides custom message dialogs for displaying notifications and confirmation messages.

### Resources

- **StudentsData.json:** Stores student records in JSON format.

---

## Project Documentation

Additional documentation covering the project's design, structure, and implementation is maintained in Notion.

---

## How to Run

1. Open **Visual Studio 2022**.

2. Select **Clone a repository** from the start window.

3. Enter the repository URL:

   `https://github.com/amr3a/StudentManagmentSystemGUI.git`

4. Choose a local folder and click **Clone**.

5. Open the solution file in Visual Studio.

6. Select **Build → Build Solution**.

7. Press **F5** to run the application.

---

## About the Author

**Developed By:** amr3a

This project was developed using C# and Windows Forms as part of my learning journey in software engineering and desktop application development.
