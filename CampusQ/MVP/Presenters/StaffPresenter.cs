using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using CampusQ.MVP.Models;
using CampusQ.MVP.Views;
using CampusQ.MVP.Data;

namespace CampusQ.MVP.Presenters
{
 public class StaffPresenter
 {
 private readonly IStaffView _view;
 private readonly List<QueueEntry> _masterQueue = new();
 private static int _nextTicketNumber =1;
 private readonly QueueRepository _queueRepo;

 public StaffPresenter(IStaffView view)
 {
 _view = view;
 DbConfig.EnsureDatabaseAndTables();
 _queueRepo = new QueueRepository(DbConfig.ConnectionString);
 LoadQueue();
 ApplyFilter();
 }

 public void AddToQueue(string name, int yearLevel, string purpose, string service)
 {
 // If caller didn't supply a service, try to use the currently selected service from the view
 var effectiveService = !string.IsNullOrWhiteSpace(service)
 ? service
 : (_view.SelectedService ?? "");

 var entry = new QueueEntry
 {
 TicketNumber = GetNextTicket(),
 Name = string.IsNullOrWhiteSpace(name) ? "Unknown" : name,
 YearLevel = yearLevel,
 Purpose = string.IsNullOrWhiteSpace(purpose) ? "Unknown" : purpose,
 Service = NormalizeService(effectiveService),
 TimeAdded = DateTime.Now
 };

 _queueRepo.Add(entry);
 _masterQueue.Add(entry);
 ApplyFilter();
 }

 private static string NormalizeService(string? service)
 {
 if (string.IsNullOrWhiteSpace(service))
 return "Other";

 var s = service.Trim();
 var lower = s.ToLowerInvariant();

 // look for obvious substrings used for Registrar or Cashier (covers "registrar", "reg", "cash", "cashier", etc.)
 if (lower.Contains("registr") || lower.Equals("reg") || lower.StartsWith("reg ") || lower.Contains(" reg"))
 return "Registrar";

 if (lower.Contains("cash"))
 return "Cashier";

 // If caller passed a known friendly name, return it in title case; otherwise fall back to Other
 if (string.Equals(s, "Registrar", StringComparison.OrdinalIgnoreCase) ||
 string.Equals(s, "Cashier", StringComparison.OrdinalIgnoreCase) ||
 string.Equals(s, "Other", StringComparison.OrdinalIgnoreCase))
 {
 return CultureInfo.CurrentCulture.TextInfo.ToTitleCase(s.ToLowerInvariant());
 }

 return "Other";
 }

 private void ApplyFilter()
 {
 string selected = _view.SelectedService ?? "All";
 IEnumerable<QueueEntry> filtered;

 if (string.Equals(selected, "All", StringComparison.OrdinalIgnoreCase))
 filtered = _masterQueue.OrderBy(q => q.TicketNumber);
 else
 filtered = _masterQueue.Where(q => string.Equals(q.Service, selected, StringComparison.OrdinalIgnoreCase))
 .OrderBy(q => q.TicketNumber);

 var view = new BindingList<QueueEntry>(filtered.ToList());
 _view.BindQueue(view);
 }

 public void ServeNext()
 {
 string selected = _view.SelectedService ?? "All";
 QueueEntry? next;
 if (string.Equals(selected, "All", StringComparison.OrdinalIgnoreCase))
 next = _masterQueue.OrderBy(q => q.TicketNumber).FirstOrDefault();
 else
 next = _masterQueue.Where(q => string.Equals(q.Service, selected, StringComparison.OrdinalIgnoreCase)).OrderBy(q => q.TicketNumber).FirstOrDefault();

 if (next == null)
 {
 _view.ShowMessage("No one is currently in the queue for the selected service.", "Queue Empty", MessageBoxIcon.Information);
 return;
 }

 _masterQueue.Remove(next);
 _queueRepo.Remove(next.TicketNumber);
 ApplyFilter();

 _view.ShowMessage($"Now serving Ticket #{next.TicketNumber}\nName: {next.Name}\nService: {next.Service}\nPurpose: {next.Purpose}", "Serving Next", MessageBoxIcon.Information);
 }

 private static int GetNextTicket() => System.Threading.Interlocked.Increment(ref _nextTicketNumber) -1;

 private void SaveQueue()
 {
 // no-op: persistence done per-operation via repository
 }

 private void LoadQueue()
 {
 try
 {
 var list = _queueRepo.GetAll();
 _masterQueue.Clear();
 if (list != null) _masterQueue.AddRange(list);
 _nextTicketNumber = _masterQueue.Any() ? _masterQueue.Max(q => q.TicketNumber) +1 :1;
 }
 catch (Exception ex)
 {
 System.Diagnostics.Debug.WriteLine($"Failed to load queue: {ex}");
 }
 }

 // New public method to allow view to request a reload of the queue from the database
 public void RefreshQueueView()
 {
 LoadQueue();
 ApplyFilter();
 }
 }
}