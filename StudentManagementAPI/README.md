# Student Management API

## 📌 Project Overview
A Student Management RESTful API built using ASP.NET Core Web API. The project provides endpoints to manage student records, including creating, retrieving, updating, deleting, searching, and filtering students.

## 🛠️ Technologies Used
- C#
- ASP.NET Core Web API
- SQL Server
- Entity Framework Core
- DTOs (Data Transfer Objects)
- Dependency Injection
- Swagger / OpenAPI

## 🏗️ Architecture
The project uses a Service Layer to separate business logic from the API controllers.

- **Controllers:** Handle incoming HTTP requests and return appropriate responses.
- **IStudentService:** Defines the student-related service operations.
- **StudentService:** Implements the business logic for student operations.
- **DTOs:** Transfer data between the client and the API without exposing entity models directly.

## ✨ Features
- Retrieve all students.
- Add a new student.
- Get a student by ID.
- Update student information.
- Delete a student.
- Search for students.
- Filter students by age.
- Retrieve a subset of students.
- Partially update a student's age.
- Separate business logic using the Service Layer.
- Use DTOs for data transfer.

## 🔗 API Endpoints

| HTTP Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Student` | Get all students |
| POST | `/api/Student` | Create a new student |
| GET | `/api/Student/{id}` | Get student by ID |
| PUT | `/api/Student/{id}` | Update student |
| DELETE | `/api/Student/{id}` | Delete student |
| GET | `/api/Student/Search` | Search students |
| GET | `/api/Student/FilterWithAge` | Filter students by age |
| GET | `/api/Student/SubStudent` | Retrieve a subset of students |
| PATCH | `/api/Student/{id}/age` | Update student age |
| GET | `/api/Student/Filtering` | Apply filtering operations |

## 🚀 Getting Started

1. Clone the repository:
   ```bash
   git clone YOUR_REPOSITORY_URL
   ```

2. Open the solution in Visual Studio.

3. Configure the SQL Server connection string in `appsettings.json`.

4. Restore NuGet packages:
   ```bash
   dotnet restore
   ```

5. Apply database migrations if applicable:
   ```bash
   dotnet ef database update
   ```

6. Run the application:
   ```bash
   dotnet run
   ```

7. Open Swagger UI to explore and test the API endpoints.

## 👩‍💻 Author
Gehad Ahmed
