BasmotiAPP

A simple ASP.NET Core MVC web application built as a training project to practice software development skills, database integration, and clean coding practices.

 Features

User management (Add / Edit / Delete).

Product management with SQL Server database integration.

ASP.NET Core MVC layered architecture.

Entity Framework Core for ORM and migrations.

Bootstrap & CSS for responsive design.

Admin page for adding test data.

 Tech Stack

Backend: ASP.NET Core, C#

Frontend: HTML5, CSS3, Bootstrap

Database: SQL Server (with EF Core Migrations & optional SQL script)

Version Control: Git + GitHub

 Note :

The database itself is not uploaded with this repository, so you may notice some missing images or seeded data.
The main focus of this project is on source code quality, project structure, and backend logic.

 How to Run the Project

Clone the repository:

git clone https://github.com/salahkmusleh/BasmotiAPP.git
cd BasmotiAPP


Restore dependencies:

dotnet restore


Apply migrations to create the database:

dotnet ef database update


 Alternatively, run the included database_script.sql in SQL Server to create the schema and sample data manually.

Run the project locally:

dotnet run


Open in your browser:

https://localhost:5001


Test via the Admin page:

Navigate to /Admin after running the app.

You can add products, users, and other test data directly to verify functionality.

 About the Project

This project was developed as part of my learning journey in .NET development.
It demonstrates my ability to:

Build a full-stack web application.

Work with relational databases and Entity Framework Core.

Apply maintainable architecture and clean coding practices.

 Author
Salah Musleh
LinkedIn: linkedin.com/in/salahmusleh
Email: salahkmusleh@gmail.com
