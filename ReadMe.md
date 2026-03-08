# StockMaster - Corporate Asset Management System

StockMaster is a backend API designed to manage company assets (laptops, phones, peripherals) and track their assignment to employees. Built with .NET 10, it adheres to Clean Architecture principles and implements the CQRS pattern for scalability and maintainability.

## 🚀 Key Features

 Asset Lifecycle Management Create, track, and manage corporate assets.
 Employee Management Register and update employee records.
 Asset Assignment (Check-inCheck-out)
     Assign available assets to employees.
     Business Rule Validation Ensures an asset cannot be assigned if it's already in use.
     Return assets and automatically update their status and history.
 Reporting View current asset holders and historical assignment data with joined projections.
 Global Error Handling Centralized exception management returning standardized JSON responses.

## 🏗 Architecture & Technologies

The solution is structured using Onion Architecture to ensure separation of concerns

 Core Framework .NET 10 (C#)
 Architecture Clean Architecture (Domain, Application, Infrastructure, API)
 Design Patterns
     CQRS (Command Query Responsibility Segregation) Separates read and write operations.
     Repository Pattern Generic & Specific repositories for data access abstraction.
     Mediator Pattern Decouples request handling using MediatR.
 Data Access Entity Framework Core (Code-First approach, SQL Server).
 Validation FluentValidation with Pipeline Behaviors (Automatic request validation before hitting handlers).
 Object Mapping AutoMapper.
 API Documentation Swagger  OpenAPI.

## 📂 Project Structure

 StockMaster.Domain Enterprise entities and enums (No external dependencies).
 StockMaster.Application Business logic, CQRS handlers, DTOs, Interfaces, and Validators.
 StockMaster.Infrastructure Database context, migrations, and repository implementations.
 StockMaster.API RESTful endpoints and middleware configuration.
# StockMaster - Corporate Asset Management System

StockMaster is a backend API designed to manage company assets (laptops, phones, peripherals) and track their assignment to employees. Built with .NET 10, it adheres to Clean Architecture principles and implements the CQRS pattern for scalability and maintainability.

## 🚀 Key Features

 Asset Lifecycle Management Create, track, and manage corporate assets.
 Employee Management Register and update employee records.
 Asset Assignment (Check-inCheck-out)
     Assign available assets to employees.
     Business Rule Validation Ensures an asset cannot be assigned if it's already in use.
     Return assets and automatically update their status and history.
 Reporting View current asset holders and historical assignment data with joined projections.
 Global Error Handling Centralized exception management returning standardized JSON responses.

## 🏗 Architecture & Technologies

The solution is structured using Onion Architecture to ensure separation of concerns

 Core Framework .NET 10 (C#)
 Architecture Clean Architecture (Domain, Application, Infrastructure, API)
 Design Patterns
     CQRS (Command Query Responsibility Segregation) Separates read and write operations.
     Repository Pattern Generic & Specific repositories for data access abstraction.
     Mediator Pattern Decouples request handling using MediatR.
 Data Access Entity Framework Core (Code-First approach, SQL Server).
 Validation FluentValidation with Pipeline Behaviors (Automatic request validation before hitting handlers).
 Object Mapping AutoMapper.
 API Documentation Swagger  OpenAPI.

## 📂 Project Structure

 StockMaster.Domain Enterprise entities and enums (No external dependencies).
 StockMaster.Application Business logic, CQRS handlers, DTOs, Interfaces, and Validators.
 StockMaster.Infrastructure Database context, migrations, and repository implementations.
 StockMaster.API RESTful endpoints and middleware configuration.

## ⚙️ Getting Started

1.  Clone the repository
    ```bash
    git clone [httpsgithub.comYOUR_USERNAMEStockMaster.git](httpsgithub.comYOUR_USERNAMEStockMaster.git)
    ```

2.  Configure Database
    Update the connection string in `appsettings.json` within the API project.

3.  Apply Migrations
    Run the following command in the solution root to create the database
    ```bash
    dotnet ef database update --project srcStockMaster.Infrastructure --startup-project srcStockMaster.API
    ```

4.  Run the Application
    ```bash
    dotnet run --project srcStockMaster.API
    ```
    Navigate to `httpslocalhost7xxxswagger` to explore the API.

## 🧪 Example API Usage

 `POST apiAssets` - Register a new asset (e.g., MacBook Pro).
 `POST apiAssignments` - Assign the asset to an employee (Validates availability).
 `PUT apiAssetsreturn` - Return the asset (Updates status to 'Available' and logs return date).

---
Developed as a portfolio project to demonstrate proficiency in modern .NET backend architecture.#
## ⚙️ Getting Started

1.  Clone the repository
    ```bash
    git clone [httpsgithub.comYOUR_USERNAMEStockMaster.git](httpsgithub.comYOUR_USERNAMEStockMaster.git)
    ```

2.  Configure Database
    Update the connection string in `appsettings.json` within the API project.

3.  Apply Migrations
    Run the following command in the solution root to create the database
    ```bash
    dotnet ef database update --project srcStockMaster.Infrastructure --startup-project srcStockMaster.API
    ```

4.  Run the Application
    ```bash
    dotnet run --project srcStockMaster.API
    ```
    Navigate to `httpslocalhost7xxxswagger` to explore the API.

## 🧪 Example API Usage

 `POST apiAssets` - Register a new asset (e.g., MacBook Pro).
 `POST apiAssignments` - Assign the asset to an employee (Validates availability).
 `PUT apiAssetsreturn` - Return the asset (Updates status to 'Available' and logs return date).

---
Developed as a portfolio project to demonstrate proficiency in modern .NET backend architecture.#
