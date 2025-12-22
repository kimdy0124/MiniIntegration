# MiniIntegration – C# Systems Integration Demo

## Overview
This project is a simplified systems integration demo that simulates how student and enrollment data can flow between a Student Information System (PowerSchool) and a Learning Management System (Brightspace).

The application fetches data from a mock PowerSchool source, stores it in a local database using Entity Framework Core, and then sends the processed data to a mock Brightspace endpoint.

This project is designed to demonstrate core concepts in systems integration, data transformation, and application support.

---

## Why This Project Matters
In real-world education environments, systems like SIS and LMS must stay in sync to ensure accurate student records, enrollments, and reporting.

This project demonstrates:
- Application development using C# and .NET
- Data integration patterns (fetch → transform → store → send)
- Entity Framework Core for database interaction
- Clear separation of concerns for maintainability
- Readable, testable integration logic

---

## How It Works (Simple Explanation)
1. Fetch student and enrollment data from PowerSchool
2. Save the data into a local database
3. Send the data to Brightspace

In simple terms:
**Get data → write it down → deliver it to another system**

---

## Project Structure
MiniIntegration/
Program.cs # Application entry point
appsettings.json # Configuration (not committed)
Data/
AppDbContext.cs # Database context (EF Core)
Entities.cs # Database entity definitions
Integration/
Models.cs # External system data models
PowerSchoolClient.cs # Simulated PowerSchool data source
BrightspaceClient.cs # Simulated Brightspace destination
Mapper.cs # Data transformation logic
SyncService.cs # Orchestrates the integration flow


---

## Technologies Used
- C# (.NET 8)
- Entity Framework Core
- SQLite (can be swapped with SQL Server)
- Dependency Injection
- Logging
- JSON-based configuration

---

## How to Run
'''bash
dotnet restore
dotnet run

---

## Sample Execution Output
Starting data synchronization...
Fetched 5 students from PowerSchool
Saved records to database
Sent enrollment data to Brightspace
Synchronization completed successfully

---
## Notes

-PowerSchool and Brightspace are simulated using mock data
-The architecture mirrors real-world enterprise integration patterns
-Designed as a learning and demonstration project
