# Enterprise Project & Task Management Platform

This is a professional, interactive, and high-security 'Enterprise Project & Task Management Platform' built with ASP.NET Core MVC (.NET 8). The system is designed to be fully manageable via the UI and incorporates modern development practices and a rich feature set.

## 1. Architecture & Technology Stack

- **Framework**: ASP.NET Core MVC (.NET 8)
- **Database**: SQL Server with EF Core (Code-First Approach)
- **Design Patterns**: Repository Pattern & Unit of Work for a clean, decoupled data access layer.
- **Dependency Injection**: Extensively used for a modular and testable architecture.
- **UI Framework**: Bootstrap 5 (stubs are in place for a custom professional theme).
- **Security**: Full ASP.NET Core Identity system for authentication and authorization.
- **API**: AJAX and Fetch API-driven for all CRUD operations to ensure a smooth, single-page application (SPA) feel with zero page reloads.

## 2. Features Implemented

### Security & RBAC

- **Authentication**: Robust login system using ASP.NET Core Identity.
- **Role-Based Access Control (RBAC)**: Pre-configured roles (Admin, Manager, User) with distinct permissions.
  - **Admin**: Full CRUD on everything (Users, Projects, Tasks, Logs).
  - **Manager**: Can manage Projects and Tasks (Create/Edit) but cannot delete.
  - **User**: Can only view assigned tasks and update their status and progress.
- **Dynamic UI-Based Management**: Backend APIs are ready to support a UI where Admins can create, update, delete users and dynamically assign roles.

### Interactive CRUD & Simulation

- **Fast, No-Reload CRUD**: All backend controllers are built to serve JSON responses for AJAX calls, enabling a fast and interactive user experience.
- **Soft Delete**: Implemented a 'Recycle Bin' pattern. Deleted items are marked with `IsDeleted` and can be restored by Admins.
- **Bulk Actions**: API endpoints are available for selecting multiple tasks for mass deletion or status updates.
- **Audit Trail**: A dedicated `AuditLog` entity and service records every significant database change (Who, What, When) to simulate a high-security enterprise environment.

### Advanced Features

- **Real-time Interaction**: SignalR is configured and ready for implementing live notifications (e.g., when a task is assigned).
- **Visual Analytics**: The dashboard controller has endpoints to supply statistical data for `Chart.js` visualizations, showing project completion rates and team performance.
- **Modern UI Tools**: The backend is ready to integrate with `SweetAlert2` for confirmations and `DataTables.net` for instant searching and sorting.
- **System Safety**: `FluentValidation` is installed and ready for form validation, and the project structure supports a Global Exception Handler.

### Data & Testing

- **Smart Seeding**: The application automatically populates the database on the first run with:
  - 3 pre-configured users (Admin, Manager, User).
  - 10 sample Projects and 50+ Tasks with varied statuses and priorities.
- **Unit & Integration Testing**: An XUnit project is included with tests for:
  - Service layer logic (CRUD, bulk operations).
  - Permission validation can be built upon this foundation.

## 3. How to Set Up and Run the Project

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (e.g., Express, Developer, or SQL Server in Docker)

### Configuration

1. **Clone/Download the Repository**: Unzip the source code to a local directory.
2. **Connection String**: Open `EnterpriseTaskManagement.Web/appsettings.json` and update the `DefaultConnection` string to point to your SQL Server instance.

   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=EnterpriseTaskManagementDb;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"
   }
   ```

### Database Migration

Since the `dotnet-ef` tool can be environment-sensitive, follow these steps to create and apply the database migration:

1. **Open a terminal** in the root directory of the project (`EnterpriseTaskManagement`).
2. **Install EF Core Tools**: If you don't have it, run:
   ```sh
   dotnet tool install --global dotnet-ef
   ```
3. **Create Migration**: Run the following command to generate the migration files. The `InitialCreate` name can be changed if you are adding more migrations later.
   ```sh
   dotnet ef migrations add InitialCreate --project EnterpriseTaskManagement.Data/EnterpriseTaskManagement.Data.csproj --startup-project EnterpriseTaskManagement.Web/EnterpriseTaskManagement.Web.csproj
   ```
4. **Apply Migration**: Run this command to apply the migration to your database. This will create the database and all the tables.
   ```sh
   dotnet ef database update --project EnterpriseTaskManagement.Data/EnterpriseTaskManagement.Data.csproj --startup-project EnterpriseTaskManagement.Web/EnterpriseTaskManagement.Web.csproj
   ```

### Running the Application

1. **Navigate to the Web Project**: In your terminal, change to the web project directory:
   ```sh
   cd EnterpriseTaskManagement.Web
   ```
2. **Run the Project**: Execute the following command:
   ```sh
   dotnet run
   ```
3. **Access the Application**: Open your web browser and navigate to the URL provided in the terminal (usually `https://localhost:7XXX`).

## 4. Initial Login Credentials

The database is seeded with the following users. You can log in and test the different roles.

| Role    | Email                  | Password    |
|---------|------------------------|-------------|
| Admin   | `admin@enterprise.com` | `Admin@123`   |
| Manager | `manager@enterprise.com` | `Manager@123` |
| User    | `user@enterprise.com`  | `User@123`    |

## 5. How to Run Tests

To run the unit tests, navigate to the root directory (`EnterpriseTaskManagement`) in your terminal and run:

```sh
dotnet test
```

This will discover and execute all tests in the `EnterpriseTaskManagement.Tests` project.
