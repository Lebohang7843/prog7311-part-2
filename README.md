PROG7311 Part 2
📌 Project Overview
This project is part of the PROG7311 coursework (Part 2). It is an ASP.NET Core MVC web application designed to manage:

Clients

Contracts

Service Requests

The system allows users to create, view, and manage records efficiently using a structured database.

⚠️ Repository Note
I initially accepted the invitation to the original repository, but it did not go through successfully.
As a result, I created my own repository for submission:

👉 https://github.com/Lebohang7843/prog7311-part-2

🚀 Features
✅ Client Management (Create, View)

✅ Contract Management (Linked to Clients)

✅ Service Request Management (Linked to Contracts)

✅ Entity Framework Core Database Integration

✅ Unit Testing using xUnit

✅ In-Memory Database for testing

🛠️ Technologies Used
ASP.NET Core MVC

C#

Entity Framework Core

SQL Server

xUnit (Unit Testing)

Bootstrap (UI Styling)

🧪 Unit Testing
Unit tests are implemented in a separate test project:

Tests database operations using InMemoryDatabase

Covers:

Adding Clients

Adding Contracts

Adding Service Requests

To run tests:

Test → Test Explorer → Run All
🗄️ Database Setup
Ensure SQL Server is running and update your connection string in:

appsettings.json
Then run:

Add-Migration InitialCreate
Update-Database
▶️ How to Run the Project
Open the solution in Visual Studio

Build the solution

Run the project (Ctrl + F5)

Navigate through the app using the menu

📂 Project Structure
PROGPOE
 ├── Controllers
 ├── Models
 ├── Views
 ├── Data (DbContext)
 └── Program.cs

PROGPOE.Tests
 └── Unit Tests
✅ Status
✔ Fully functional
✔ Database connected
✔ Unit tests passing

📸 (Optional for submission)
Include screenshots of:

Running application

Database records

Test results (all passing)

👤 Author
Lebohang Selematsela
