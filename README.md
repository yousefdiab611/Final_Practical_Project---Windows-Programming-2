# Final Practical Project - Windows Programming 2

ASP.NET Core MVC university management system built for the Windows Programming 2 practical assignment. The project demonstrates a clean MVC structure, Entity Framework Core with a Code-First SQLite database, server-side validation using data annotations, and basic automated controller tests.

## Overview

This application manages the core entities of a small university portal:

- Instructors
- Departments
- Courses
- Trainees
- Course results

The UI is built with Razor views and Bootstrap, while the backend uses ASP.NET Core MVC and Entity Framework Core. On startup, the application applies migrations automatically and seeds initial demo data into the database.

## Features

- Dashboard-style landing page with quick navigation to all modules
- Instructor module with:
  - list page
  - search by name
  - details page
  - create form
  - edit form
- Department module with:
  - list page
  - create form
  - edit form
- Course module with:
  - list page
  - create form
  - edit form
- Trainee module with:
  - list page
  - create form
  - edit form
- Entity validation using `DataAnnotations`
- Automatic database migration on application startup
- Initial seed data for easier evaluation and demonstration
- xUnit tests covering core `InstructorController` behavior

## Tech Stack

- ASP.NET Core MVC
- .NET 10
- Entity Framework Core
- SQLite
- Razor Views
- Bootstrap 5
- xUnit

## Project Structure

```text
UniversityAssignment.slnx
UniversityAssignment.Web/
  Controllers/
  Data/
  Migrations/
  Models/
  ViewModels/
  Views/
  wwwroot/
UniversityAssignment.Tests/
  InstructorControllerTests.cs
```

## Architecture Summary

### 1. Presentation Layer

The `Views` folder contains Razor pages for each module. Shared layout and navigation live in `Views/Shared/_Layout.cshtml`, and the home page overview is defined in `Views/Home/Index.cshtml`.

### 2. Controller Layer

Each controller is responsible for handling requests, reading or writing data through Entity Framework Core, and returning the appropriate Razor view:

- `HomeController`
- `InstructorController`
- `DepartmentController`
- `CourseController`
- `TraineeController`

### 3. Data Layer

`ApplicationDbContext` defines the database sets and relationships between entities. `DbInitializer` seeds the database with sample departments, courses, instructors, trainees, and results.

### 4. Database Strategy

The project uses a Code-First approach with EF Core migrations. On startup, the app runs:

1. `Database.Migrate()`
2. `DbInitializer.Seed(context)`

This means the schema is created or updated automatically when the app starts.

## Data Model

### Department

Stores the department name and manager, and relates to courses, instructors, and trainees.

### Course

Stores:

- course name
- total degree
- minimum passing degree
- number of hours
- linked department

### Instructor

Stores:

- name
- image file name
- salary
- address
- department
- course

### Trainee

Stores:

- name
- image file name
- address
- grade
- department

### CrsResult

Represents the relationship between a trainee and a course along with the trainee's degree in that course.

## Validation

The models use `DataAnnotations` such as:

- `[Required]`
- `[StringLength]`
- `[Range]`
- `[Display]`
- `[ForeignKey]`

These attributes are used to enforce input rules and improve form labels in the UI.

## Seed Data

The application seeds demo records on first startup, including:

- 2 departments
- 3 courses
- 3 instructors
- 2 trainees
- 2 course results

This allows the project to be reviewed immediately without manual data entry.

## Getting Started

### Prerequisites

- .NET SDK 10.0 or later
- Git

### Clone the Repository

```bash
git clone https://github.com/yousefdiab611/Final_Practical_Project---Windows-Programming-2.git
cd Final_Practical_Project---Windows-Programming-2
```

### Restore Dependencies

```bash
dotnet restore UniversityAssignment.slnx
```

### Run the Application

```bash
cd UniversityAssignment.Web
dotnet run
```

By default, the application runs using the launch profile on:

- `http://localhost:5080`
- `https://localhost:7080`

You can also run explicitly on HTTP:

```bash
ASPNETCORE_URLS=http://localhost:5080 dotnet run
```

## Database Configuration

The default connection string is stored in:

`UniversityAssignment.Web/appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=university-assignment.db"
  }
}
```

The database file is created locally at runtime and is intentionally ignored from version control.

## Running Tests

```bash
dotnet test UniversityAssignment.slnx
```

Current automated coverage focuses on the `InstructorController`, including:

- returning all instructors when no search text is provided
- filtering instructors by name
- returning `NotFound` for an unknown details ID
- loading dropdown data for create view

## Key Files

- `UniversityAssignment.Web/Program.cs`
  - application startup, DI registration, migrations, seed data, routing
- `UniversityAssignment.Web/Data/ApplicationDbContext.cs`
  - database sets and entity relationships
- `UniversityAssignment.Web/Data/DbInitializer.cs`
  - initial seed data
- `UniversityAssignment.Web/Controllers/InstructorController.cs`
  - instructor list, search, details, create, and edit logic
- `UniversityAssignment.Tests/InstructorControllerTests.cs`
  - automated tests for controller behavior

## Notes

- The project currently focuses on create, read, update workflows.
- Delete operations are not implemented in the current version.
- Image fields store file names as text and do not currently implement upload handling.

## Author

Yousef Diab

Built as a practical assignment project for Windows Programming 2.
