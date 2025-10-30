using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using System.Windows.Forms;
using CampusQ.MVP.Views;
using CampusQ.MVP.Models;
using CampusQ.MVP.Data;

namespace CampusQ.MVP.Presenters
{
 public class AdminPresenter
 {
 private readonly IAdminView _view;
 private readonly UserRepository _userRepo;
 private readonly QueueRepository _queueRepo;
 private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true, WriteIndented = true };

 private readonly List<UserAccount> _accounts = new();

 public AdminPresenter(IAdminView view)
 {
 _view = view;
 DbConfig.EnsureDatabaseAndTables();
 _userRepo = new UserRepository(DbConfig.ConnectionString);
 _queueRepo = new QueueRepository(DbConfig.ConnectionString);
 LoadAccounts();
 RefreshQueueView();
 RefreshAccountsView();
 }

 public void RefreshQueueView()
 {
 try
 {
 var items = _queueRepo.GetAll();
 _view.ShowQueue(items.Select(i => new QueuePersistDto
 {
 TicketNumber = i.TicketNumber,
 Name = i.Name,
 YearLevel = i.YearLevel,
 Purpose = i.Purpose,
 Service = i.Service,
 TimeAdded = i.TimeAdded
 }).ToList());
 }
 catch (Exception ex)
 {
 _view.ShowMessage($"Failed to load persisted queue: {ex.Message}", "Error", MessageBoxIcon.Error);
 _view.ShowQueue(new List<QueuePersistDto>());
 }
 }

 public void LoadAccounts()
 {
 _accounts.Clear();
 try
 {
 var list = _userRepo.GetAll();
 if (list != null)
 _accounts.AddRange(list);
 }
 catch (Exception ex)
 {
 _view.ShowMessage($"Failed to load accounts: {ex.Message}", "Error", MessageBoxIcon.Error);
 }
 }

 public void SaveAccounts()
 {
 try
 {
 // We don't bulk save here - repository handles single inserts/removals
 }
 catch (Exception ex)
 {
 _view.ShowMessage($"Failed to save accounts: {ex.Message}", "Error", MessageBoxIcon.Error);
 }
 }

 public void RefreshAccountsView()
 {
 _view.ShowAccountsView(_accounts.OrderBy(a => a.Username).ToList());
 }

 public void CreateAccount(string username, string password, string confirm, string role)
 {
 if (string.IsNullOrWhiteSpace(username))
 {
 _view.ShowMessage("Username is required.", "Validation", MessageBoxIcon.Warning);
 return;
 }
 if (!Regex.IsMatch(username, @"^[A-Za-z0-9_]{3,20}$"))
 {
 _view.ShowMessage("Username must be3-20 characters and contain only letters, digits, or underscore.", "Validation", MessageBoxIcon.Warning);
 return;
 }
 if (string.IsNullOrEmpty(password) || password.Length <8)
 {
 _view.ShowMessage("Password must be at least8 characters.", "Validation", MessageBoxIcon.Warning);
 return;
 }
 if (!Regex.IsMatch(password, @"(?=.*[A-Za-z])(?=.*\d)"))
 {
 _view.ShowMessage("Password must include at least one letter and one digit.", "Validation", MessageBoxIcon.Warning);
 return;
 }
 if (password != confirm)
 {
 _view.ShowMessage("Password and confirmation do not match.", "Validation", MessageBoxIcon.Warning);
 return;
 }
 if (_accounts.Any(a => string.Equals(a.Username, username, StringComparison.OrdinalIgnoreCase)))
 {
 _view.ShowMessage("An account with this username already exists.", "Validation", MessageBoxIcon.Warning);
 return;
 }
 var salt = RandomNumberGenerator.GetBytes(16);
 var hash = HashPassword(password, salt);
 var account = new UserAccount
 {
 Username = username,
 PasswordHash = Convert.ToBase64String(hash),
 Salt = Convert.ToBase64String(salt),
 Role = role,
 CreatedAt = DateTime.UtcNow
 };
 _userRepo.Add(account);
 _accounts.Add(account);
 RefreshAccountsView();
 _view.ShowMessage("Account created successfully.", "Success", MessageBoxIcon.Information);
 }

 public void DeleteAccount(string username)
 {
 var removed = _accounts.RemoveAll(a => string.Equals(a.Username, username, StringComparison.OrdinalIgnoreCase));
 if (removed >0)
 {
 _userRepo.Remove(username);
 RefreshAccountsView();
 _view.ShowMessage("Account deleted.", "Deleted", MessageBoxIcon.Information);
 }
 else
 {
 _view.ShowMessage("Account not found.", "Error", MessageBoxIcon.Error);
 }
 }

 public void ClearPersistedQueue()
 {
 try
 {
 _queueRepo.ClearAll();
 RefreshQueueView();
 _view.ShowMessage("Persisted queue cleared.", "Cleared", MessageBoxIcon.Information);
 }
 catch (Exception ex)
 {
 _view.ShowMessage($"Failed to clear persisted queue: {ex.Message}", "Error", MessageBoxIcon.Error);
 }
 }

 private static byte[] HashPassword(string password, byte[] salt, int iterations =100_000, int keyBytes =32)
 {
 using var derive = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256);
 return derive.GetBytes(keyBytes);
 }
 }
}