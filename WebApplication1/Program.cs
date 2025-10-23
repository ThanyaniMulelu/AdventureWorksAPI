using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Repositories;
using WebApplication1.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register repositories and services
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<IProductService, ProductService>();

// Add logging
builder.Services.AddLogging();

// Get connection string from appsettings.json
var connectionString = builder.Configuration.GetConnectionString("AdventureWorksConnection");

if (string.IsNullOrEmpty(connectionString))
{
    Console.WriteLine("❌ Connection string is null or empty. Check appsettings.json");
}
else
{
    Console.WriteLine($"🔍 Testing connection to: {connectionString}");
    TestDatabaseConnection(connectionString);
}

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

void TestDatabaseConnection(string connString)
{
    try
    {
        using var connection = new SqlConnection(connString);
        connection.Open();
        Console.WriteLine("✅ Step 1: Basic SQL Connection - SUCCESS!");
        
        // Test database info
        using var dbCommand = new SqlCommand("SELECT DB_NAME() as DatabaseName, @@SERVERNAME as ServerName", connection);
        using var reader = dbCommand.ExecuteReader();
        
        if (reader.Read())
        {
            Console.WriteLine($"✅ Connected to: '{reader["DatabaseName"]}' on server: '{reader["ServerName"]}'");
        }
        reader.Close();
        
        // Test table count
        using var tableCommand = new SqlCommand(
            "SELECT COUNT(*) FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE'", 
            connection);
        var tableCount = tableCommand.ExecuteScalar();
        Console.WriteLine($"✅ Database has {tableCount} tables");
        
        // Test AdventureWorks products
        using var productCommand = new SqlCommand("SELECT COUNT(*) FROM Production.Product", connection);
        var productCount = productCommand.ExecuteScalar();
        Console.WriteLine($"✅ Found {productCount} products in AdventureWorks");
        
        connection.Close();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"❌ Connection failed: {ex.Message}");
        Console.WriteLine("\n💡 Troubleshooting tips:");
        Console.WriteLine("1. Check if SQL Server (SQLSERVER2019) is running in Services");
        Console.WriteLine("2. Try: Server=.\\SQLSERVER2019");
        Console.WriteLine("3. Try: Server=localhost\\SQLSERVER2019");
        Console.WriteLine("4. Verify AdventureWorks2019 database exists in SQL Server");
    }
}