# 🎓 EduHub
### Empowering Education Through Technology

<p align="center">
  <img src="https://img.shields.io/badge/Project-EduHub-6C63FF?style=for-the-badge" />
  <img src="https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" />
  <img src="https://img.shields.io/badge/Language-C%23-239120?style=for-the-badge&logo=csharp&logoColor=white" />
  <img src="https://img.shields.io/badge/Database-SQL%20Server-CC2927?style=for-the-badge&logo=microsoftsqlserver&logoColor=white" />
  <img src="https://img.shields.io/badge/ORM-Entity%20Framework-512BD4?style=for-the-badge" />
</p>

<p align="center">
  <b>A comprehensive online learning platform that connects students with educational content and creates an organized, engaging digital learning experience.</b>
</p>

---

## 📌 Table of Contents

- [About The Project](#-about-the-project)
- [Project Vision](#-project-vision)
- [Main Features](#-main-features)
- [User Roles](#-user-roles)
- [Learning Experience](#-learning-experience)
- [Progress Tracking System](#-progress-tracking-system)
- [Technology Stack](#-technology-stack)
- [System Architecture](#-system-architecture)
- [Database Design](#-database-design)
- [Project Structure](#-project-structure)
- [Getting Started](#-getting-started)
- [Future Enhancements](#-future-enhancements)
- [Author](#-author)

---

## 🌟 About The Project

**EduHub** is an online learning management platform built with **ASP.NET Core MVC**. It provides a centralized environment where students can discover courses, access educational materials, learn through video lessons, and track their academic progress.

The platform is designed to organize the learning process into structured courses, sections, and lessons, making educational content easier to navigate and manage.

EduHub also incorporates user authentication, role-based authorization, course reviews, and a dedicated learning progress system to support a more personalized learning journey.

## 🎯 Project Vision

The main objective of EduHub is to make online education more accessible and organized by providing:

- A structured environment for educational content.
- An intuitive course discovery experience.
- A continuous video-based learning experience.
- Transparent learning progress monitoring.
- Secure access for different types of users.

## ✨ Main Features

### 📚 1. Course Discovery & Exploration

Students can explore the available educational content through a dedicated course catalog.

- Browse available courses.
- Search courses by title.
- Filter courses by category.
- Filter courses by price (Free / Paid).
- Filter courses by difficulty level.
- Filter courses based on ratings.
- View detailed course information.
- Explore instructor information and course reviews.

### 🎬 2. Interactive Learning Experience

EduHub provides a structured learning environment that allows students to access course content efficiently.

- Courses are divided into sections and lessons.
- Video-based educational content.
- Organized lesson navigation.
- Resume video playback from the last saved position.
- Track individual lesson completion.
- View overall course completion progress.

### 👤 3. User Authentication & Management

The platform uses ASP.NET Core Identity to manage user accounts and authentication.

- User registration and login.
- Secure authentication.
- Role-based authorization.
- Student and instructor profiles.
- Support for Student, Instructor, and Admin roles.

### ⭐ 4. Course Rating & Reviews

Students can provide feedback about their learning experience.

- Submit course ratings.
- Write course reviews.
- Store student feedback.
- Calculate course average ratings.

### 📊 5. Learning Progress Management

A dedicated progress-tracking mechanism helps students monitor their learning journey.

- Automatically update lesson progress.
- Save the last watched video position.
- Resume lessons without restarting.
- Calculate course completion percentage.
- Maintain completed lesson status.

---

## 👥 User Roles

EduHub supports three main user roles:

<table>
  <tr>
    <th>Role</th>
    <th>Responsibilities</th>
  </tr>
  <tr>
    <td>🎓 Student</td>
    <td>Discover courses, access learning content, watch lessons, track progress, and submit reviews.</td>
  </tr>
  <tr>
    <td>👨‍🏫 Instructor</td>
    <td>Maintain professional profile information and participate in the educational content experience.</td>
  </tr>
  <tr>
    <td>🛡️ Admin</td>
    <td>Access administrative functionality and manage platform users and roles.</td>
  </tr>
</table>

## 🎥 Learning Experience

The learning experience is organized hierarchically:

```text
Course
  │
  ├── Section 1
  │     ├── Lesson 1
  │     ├── Lesson 2
  │     └── Lesson 3
  │
  ├── Section 2
  │     ├── Lesson 4
  │     └── Lesson 5
  │
  └── Section 3
        ├── Lesson 6
        └── Lesson 7
```

This structure allows students to navigate learning materials in a clear and organized way.

## 📈 Progress Tracking System

One of EduHub's important features is its lesson and course progress-tracking mechanism.

### How It Works

1. The student opens an enrolled course.
2. The student selects a lesson.
3. The system tracks the watched percentage.
4. The current playback position is saved.
5. Lesson progress is stored in the database.
6. The overall course progress is calculated from the progress of its lessons.

### Progress Calculation

Course progress is calculated using the average completion percentage of its lessons.

**Example:**

| Lesson | Completion |
|---|---:|
| Lesson 1 | 100% |
| Lesson 2 | 80% |
| Lesson 3 | 60% |
| Lesson 4 | 40% |

**Overall Course Progress: 70%**

This allows students to understand how much of the course they have completed.

---

## 🛠️ Technology Stack

EduHub is developed using a combination of modern backend and frontend technologies.

| Technology | Purpose |
|---|---|
| C# | Backend programming language |
| ASP.NET Core MVC | Web application framework |
| Entity Framework Core | Object-relational mapping and database operations |
| SQL Server | Relational database management |
| ASP.NET Core Identity | Authentication and authorization |
| HTML5 | Web page structure |
| CSS3 | Styling and responsive layouts |
| JavaScript | Client-side functionality |
| Bootstrap | UI components and responsive design |
| Git & GitHub | Version control and source code management |

### Technology Highlights

<p>
  <img src="https://img.shields.io/badge/Backend-ASP.NET%20Core-512BD4?style=flat-square&logo=dotnet&logoColor=white" />
  <img src="https://img.shields.io/badge/Frontend-HTML%20%7C%20CSS%20%7C%20JS-E34F26?style=flat-square" />
  <img src="https://img.shields.io/badge/Database-SQL%20Server-CC2927?style=flat-square&logo=microsoftsqlserver&logoColor=white" />
  <img src="https://img.shields.io/badge/ORM-EF%20Core-512BD4?style=flat-square" />
</p>

## 🏗️ System Architecture

The application follows a layered organization to separate responsibilities and improve maintainability.

| Component | Responsibility |
|---|---|
| Controllers | Handle HTTP requests and coordinate application operations |
| Business Logic | Implement application rules and operations |
| Models | Represent domain entities |
| ViewModels | Transfer data between controllers and views |
| ApplicationDbContext | Manage database operations through EF Core |
| Views | Render the user interface |

### Request Flow

```text
       User Interface
             │
             ▼
          MVC View
             │
             ▼
         Controller
             │
             ▼
       Business Logic
             │
             ▼
    Entity Framework Core
             │
             ▼
        SQL Server
```

## 🗄️ Database Design

The database is managed through Entity Framework Core and contains the main entities required for the platform.

### Main Entities

| Entity | Description |
|---|---|
| ApplicationUser | Stores user account information |
| StudentProfile | Stores student-specific information |
| InstructorProfile | Stores instructor professional information |
| Course | Represents educational courses |
| Category | Organizes courses into categories |
| Section | Groups lessons within a course |
| Lesson | Represents individual learning content |
| CourseEnrollment | Represents student course enrollment |
| LessonProgress | Stores lesson progress and playback position |
| ReviewCourse | Stores student course ratings and comments |

### Key Relationships

- A course belongs to a category.
- A course contains multiple sections.
- A section contains multiple lessons.
- Students enroll in courses.
- Lesson progress is associated with a student's enrollment.
- Students can submit course reviews.

---

## 📂 Project Structure

```text
EduHub/
│
├── ApplicationDBContext/
│   └── EduHubDbContext.cs
│
├── BusinessLogic/
│   └── Business Logic Classes
│
├── Controllers/
│   └── MVC Controllers
│
├── Models/
│   └── Domain Entities
│
├── ViewModels/
│   └── View-Specific Models
│
├── Views/
│   ├── Home/
│   ├── Course/
│   └── Shared/
│
├── wwwroot/
│   ├── css/
│   ├── js/
│   ├── images/
│   └── Videos/
│
├── Program.cs
└── EduHub.csproj
```

---

## 🚀 Getting Started

Follow these steps to set up and run EduHub locally.

### Prerequisites

Make sure you have installed:

- [.NET SDK](https://dotnet.microsoft.com/download)
- [Microsoft SQL Server](https://www.microsoft.com/en-us/sql-server)
- [Visual Studio](https://visualstudio.microsoft.com/)
- [Git](https://git-scm.com/)

### Installation

**1. Clone the repository**

```bash
git clone https://github.com/DoniaEid/EduHub-.git
```

**2. Navigate to the project directory**

```bash
cd EduHub
```

**3. Configure the database**

Update the connection string in `appsettings.json` according to your SQL Server configuration.

**4. Restore dependencies**

```bash
dotnet restore
```

**5. Apply database migrations**

```bash
dotnet ef database update
```

**6. Run the application**

```bash
dotnet run
```

**7. Open the application**

Navigate to the local URL displayed in the terminal.

---

## 🔮 Future Enhancements

Potential improvements that could extend EduHub's capabilities include:

- Advanced course analytics and reporting.
- Enhanced instructor course management.
- Student notifications and reminders.
- Personalized course recommendations.
- Improved learning dashboards.
- Additional interactive learning tools.

---

## 👩‍💻 Author

**Donia Eid**

[![GitHub](https://img.shields.io/badge/GitHub-DoniaEid-181717?style=for-the-badge&logo=github)](https://github.com/DoniaEid)

---

<p align="center">
  <strong>EduHub</strong>
  <br/>
  <i>Learn. Develop. Achieve.</i>
</p>
