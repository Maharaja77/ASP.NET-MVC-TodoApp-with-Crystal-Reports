# 📝 TodoApp - ASP.NET MVC + Crystal Reports

## 📌 Project Overview

This is a simple **Todo Application** built using **ASP.NET MVC** with integration of **SAP Crystal Reports** to generate dynamic reports in PDF format.

The application allows users to:

* Create and manage tasks
* Filter tasks by status
* Generate reports in PDF format

---

## 🏗️ Project Structure

```
TodoApp/
│
├── Controllers/
│   └── TodoController.cs        # Handles report request & logic
│
├── Models/
│   └── TaskModel.cs             # Task entity model
│
├── Views/
│   ├── Home/
│   │   └── Index.cshtml         # UI with dropdown + button
│   │
│   └── Todo/
│       └── View.cshtml          # (optional - not used in PDF mode)
│
├── Report/
│   └── TodoReport.rpt           # Crystal Report file
│
├── Scripts/
│   └── (JS for report trigger)
│
├── Web.config                  # DB connection string
│
└── bin/
    └── CrystalDecisions.*.dll  # Crystal runtime libraries
```

---

## 🚀 Technologies Used

* ASP.NET MVC (.NET Framework)
* C#
* SQL Server
* SAP Crystal Reports
* JavaScript / HTML

---

## 🗄️ Database Setup

```sql id="sql1"
CREATE DATABASE TodoDB
GO

USE TodoDB

CREATE TABLE Tasks (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Title NVARCHAR(100),
    Status NVARCHAR(20),
    CreatedDate DATETIME
)

INSERT INTO Tasks VALUES ('Learn C#', 'Pending', GETDATE())
INSERT INTO Tasks VALUES ('Build Project', 'Done', GETDATE())
```

---

## ⚙️ Stored Procedure

```sql id="sql2"
CREATE PROCEDURE GetTasks
    @Status NVARCHAR(20) = NULL
AS
BEGIN
    SELECT * FROM Tasks
    WHERE (@Status IS NULL OR Status = @Status)
END
```

---

## 📊 Crystal Report Details

* File: `TodoReport.rpt`
* Data Source: SQL Server
* Stored Procedure: `GetTasks`
* Parameter: `Status`
* Output Format: PDF

---

## 🔄 Application Flow

```
UI (Index.cshtml)
        ↓
JavaScript (button click)
        ↓
TodoController (GetReport)
        ↓
Crystal Report (.rpt)
        ↓
SQL Server (Stored Procedure)
        ↓
PDF Report Generated
```

---

## 🖥️ How to Run

1. Clone this repository
2. Open in Visual Studio 2022
3. Setup database in SQL Server
4. Update connection string in `Web.config`
5. Run project (F5)
6. Click **Generate Report**

---

## 📸 Output

* Generates PDF report of tasks
* Supports filtering (Pending / Done)

* <img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/63583ea3-015c-46ce-b76c-00c6483ebee4" />

  <img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/e37b0abc-671d-4431-8670-d1da55424c19" />

  <img width="1366" height="768" alt="image" src="https://github.com/user-attachments/assets/904e6f0a-b7e1-46e9-ae35-a3d7499a7610" />


---

## ❗ Important Notes

* Install Crystal Reports Runtime
* `.rpt` path: `/Report/TodoReport.rpt`
* MVC does NOT support Crystal Viewer → using PDF export

---

## 👨‍💻 Author

* Maharaja R 
---

## ⭐ Support

If you like this project, give it a ⭐ on GitHub!

---


