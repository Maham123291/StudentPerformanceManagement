# Student Performance Management System


## Technologies Used

- **Backend**: ASP.NET Core MVC (.NET 6)
- **Authentication**: ASP.NET Core Identity
- **Database**: SQL Server
- **ORM**: Entity Framework Core (Code First)
- **Frontend**: Razor Views

## Features

- ✅ User Registration & Authentication
- ✅ Student Management (Add, Edit, Delete, View)
- ✅ Results Management (Record marks for courses)
- ✅ Performance Reports (Total marks, averages)


## Prerequisites

Before running this project, ensure you have the following installed:

- [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0) or later
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Express or Developer Edition)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [Visual Studio Code](https://code.visualstudio.com/)

## Installation & Setup

### Step 1: Clone the Repository
```bash
git clone https://github.com/Maham123291/StudentPerformanceManagement.git
cd StudentPerformanceManagement
```

### Step 2: Update Connection String

Open `appsettings.json` and update the connection string to match your SQL Server instance:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=StudentPerformanceDB;Trusted_Connection=True;MultipleActiveResultSets=true"
}
```

**Common Server Names:**
- `localhost` or `(localdb)\\mssqllocaldb` for LocalDB
- `.` or `localhost\\SQLEXPRESS` for SQL Server Express

### Step 3: Apply Database Migrations

Open a terminal in the project directory and run:
```bash
dotnet ef database update
```

This will create the database and all necessary tables.

### Step 4: Run the Application
```bash
dotnet run
```

Or press `F5` in Visual Studio.

The application will start at `https://localhost:7288` (or similar port).

### Step 5: Register & Login

1. Navigate to `https://localhost:7288`
2. Click **Register** to create a new account
3. Enter your email and password
4. Login with your credentials
5. Start managing students and results!

## Project Structure
```
StudentPerformanceManagement/
├── Controllers/          # MVC Controllers
├── Models/              # Data models and ViewModels
├── Views/               # Razor views
├── Data/                # Database context
├── wwwroot/             # Static files (CSS)
└── appsettings.json     # Configuration file
```

## Usage Guide

### 1. Add Students
- Navigate to **Students** page
- Click **Add New Student**
- Enter student name and age
- Click **Create**

### 2. Add Results
- Navigate to **Add Results** page
- Select a student from dropdown
- Enter course name (e.g., Mathematics, Physics)
- Enter marks (0-100)
- Click **Add Result**

### 3. View Reports
- Navigate to **Reports** page
- View all students with their course results
- See total marks and average scores
- Color-coded performance bars:
  - 🟢 Green: 75% and above
  - 🟡 Yellow: 50-74%
  - 🔴 Red: Below 50%

## Database Schema

### Students Table
- StudentID (Primary Key)
- Name
- Age

### Results Table
- ResultID (Primary Key)
- StudentID (Foreign Key)
- CourseName
- Marks
