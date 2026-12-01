# Leave Management System – Grifindo Lanka Toys (Pvt) Ltd.

An academic HND Computing project: a C# Windows Forms leave-management application with separate administrator and employee applications, backed by Microsoft SQL Server. Developed individually as an HND project.

> **Academic project notice:** Grifindo Lanka Toys (Pvt) Ltd. is the scenario used for this coursework. This repository is an independent academic project and is not an official system or endorsement by that company. Do not upload real employee information or company data.

## Applications

### Administrator application
The administrator-side Windows Forms application includes screens/code for administrator login, employee registration and viewing, leave categories, leave approval and leave updates.

### Employee application
The employee-side Windows Forms application includes employee login, leave application and leave viewing.

## Technology stack

- C#
- Windows Forms
- .NET Framework 4.5 (as configured in the original project files)
- Microsoft SQL Server
- ADO.NET / `System.Data.SqlClient`
- SQL

## Repository structure

```text
Leave-Management-System/
├── Admin login/
│   ├── Admin login.sln
│   └── Admin login/                 # Administrator WinForms project
├── Employee Leave Registration/
│   ├── Employee Leave Registration.sln
│   └── Employee Leave Registration/ # Employee WinForms project
├── GrifindoLanka Toys Database(E220493).sql
├── screenshots/                    # Add your own application screenshots here
├── README.md
└── .gitignore
```

## Setup notes

1. Install Visual Studio with the .NET desktop development workload and the .NET Framework 4.5 targeting/developer pack if required by your Visual Studio version.
2. Install Microsoft SQL Server and SQL Server Management Studio (SSMS).
3. Open the SQL script at `GrifindoLanka Toys Database(E220493).sql` in SSMS and execute it to create the `GrifindoLanka_Toys` database and its tables. Review the script before running it.
4. Open each solution file (`.sln`) in Visual Studio.
5. In both `App.config` files, replace `YOUR_SQL_SERVER` with your own SQL Server instance name. The cleaned sample configuration uses Windows Integrated Security.
6. The original C# files also contained inline SQL connection strings. Those have had the original machine name and database password removed and replaced with safe placeholders. Before running, update those connection strings to match your own local SQL Server configuration. Never commit real passwords or production credentials.
7. The administrator login in `Admin Login.cs` has been changed to placeholder values (`CHANGE_ME_ADMIN_USERNAME` and `CHANGE_ME_ADMIN_PASSWORD`). Set your own local test credentials before running. Do not use real or reused passwords, and do not commit working credentials.
8. Build and run the administrator and employee applications separately.

## Current setup limitations to review

- The supplied SQL script creates the database tables, but the C# source queries a view named `Emp_Leave_View`. That view is not defined in the supplied SQL script, so you may need to create the required view in SQL Server before all screens that use it will work.
- The project files target the older .NET Framework 4.5. Compatibility with newer Visual Studio installations has not been tested in this prepared package.
- This package has been cleaned for repository sharing, but it has not been compiled or runtime-tested after cleanup.

## Screenshots

Add screenshots of the actual application interface to the `screenshots/` folder. Use only screenshots with fictional test data. Blur or remove names, addresses, passwords, employee IDs and any other personal or confidential information.

## Security and academic-use notes

- This repository is a cleaned academic source-code snapshot, not a security-audited or production-ready HR system.
- The original project used hardcoded database connection details and a hardcoded administrator login. Machine-specific details and working credential strings found in the source were replaced before publication.
- The database schema includes a `User_Password` column. The original design should not be used with real users without implementing secure password hashing, parameterized authentication queries, access controls and other security improvements.
- Use fictional sample records only.
- Review all files and screenshots before making the repository public.

## Author

Amra Naseer – HND Computing (academic project)
