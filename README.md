

# 🎮 GameStoreSystem

### A Desktop-Based Game Store Management System

GameStoreSystem is a desktop application developed using **C# Windows Forms and Microsoft SQL Server**. It is designed to manage game store operations through a role-based interface for administrators and customers.

The project demonstrates object-oriented programming, database management, authentication, and CRUD operations in a desktop application.

**C# · .NET Framework · Windows Forms · SQL Server**

---

## Overview

The Game Store Management System provides separate interfaces for administrators and customers.

It was developed to demonstrate how a desktop application can interact with a relational database while maintaining structured application logic and role-based access.

## Key Features

- **User Authentication** — Login and registration functionality.
- **Role-Based Access** — Separate Admin and Customer interfaces.
- **Admin Management** — Administrative operations for managing store data.
- **Customer Interface** — Customer-facing application functionality.
- **CRUD Operations** — Create, read, update, and delete database records.
- **Database Integration** — SQL Server integration for persistent data storage.
- **Object-Oriented Design** — Organized application logic using classes and services.
- **Relational Database Design** — Database structure designed with normalization principles.

## Technologies Used

| Technology | Purpose |
|---|---|
| C# | Application development |
| .NET Framework | Desktop application framework |
| Windows Forms | Graphical user interface |
| Microsoft SQL Server | Database management |
| SQL Server Management Studio | Database administration |
| ADO.NET | Database connectivity |

## Application Structure

The project follows a layered organization to separate responsibilities.

| Component | Responsibility |
|---|---|
| Forms | User interface and interaction |
| Models | Application data structures |
| Services | Business logic and authentication |
| DatabaseHelper | Database connectivity and operations |

Key components include authentication forms, database helper functionality, and service classes.

## Project Architecture

The application follows an object-oriented approach with separate responsibilities for interface handling, business logic, and database operations.

```text
GameStoreSystem/
│
├── Forms/
│   ├── LoginForm
│   ├── RegisterForm
│   ├── Admin
│   └── Customer
│
├── Models/
│
├── Services/
│   └── AuthService
│
├── DatabaseHelper
│
└── README.md
```

*The structure above illustrates the main architectural components; consult the source archive for the exact project directory structure.*

## Getting Started

### Prerequisites

- Windows
- Visual Studio with .NET Framework development support
- Microsoft SQL Server
- SQL Server Management Studio (SSMS)

### Installation

1. Clone this repository:

   ```bash
   git clone https://github.com/Fahmid-Ahmed-Siam/GameStoreSystem.git
   ```

2. Extract `GameStoreSystem-Source.zip` if you want to use the archived project.

3. Open the `.sln` solution file in Visual Studio.

4. Configure the SQL Server connection string according to your local database setup.

5. If the project archive includes a database SQL script, execute it in SQL Server Management Studio to create the required database and tables.

6. Build and run the application from Visual Studio.

**Note:** The database connection settings may need to be adjusted for your local SQL Server instance. No default login credentials are assumed.

## Learning Outcomes

Through this project, I gained practical experience with:

- Developing desktop applications using C# and Windows Forms.
- Implementing authentication and role-based application flows.
- Connecting C# applications with SQL Server.
- Performing database CRUD operations.
- Applying object-oriented programming principles.
- Organizing application logic into separate components.
- Understanding relational database design and normalization.

## Project Archive

The complete project source is available in the repository as a ZIP archive.

**[Download GameStoreSystem Source](./GameStoreSystem-Source.zip)**

Extract the archive to access the project files and open the solution in Visual Studio.

## Future Improvements

- Improve the user interface and overall user experience.
- Strengthen authentication and authorization.
- Add additional game inventory and sales management functionality.
- Improve database transaction handling.
- Add reporting and analytics features.
- Improve application testing and documentation.

## Author

**Syed Fahmid Ahmed Siam**

Computer Science & Engineering Student

- GitHub: [@Fahmid-Ahmed-Siam](https://github.com/Fahmid-Ahmed-Siam)
- Project Repository: [GameStoreSystem](https://github.com/Fahmid-Ahmed-Siam/GameStoreSystem)

---

*Developed as a C# desktop application project to explore database-driven software development and object-oriented programming.*

