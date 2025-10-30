using System;

namespace CampusQ.MVP.Models
{
 public class QueueEntry
 {
 public int TicketNumber { get; set; }
 public string Name { get; set; } = "";
 public int YearLevel { get; set; }
 public string Purpose { get; set; } = "";
 public string Service { get; set; } = "";
 public DateTime TimeAdded { get; set; }

 // Computed label: R-001, C-001, O-001
 public string TicketLabel
 {
 get
 {
 var prefix = string.Equals(Service, "Registrar", StringComparison.OrdinalIgnoreCase) ? "R"
 : string.Equals(Service, "Cashier", StringComparison.OrdinalIgnoreCase) ? "C"
 : "O";
 return $"{prefix}-{TicketNumber:D3}";
 }
 }
 }
}