DVLD – Driving & Vehicle License Department

A desktop application developed using C# and Windows Forms, following a layered architecture to organize the application into separate responsibilities.

Project Overview

DVLD is a desktop software project designed to manage driving license department operations.

The application is structured into three main projects to separate presentation, business logic, and data access responsibilities.

Architecture

The solution follows a three-layer architecture:

DVLD
│
├── DVLD
│   └── Presentation Layer
│
├── DVLD_Business
│   └── Business Logic Layer
│
└── DVLD_DataAccess
    └── Data Access Layer

1. Presentation Layer – DVLD

Responsible for the graphical user interface and user interactions.

2. Business Logic Layer – DVLD_Business

Responsible for application business rules and processing operations.

3. Data Access Layer – DVLD_DataAccess

Responsible for database communication and data operations.

Technologies Used

- C#
- Windows Forms (WinForms)
- .NET
- SQL Server
- Visual Studio

Project Structure

The solution contains three separate projects:

Project| Responsibility
DVLD| User Interface
DVLD_Business| Business Logic
DVLD_DataAccess| Database Operations

Getting Started

Prerequisites

- Visual Studio
- .NET development tools compatible with the project
- Microsoft SQL Server

Installation

1. Clone the repository:
   
   git clone YOUR_REPOSITORY_URL

2. Open "DVLD.sln" using Visual Studio.

3. Configure the database connection string according to your SQL Server environment.

4. Restore the required dependencies.

5. Build the solution.

6. Run the application.

Database

The application uses SQL Server for database management.

Database creation scripts and setup instructions will be documented here.

Project Goals

- Apply layered architecture principles.
- Separate business logic from data access.
- Practice object-oriented programming.
- Build a structured desktop application.
- Improve software development and database design skills.

Author

Mohammed Jameel

IT Student | Software Developer

---

This project is part of my software development learning journey.
