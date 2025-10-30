using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;
using CampusQ.MVP.Models;

namespace CampusQ.MVP.Data
{
 public class QueueRepository
 {
 private readonly string _conn;
 public QueueRepository(string connectionString)
 {
 _conn = connectionString;
 }

 public void Add(QueueEntry entry)
 {
 using var conn = new SqlConnection(_conn);
 conn.Open();
 using var cmd = conn.CreateCommand();
 cmd.CommandText = "INSERT INTO dbo.Queue (Name, YearLevel, Purpose, Service, TimeAdded) VALUES (@n,@y,@p,@s,@t); SELECT CAST(SCOPE_IDENTITY() as int);";
 cmd.Parameters.AddWithValue("@n", entry.Name);
 cmd.Parameters.AddWithValue("@y", entry.YearLevel);
 cmd.Parameters.AddWithValue("@p", entry.Purpose);
 cmd.Parameters.AddWithValue("@s", entry.Service);
 cmd.Parameters.AddWithValue("@t", entry.TimeAdded);
 var id = cmd.ExecuteScalar();
 if (id != null && int.TryParse(id.ToString(), out var ticket))
 entry.TicketNumber = ticket;
 }

 public List<QueueEntry> GetAll()
 {
 var list = new List<QueueEntry>();
 using var conn = new SqlConnection(_conn);
 conn.Open();
 using var cmd = conn.CreateCommand();
 cmd.CommandText = "SELECT TicketNumber, Name, YearLevel, Purpose, Service, TimeAdded FROM dbo.Queue ORDER BY TicketNumber";
 using var reader = cmd.ExecuteReader();
 while (reader.Read())
 {
 list.Add(new QueueEntry
 {
 TicketNumber = reader.GetInt32(0),
 Name = reader.GetString(1),
 YearLevel = reader.GetInt32(2),
 Purpose = reader.GetString(3),
 Service = reader.GetString(4),
 TimeAdded = reader.GetDateTime(5)
 });
 }
 return list;
 }

 public void Remove(int ticketNumber)
 {
 using var conn = new SqlConnection(_conn);
 conn.Open();
 using var cmd = conn.CreateCommand();
 cmd.CommandText = "DELETE FROM dbo.Queue WHERE TicketNumber = @t";
 cmd.Parameters.AddWithValue("@t", ticketNumber);
 cmd.ExecuteNonQuery();
 }

 public void ClearAll()
 {
 using var conn = new SqlConnection(_conn);
 conn.Open();
 using var cmd = conn.CreateCommand();
 // delete all rows
 cmd.CommandText = "DELETE FROM dbo.Queue";
 cmd.ExecuteNonQuery();
 // reseed identity to0 so next insert will be1
 cmd.CommandText = "DBCC CHECKIDENT ('dbo.Queue', RESEED,0);";
 cmd.ExecuteNonQuery();
 }
 }
}