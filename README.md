# InventoryManager

**Author:** Onur Furkan Pehlivanoğlu  
**Technologies:** ASP.NET Core MVC, C#, Entity Framework Core, Razor Pages, Bootstrap  

---

## Project Overview

InventoryManager is a full-stack web application built using **ASP.NET Core MVC**.

The project demonstrates the implementation of the Model-View-Controller (MVC) architecture, user authentication, and product management with database integration using Entity Framework Core.

This project was developed to strengthen backend development skills and demonstrate practical MVC architecture knowledge for internship applications.

---

## Features

### 🔐 User Management
- User registration
- Login and logout functionality
- Basic authentication workflow
- Server-side validation

### 📦 Product Management
- List products
- View product details
- Create new products
- Update existing products
- Delete products (CRUD operations)

### 🎨 Frontend
- Razor Views
- Bootstrap-based responsive design
- Clean and structured UI

---

## Project Structure
- InventoryManager/
- ├── Controllers/ # Handles HTTP requests
- ├── Models/ # Data models and DbContext
- ├── Views/ # Razor view files
- ├── wwwroot/ # Static files (CSS, JS)
- ├── appsettings.json # Database configuration
- └── InventoryManager.sln


---

## Technologies Used

- ASP.NET Core MVC
- C#
- Entity Framework Core
- SQL Server / LocalDB
- Razor Pages
- Bootstrap

---

## How to Run

### Using Visual Studio

1. Open `InventoryManager.sln`
2. Restore NuGet packages
3. Build the solution
4. Run using IIS Express or Kestrel

---

### Using .NET CLI

```bash
cd InventoryManager
dotnet restore
dotnet build
dotnet run
```
Then open:
```text
https://localhost:5001
```
---

## Learning Outcomes

### This project demonstrates:
- Understanding of MVC design pattern
- Backend development with ASP.NET Core
- Database integration using EF Core
- CRUD operation implementation
- Razor view rendering and routing
- Authentication workflow basics

---
