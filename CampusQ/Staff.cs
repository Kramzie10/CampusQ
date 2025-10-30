using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using CampusQ.MVP.Presenters;
using CampusQ.MVP.Views;
using CampusQ.MVP.Models;

namespace CampusQ
{
    public partial class Staff : Form, IStaffView
    {
        private readonly StaffPresenter _presenter;
        private BindingList<QueueEntry>? currentView;

        public Staff()
        {
            InitializeComponent();
            InitializeStaffControls();
            _presenter = new StaffPresenter(this);
            this.FormClosing += Staff_FormClosing;
        }

        public void AddToQueue(string name, int yearLevel, string purpose, string service)
        {
            _presenter.AddToQueue(name, yearLevel, purpose, service);
        }

        private void InitializeStaffControls()
        {
            if (comboBoxService.Items.Count > 0)
                comboBoxService.SelectedIndex = 0;

            comboBoxService.SelectedIndexChanged += ComboBoxService_SelectedIndexChanged;
            buttonRefresh.Click += ButtonRefresh_Click;
            buttonServeNext.Click += ButtonServeNext_Click;

            dataGridViewQueue.AutoGenerateColumns = false;
            dataGridViewQueue.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewQueue.MultiSelect = false;
            dataGridViewQueue.AllowUserToAddRows = false;
            dataGridViewQueue.ReadOnly = true;


            dataGridViewQueue.Columns.Clear();
            dataGridViewQueue.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(QueueEntry.TicketLabel),
                HeaderText = "Ticket",
                Width = 80
            });
            dataGridViewQueue.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(QueueEntry.Name),
                HeaderText = "Name",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            });
            dataGridViewQueue.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(QueueEntry.YearLevel),
                HeaderText = "Year",
                Width = 70
            });
            dataGridViewQueue.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(QueueEntry.Purpose),
                HeaderText = "Purpose",
                Width = 200
            });
            dataGridViewQueue.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(QueueEntry.Service),
                HeaderText = "Service",
                Width = 120
            });
            dataGridViewQueue.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(QueueEntry.TimeAdded),
                HeaderText = "Added",
                Width = 150,
                DefaultCellStyle = { Format = "g" }
            });
        }

        private void ApplyFilter()
        {
            // presenter will call BindQueue
        }

        private void ComboBoxService_SelectedIndexChanged(object? sender, EventArgs e)
        {
            _presenter?.RefreshQueueView();
        }

        private void ButtonRefresh_Click(object? sender, EventArgs e)
        {
            _presenter?.RefreshQueueView();
        }

        private void ButtonServeNext_Click(object? sender, EventArgs e)
        {
            _presenter?.ServeNext();
        }

        private void Staff_FormClosing(object? sender, FormClosingEventArgs e)
        {
            // presenter handles persistence
        }

        public void BindQueue(BindingList<QueueEntry> view)
        {
            currentView = view;
            dataGridViewQueue.DataSource = currentView;
            labelTotal.Text = $"Total: {currentView.Count}";
        }

        public string SelectedService => (comboBoxService.SelectedItem as string) ?? "All";

        public void ShowMessage(string text, string caption, MessageBoxIcon icon)
        {
            MessageBox.Show(text, caption, MessageBoxButtons.OK, icon);
        }

        public void SetSelectedService(string service)
        {
            if (string.IsNullOrWhiteSpace(service)) return;
            for (int i = 0; i < comboBoxService.Items.Count; i++)
            {
                if (string.Equals(comboBoxService.Items[i]?.ToString(), service, StringComparison.OrdinalIgnoreCase))
                {
                    comboBoxService.SelectedIndex = i;
                    return;
                }
            }
            // if not found, add and select
            comboBoxService.Items.Add(service);
            comboBoxService.SelectedItem = service;
        }
    }
}
