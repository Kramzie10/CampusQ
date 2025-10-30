using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Security.Cryptography;
using CampusQ.MVP.Presenters;
using CampusQ.MVP.Views;
using CampusQ.MVP.Models;

namespace CampusQ
{
    public partial class AdminDashboard : Form, IAdminView
    {
        private readonly Button btnOpenMain;
        private readonly Button btnOpenStaff;
        private readonly Button btnOpenLogin;
        private readonly Button btnRefresh;
        private readonly Button btnClearPersist;
        private readonly DataGridView dgvQueue;
        private readonly Label lblTotals;


        private readonly Label lblAccounts;
        private readonly DataGridView dgvAccounts;
        private readonly TextBox txtUsername;
        private readonly TextBox txtPassword;
        private readonly TextBox txtConfirm;
        private readonly ComboBox cmbRole;
        private readonly Button btnCreateAccount;
        private readonly Button btnDeleteAccount;

        private readonly AdminPresenter _presenter;

        public AdminDashboard()
        {
            Text = "Admin Dashboard";
            Size = new Size(1280, 920);
            StartPosition = FormStartPosition.CenterScreen;

            btnOpenMain = new Button { Text = "Open Main Form", Location = new Point(20, 20), Size = new Size(160, 36) };
            btnOpenStaff = new Button { Text = "Open Staff", Location = new Point(200, 20), Size = new Size(160, 36) };
            btnOpenLogin = new Button { Text = "Open Login", Location = new Point(380, 20), Size = new Size(160, 36) };
            btnRefresh = new Button { Text = "Refresh Queue", Location = new Point(560, 20), Size = new Size(120, 36) };
            btnClearPersist = new Button { Text = "Clear Persisted Queue", Location = new Point(700, 20), Size = new Size(180, 36) };

            lblTotals = new Label { Text = "Totals: (loading...)", Location = new Point(20, 70), AutoSize = true };


            dgvQueue = new DataGridView
            {
                Location = new Point(20, 100),
                Size = new Size(630, 480),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoGenerateColumns = false
            };

            dgvQueue.Columns.Add(new DataGridViewTextBoxColumn { Name = "TicketLabel", DataPropertyName = "TicketLabel", HeaderText = "Ticket", Width = 70 });
            dgvQueue.Columns.Add(new DataGridViewTextBoxColumn { Name = "Name", DataPropertyName = "Name", HeaderText = "Name", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
            dgvQueue.Columns.Add(new DataGridViewTextBoxColumn { Name = "Year", DataPropertyName = "YearLevel", HeaderText = "Year", Width = 50 });
            dgvQueue.Columns.Add(new DataGridViewTextBoxColumn { Name = "Purpose", DataPropertyName = "Purpose", HeaderText = "Purpose", Width = 140 });
            dgvQueue.Columns.Add(new DataGridViewTextBoxColumn { Name = "Service", DataPropertyName = "Service", HeaderText = "Service", Width = 90 });
            dgvQueue.Columns.Add(new DataGridViewTextBoxColumn { Name = "Added", DataPropertyName = "TimeAdded", HeaderText = "Added", Width = 120, DefaultCellStyle = { Format = "g" } });


            lblAccounts = new Label { Text = "Staff Accounts", Location = new Point(720, 70), AutoSize = true, Font = new Font(FontFamily.GenericSansSerif, 10, FontStyle.Bold) };

            dgvAccounts = new DataGridView
            {
                Location = new Point(720, 100),
                Size = new Size(400, 200),
                ReadOnly = true,
                AllowUserToAddRows = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoGenerateColumns = false
            };


            dgvAccounts.Columns.Add(new DataGridViewTextBoxColumn { Name = "Username", DataPropertyName = "Username", HeaderText = "Username", Width = 140 });
            dgvAccounts.Columns.Add(new DataGridViewTextBoxColumn { Name = "Role", DataPropertyName = "Role", HeaderText = "Role", Width = 80 });
            dgvAccounts.Columns.Add(new DataGridViewTextBoxColumn { Name = "CreatedAt", DataPropertyName = "CreatedAt", HeaderText = "Created", Width = 110, DefaultCellStyle = { Format = "g" } });


            txtUsername = new TextBox { Location = new Point(720, 320), Size = new Size(220, 26), PlaceholderText = "username" };
            txtPassword = new TextBox { Location = new Point(720, 360), Size = new Size(220, 26), UseSystemPasswordChar = true, PlaceholderText = "password" };
            txtConfirm = new TextBox { Location = new Point(720, 400), Size = new Size(220, 26), UseSystemPasswordChar = true, PlaceholderText = "confirm password" };
            cmbRole = new ComboBox { Location = new Point(720, 440), Size = new Size(140, 26), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbRole.Items.AddRange(new[] { "Staff", "Admin" });
            cmbRole.SelectedIndex = 0;

            btnCreateAccount = new Button { Text = "Create Account", Location = new Point(720, 480), Size = new Size(140, 36) };
            btnDeleteAccount = new Button { Text = "Delete Selected", Location = new Point(870, 480), Size = new Size(140, 36) };


            btnOpenMain.Click += BtnOpenMain_Click;
            btnOpenStaff.Click += BtnOpenStaff_Click;
            btnOpenLogin.Click += BtnOpenLogin_Click;
            btnRefresh.Click += BtnRefresh_Click;
            btnClearPersist.Click += BtnClearPersist_Click;
            Load += AdminDashboard_Load;
            btnCreateAccount.Click += BtnCreateAccount_Click;
            btnDeleteAccount.Click += BtnDeleteAccount_Click;

            Controls.AddRange(new Control[] {
                    btnOpenMain, btnOpenStaff, btnOpenLogin, btnRefresh, btnClearPersist,
                    lblTotals, dgvQueue,
                    lblAccounts, dgvAccounts, txtUsername, txtPassword, txtConfirm, cmbRole, btnCreateAccount, btnDeleteAccount
                });


            _presenter = new AdminPresenter(this);
        }

        private void AdminDashboard_Load(object? sender, EventArgs e)
        {
            // presenter already loaded data in ctor
        }

        private void BtnOpenMain_Click(object? sender, EventArgs e)
        {
            OpenOrBringToFront<Form1>(() => new Form1());
        }

        private void BtnOpenStaff_Click(object? sender, EventArgs e)
        {
            OpenOrBringToFront<Staff>(() => new Staff());
        }

        private void BtnOpenLogin_Click(object? sender, EventArgs e)
        {
            OpenOrBringToFront<Login>(() => new Login());
        }

        private void BtnRefresh_Click(object? sender, EventArgs e)
        {
            _presenter.RefreshQueueView();
            _presenter.LoadAccounts();
            _presenter.RefreshAccountsView();
        }

        private void BtnClearPersist_Click(object? sender, EventArgs e)
        {
            var result = MessageBox.Show("This will delete the persisted queue file and cannot be undone. Continue?", "Confirm Clear", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;
            _presenter.ClearPersistedQueue();
        }

        private void OpenOrBringToFront<T>(Func<T> factory) where T : Form
        {
            var open = Application.OpenForms.OfType<T>().FirstOrDefault();
            if (open != null && !open.IsDisposed)
            {
                if (!open.Visible) open.Show();
                open.BringToFront();
                open.Focus();
                return;
            }

            var form = factory();
            form.Show();
        }

        private void RefreshQueueView()
        {
            // presenter will update via IAdminView.ShowQueue
        }

        private void LoadAccounts()
        {
            // presenter handles
        }

        private void SaveAccounts()
        {
            // presenter handles
        }

        private void RefreshAccountsView()
        {
            // presenter handles
        }

        private void BtnCreateAccount_Click(object? sender, EventArgs e)
        {
            var username = txtUsername.Text.Trim();
            var password = txtPassword.Text;
            var confirm = txtConfirm.Text;
            var role = cmbRole.SelectedItem?.ToString() ?? "Staff";

            _presenter.CreateAccount(username, password, confirm, role);
        }

        private void BtnDeleteAccount_Click(object? sender, EventArgs e)
        {
            if (dgvAccounts.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select an account to delete.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }


            var cell = dgvAccounts.SelectedRows[0].Cells["Username"];
            var username = cell?.Value?.ToString();
            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Invalid selection.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var result = MessageBox.Show($"Delete account '{username}'? This cannot be undone.", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (result != DialogResult.Yes) return;

            _presenter.DeleteAccount(username);
        }

        public void ShowQueue(List<QueuePersistDto> items)
        {
            dgvQueue.DataSource = items;
            var total = items.Count;
            var byRegistrar = items.Count(i => string.Equals(i.Service, "Registrar", StringComparison.OrdinalIgnoreCase));
            var byCashier = items.Count(i => string.Equals(i.Service, "Cashier", StringComparison.OrdinalIgnoreCase));
            var byOther = total - byRegistrar - byCashier;

            lblTotals.Text = $"Totals: {total} (Registrar: {byRegistrar}, Cashier: {byCashier}, Other: {byOther})";
        }

        public void ShowAccountsView(List<UserAccount> accounts)
        {
            dgvAccounts.DataSource = accounts.Select(a => new { a.Username, a.Role, a.CreatedAt }).OrderBy(a => a.Username).ToList();
        }

        public void ShowMessage(string text, string caption, MessageBoxIcon icon)
        {
            MessageBox.Show(text, caption, MessageBoxButtons.OK, icon);
        }

        private void InitializeComponent()
        {

        }
    }
}