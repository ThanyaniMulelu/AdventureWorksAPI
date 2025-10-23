# AdventureWorksAPI

**Author:** Thanyani Selby Mulelu
**Date:** October 23, 2025

## Project Overview

The **AdventureWorksAPI** is a RESTful Web API built using **ASP.NET Core 8.0** to expose product-related data from the standard Microsoft **AdventureWorks** sample database. This API provides endpoints for product listing, detailed product retrieval, searching, and category information.

### Key Features
*   **Product Listing:** Paginated list of products with basic details.
*   **Product Details:** Detailed information for a single product, including category and subcategory.
*   **Product Search:** Search functionality by product name and color.
*   **Technology Stack:** ASP.NET Core 8.0, Dapper for data access, and Swashbuckle for API documentation.

## Getting Started

These instructions will get you a copy of the project up and running on your local machine for development and testing purposes.

### Prerequisites

You will need the following software installed on your system:

1.  **[.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0):** The framework required to build and run the application.
2.  **[SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads):** A running instance of Microsoft SQL Server (e.g., SQL Server 2019 or later).
3.  **[AdventureWorks Sample Database](https://github.com/Microsoft/sql-server-samples/releases/tag/adventureworks):** The `AdventureWorks2019` database must be attached to your SQL Server instance.
4.  **[Git](https://git-scm.com/downloads):** For cloning the repository.

### Installation Steps

Follow these steps to set up the project locally:

#### 1. Clone the Repository

Open your terminal or command prompt and run the following command to clone the project:

```bash
git clone [YOUR_REPOSITORY_URL]
cd AdventureWorksAPI/WebApplication1
```

**Note:** Replace `[YOUR_REPOSITORY_URL]` with the actual URL of your Git repository.

#### 2. Configure the Database Connection

The application requires a connection string to connect to your SQL Server instance.

*   Locate the `appsettings.json` file in the `WebApplication1` directory.
*   Update the `ConnectionStrings:AdventureWorksConnection` value with your specific database credentials and server name.

```json
// appsettings.json
{
  "ConnectionStrings": {
    "AdventureWorksConnection": "Server=YOUR_SERVER_NAME;Database=AdventureWorks2019;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
  },
  // ... other settings
}
```

**Troubleshooting Connection:** The application includes a startup check that will print diagnostic information to the console if the connection fails. Common issues include incorrect server name, firewall blocking the port, or the SQL Server service not running.

#### 3. Run the Application

Navigate to the project directory (`AdventureWorksAPI/WebApplication1`) and run the application using the .NET CLI:

```bash
dotnet run
```

The application will start, typically on `https://localhost:7001` (or a similar port). The console output will confirm the running URL.

## API Documentation (Swagger)

Once the application is running, you can access the interactive API documentation (Swagger UI) at the following URL:

`https://localhost:7001/swagger/index.html`

This interface allows you to view all available endpoints and test them directly in your browser.

## Project Structure

The core of the application resides in the `WebApplication1` directory and follows a standard ASP.NET Core structure:

| Directory/File | Purpose |
| :--- | :--- |
| `Controllers/` | Contains API controllers (e.g., `ProductsController`) that handle HTTP requests. |
| `Services/` | Contains business logic interfaces and implementations (e.g., `IProductService`). |
| `Repositories/` | Contains data access interfaces and implementations (e.g., `ProductRepository`) using Dapper. |
| `Models/` | Contains Data Transfer Objects (DTOs) and models (e.g., `ProductDto`). |
| `Program.cs` | The application entry point, responsible for service registration and middleware configuration. |
| `WebApplication1.csproj` | The project file, listing all dependencies (Dapper, Swashbuckle, etc.). |
| `appsettings.json` | Configuration file, primarily used for storing the database connection string. |
