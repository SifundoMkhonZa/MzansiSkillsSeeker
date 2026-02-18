# MzansiSkillsSeeker 🚀

MzansiSkillsSeeker is a RESTful ASP.NET Core Web API designed to connect job seekers and employers for short-term, skill-based tasks.

This project demonstrates backend architecture, authentication, database design, and role-based access control using modern .NET technologies.

---

## 🔧 Tech Stack

- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- JWT Authentication
- Role-Based Authorization
- RESTful API Design
- Swagger (API Testing)

---

## 🏗️ Project Architecture

The project follows a clean structured architecture:

- **Controllers** – Handle API requests
- **Models** – Database entities
- **DTOs** – Data transfer objects
- **Data** – DbContext & EF Core configuration
- **Helpers** – JWT token generation
- **Enums** – Status and system constants
- **Migrations** – Database schema history

---

## 🔐 Features Implemented

- User Registration (JobSeeker / Hire roles)
- Secure Login with JWT Authentication
- Task Creation
- Task Applications
- Task Rating System
- Role-based authorization
- Entity relationships (User ↔ Skills ↔ Tasks)

---

## 📊 Database Design

The system includes:

- Users (TPH inheritance: JobSeeker & Hire)
- Departments
- Skills
- Tasks
- Task Applications
- Ratings
- UserSkills (Many-to-Many)

---

## 🧪 API Testing

Swagger UI is enabled for testing endpoints.

Run the project and navigate to:

