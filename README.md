# AdventureWorksAPI

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?style=flat&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-100%25-239120?style=flat&logo=c-sharp&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-AdventureWorks-CC2927?style=flat&logo=microsoft-sql-server&logoColor=white)
![Swagger](https://img.shields.io/badge/Swagger-API%20Docs-85EA2D?style=flat&logo=swagger&logoColor=black)

**Author:** Thanyani Selby Mulelu

## 📋 Project Overview

The **AdventureWorksAPI** is a RESTful Web API built using **ASP.NET Core 8.0** that exposes product, sales, and customer data from the Microsoft **AdventureWorks** sample database. This API provides comprehensive endpoints for data retrieval, searching, and filtering capabilities.

### ✨ Key Features

- **Product Management:** Paginated product listing with filtering options
- **Product Details:** Detailed product information including category, subcategory, and profit margins
- **Product Search:** Search functionality by product name and color
- **Category Browsing:** Retrieve product categories and subcategories
- **Customer Data:** Access customer information
- **Sales Orders:** View sales order data
- **API Documentation:** Interactive Swagger UI for testing endpoints

## 🛠️ Technology Stack

| Technology | Purpose |
|------------|---------|
| **ASP.NET Core 8.0** | Web API Framework |
| **C#** | Programming Language |
| **Dapper** | Micro-ORM for Data Access |
| **Microsoft.Data.SqlClient** | SQL Server Connectivity |
| **Swashbuckle** | Swagger/OpenAPI Documentation |
| **SQL Server** | Database (AdventureWorks) |

## 📁 Project Structure

```
AdventureWorksAPI/
├── WebApplication1/
│   ├── Controllers/
│   │   ├── ProductsController.cs    # Product API endpoints
│   │   ├── CustomersController.cs   # Customer API endpoints
│   │   └── SalesController.cs       # Sales API endpoints
│   ├── Services/
│   │   ├── IProductService.cs       # Product service interface
│   │   └── ProductService.cs        # Product service implementation
│   ├── Repositories/
│   │   ├── IProductRepository.cs    # Product repository interface
│   │   └── ProductRepository.cs     # Product repository implementation
│   ├── Models/
│   │   ├── ProductDto.cs            # Product DTOs and search models
│   │   └── CustomerDto.cs           # Customer DTOs
│   ├── Program.cs                   # Application entry point
│   ├── appsettings.json             # Configuration settings
│   └── WebApplication1.csproj       # Project file
├── .vscode/                         # VS Code settings
└── WebApplication1.sln              # Solution file
```

## 🚀 Getting Started

### Prerequisites

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Express, Developer, or Full Edition)
- [AdventureWorks Sample Database](https://learn.microsoft.com/en-us/sql/samples/adventureworks-install-configure)

### Installation

#### 1. Clone the Repository

```bash
git clone https://github.com/ThanyaniMulelu/AdventureWorksAPI.git
cd AdventureWorksAPI/WebApplication1
```

#### 2. Configure the Database Connection

Update the `appsettings.json` file with your SQL Server connection string:

```json
{
  "ConnectionStrings": {
    "AdventureWorksConnection": "Server=YOUR_SERVER_NAME;Database=AdventureWorks2019;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True;"
  }
}
```

> **Note:** Replace `YOUR_SERVER_NAME`, `YOUR_USER`, and `YOUR_PASSWORD` with your actual SQL Server credentials.

#### 3. Run the Application

```bash
dotnet run
```

The application will start on `https://localhost:7001` (or similar port). The console will display diagnostic information confirming the database connection.

## 📚 API Endpoints

### Products

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/Products` | Get paginated list of products |
| `GET` | `/api/Products/{id}` | Get product by ID |
| `GET` | `/api/Products/search` | Search products by name/color |
| `GET` | `/api/Products/categories` | Get product categories |

### Query Parameters

**GET /api/Products**
- `page` (int, default: 1) - Page number
- `pageSize` (int, default: 20) - Items per page

**GET /api/Products/search**
- `term` (string, required) - Search term
- `color` (string, optional) - Filter by color

### Customers

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/Customers` | Get list of customers |

### Sales

| Method | Endpoint | Description |
|--------|----------|-------------|
| `GET` | `/api/Sales` | Get sales orders |

## 📖 API Documentation (Swagger)

Once the application is running, access the interactive API documentation at:

```
https://localhost:7001/swagger/index.html
```

Swagger UI allows you to:
- View all available endpoints
- Test API calls directly in the browser
- See request/response schemas

## 🔧 Configuration

### Connection String Troubleshooting

The application includes startup diagnostics that will:
- ✅ Verify database connectivity
- ✅ Display connected database and server name
- ✅ Count tables in the database
- ✅ Verify AdventureWorks product data exists

Common issues:
- Incorrect server name or credentials
- SQL Server service not running
- Firewall blocking the connection
- Database not restored properly

## 📦 Dependencies

```xml
<PackageReference Include="Dapper" Version="2.x.x" />
<PackageReference Include="Microsoft.Data.SqlClient" Version="5.x.x" />
<PackageReference Include="Swashbuckle.AspNetCore" Version="6.x.x" />
```

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📄 License

This project is open source and available under the [MIT License](LICENSE).

## 👤 Author

**Thanyani Selby Mulelu**

- GitHub: [@ThanyaniMulelu](https://github.com/ThanyaniMulelu)

---

⭐ If you found this project helpful, please give it a star!
