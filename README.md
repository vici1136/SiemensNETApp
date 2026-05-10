# Siemens Internship 2026 - GradeBook Project

This repository contains the solution for the .NET Developer Trainee internship task at Siemens. The project involves a complete refactoring of an initial codebase to adhere to SOLID principles, a framework upgrade, the introduction of a Service Layer, and a Repository refactoring to consume an external API.

## 🛠️ Project Evolution & Tasks

### I. Code Review & SOLID Principles
The initial codebase was reviewed to identify and fix violations of SOLID principles. Below is a detailed summary of the findings and fixes:

* **Single Responsibility Principle (SRP):**
    * **Violation:** The `GradeController` was handling logging, business logic (statistics calculation), and HTTP routing.
    * **Fix:** Extracted business logic into a dedicated `GradeService` and removed infrastructure concerns (logging) from the controller.
* **Dependency Inversion Principle (DIP):**
    * **Violation:** The high-level module (`GradeController`) was tightly coupled with the data retrieval interface (`IGradeReader`).
    * **Fix:** Introduced a service-level abstraction (`IGradeService`). The controller now depends on the service, which in turn depends on the repository.
* **Clean Code (Naming Conventions):**
    * **Violation:** The project used generic names like `Item`, `IItemReader`, and `ItemController` which did not reflect the domain.
    * **Fix:** Renamed all entities, interfaces, and controllers to `Grade`, `IGradeReader`, and `GradeController` to align with the **GradeBook** domain.

### II. Framework Upgrade
The project has been successfully upgraded from **.NET 8** to **.NET 10** to leverage the latest performance improvements and features of the framework.

### III. Service Layer Implementation
A new Service Layer (`GradeService`) was introduced to encapsulate the business logic. It implements a specific filter to retrieve the first **N** grades provided by the user that meet the following criteria:
* The grade is a **passing grade** (value >= 5).
* The grade is **active** (`IsActive` is true).

### IV. Repository Refactoring
The data source was migrated from an in-memory list to an external API. The `GradeRepository` now utilizes `HttpClient` to fetch data from the provided external endpoint.

## 🚀 Getting Started

### Prerequisites
* [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

### Installation & Execution
1. Clone the repository.
2. Navigate to the project directory.
3. Restore dependencies and build:
   `dotnet build`
4. Run the application:
   `dotnet run`

## 📈 API Endpoints
* `GET /api/grade/{id}`: Retrieves a specific grade by ID.
* `GET /api/grade/top/{n}`: Retrieves the top `N` active passing grades.
