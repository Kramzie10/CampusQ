using System;
using System.Data.SqlClient;
using System.Diagnostics;

namespace CampusQ.MVP.Data
{
 public static class DbConfig
 {
 // Change this connection string as appropriate for your environment.
 // Default uses a local SQL Server Express instance. Update Data Source as needed.
 public static string ConnectionString { get; set; } = "Data Source=LAPTOP-F1SF8J88\\SQLEXPRESS;Initial Catalog=CampusQ;Integrated Security=True;";

 public static void EnsureDatabaseAndTables()
 {
 try
 {
 var builder = new SqlConnectionStringBuilder(ConnectionString);
 var database = builder.InitialCatalog;
 if (string.IsNullOrWhiteSpace(database))
 {
 // fallback name
 database = "CampusQ";
 builder.InitialCatalog = database;
 ConnectionString = builder.ConnectionString;
 }

 // Build a connection string that targets the master database on the same server
 var masterBuilder = new SqlConnectionStringBuilder(ConnectionString)
 {
 InitialCatalog = "master"
 };

 using (var conn = new SqlConnection(masterBuilder.ConnectionString))
 {
 conn.Open();
 using var cmd = conn.CreateCommand();
 cmd.CommandText = $"IF DB_ID(N'{database}') IS NULL CREATE DATABASE [{database}];";
 cmd.ExecuteNonQuery();
 }

 // Ensure tables exist in the target database
 var targetBuilder = new SqlConnectionStringBuilder(ConnectionString)
 {
 InitialCatalog = database
 };

 using (var conn = new SqlConnection(targetBuilder.ConnectionString))
 {
 conn.Open();
 using var cmd = conn.CreateCommand();

 cmd.CommandText = @"IF OBJECT_ID(N'dbo.Users') IS NULL
BEGIN
CREATE TABLE dbo.Users(
 Username NVARCHAR(100) PRIMARY KEY,
 PasswordHash NVARCHAR(MAX) NOT NULL,
 Salt NVARCHAR(200) NOT NULL,
 Role NVARCHAR(50) NOT NULL,
 CreatedAt DATETIME2 NOT NULL
);
END";
 cmd.ExecuteNonQuery();

 cmd.CommandText = @"IF OBJECT_ID(N'dbo.Queue') IS NULL
BEGIN
CREATE TABLE dbo.Queue(
 TicketNumber INT IDENTITY(1,1) PRIMARY KEY,
 Name NVARCHAR(200) NOT NULL,
 YearLevel INT NOT NULL,
 Purpose NVARCHAR(200) NOT NULL,
 Service NVARCHAR(100) NOT NULL,
 TimeAdded DATETIME2 NOT NULL
);
END";
 cmd.ExecuteNonQuery();
 }
 }
 catch (Exception ex)
 {
 // Do not throw to avoid crashing the app on startup; log for diagnostics
 Debug.WriteLine($"EnsureDatabaseAndTables failed: {ex}");
 }
 }
 }
}