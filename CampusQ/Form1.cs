using Microsoft.Win32;
using System.Runtime.CompilerServices;
using System.Security.AccessControl;
using System.Xml.Linq;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Linq;
using System.Windows.Forms;
using CampusQ.MVP.Views;
using CampusQ.MVP.Presenters;

namespace CampusQ
{
    public partial class Form1 : Form, IMainView
    {
        private Staff staff;
        private readonly MainPresenter _presenter;

        public Form1()
        {
            InitializeComponent();
            _presenter = new MainPresenter(this);
        }
        private void CreateDepartmentPanel(string backgroundImage, string[] purposes)
        {
            Panel panel = new Panel()
            {
                Size = new Size(595,700),
                Location = new Point(347,40),
                BackgroundImageLayout = ImageLayout.Stretch,
            };

            if (backgroundImage == "cash")
            {
                panel.BackgroundImage = Properties.Resources.cash;
                panel.Tag = "Cashier"; 
            }
            else if (backgroundImage == "reg")
            {
                panel.BackgroundImage = Properties.Resources.Reg;
                panel.Tag = "Registrar"; 
            }

            // Larger font for better readability
            var controlFont = new Font("Segoe UI",17F, FontStyle.Regular, GraphicsUnit.Point);

            TextBox name = new() { Location = new(95,200), Size = new(410,90), BorderStyle = BorderStyle.None, BackColor = Color.White, Name = "txtName", Font = controlFont };
            NumericUpDown numYear = new() { Location = new(95,295), Size = new(410,90), Name = "numYear", Minimum =1, Maximum =4, Value =1, BackColor = Color.White, BorderStyle = BorderStyle.None, Font = controlFont };
            ComboBox cmb_Purpose = new() { Location = new(95,385), Size = new(410,90), FlatStyle = FlatStyle.Flat, BackColor = Color.White, Name = "cmbPurpose", Font = controlFont };
            cmb_Purpose.Items.AddRange(purposes);

            Button submit = new() { Size = new(240,70), Location = new(290,485), FlatStyle = FlatStyle.Popup, BackColor = Color.Transparent, Name = "btnSubmit", Font = controlFont };
            submit.Click += btn_submit_Click;

            panel.Controls.AddRange(new Control[] { name, numYear, cmb_Purpose, submit });

            foreach (Control c in this.Controls.OfType<Panel>()) c.Visible = false;
            this.Controls.Add(panel);


        }

        private void btn_cashier_Click(object sender, EventArgs e)
        {
            CreateDepartmentPanel("cash", new[] { "Tuition Fee", "Miscellaneous Fee", "Other Payments" });
        }

        private void btn_registrar_Click_1(object sender, EventArgs e)
        {
            CreateDepartmentPanel("reg", new[] { "Enrollment", "Credentials", "Other Inquiries" });
        }

        private void btn_submit_Click(object sender, EventArgs e)
        {
            Panel activePanel = this.Controls.OfType<Panel>().FirstOrDefault(p => p.Visible);
            if (activePanel == null)
            {
                MessageBox.Show("No active panel found.");
                return;
            }

            TextBox nameBox = activePanel.Controls.OfType<TextBox>().ElementAtOrDefault(0);
            NumericUpDown yearBox = activePanel.Controls.OfType<NumericUpDown>().ElementAtOrDefault(0);
            ComboBox purposeBox = activePanel.Controls.OfType<ComboBox>().FirstOrDefault();

            if (nameBox != null && string.IsNullOrWhiteSpace(nameBox.Text))
            {
                MessageBox.Show("Please enter your name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nameBox.Focus();
                return;
            }


            int year =0;
            if (yearBox != null)
            {
                // NumericUpDown enforces the numeric range; just read the value
                year = (int)yearBox.Value;
            }
            else
            {
                MessageBox.Show("Please enter your year level.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (purposeBox != null && (purposeBox.SelectedIndex <0 || string.IsNullOrWhiteSpace(purposeBox.Text)))
            {
                MessageBox.Show("Please select a purpose.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                purposeBox.Focus();
                return;
            }

            var namePattern = new Regex(@"^[A-Za-z][A-Za-z'\- ]{0,98}$", RegexOptions.Compiled);
            var purposePattern = new Regex(@"^[A-Za-z &\-]{2,60}$", RegexOptions.Compiled);

            string nameText = nameBox?.Text?.Trim() ?? "";
            string purposeText = purposeBox?.Text?.Trim() ?? "";

            if (!namePattern.IsMatch(nameText))
            {
                MessageBox.Show("Invalid name. Use letters, spaces, apostrophes and hyphens only (no numbers).", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                nameBox?.Focus();
                return;
            }

            // year is already validated by NumericUpDown

            bool purposeMatchesItem = purposeBox != null && purposeBox.Items.Cast<object>().Any(i => string.Equals(i?.ToString(), purposeText, StringComparison.OrdinalIgnoreCase));
            if (!purposeMatchesItem || !purposePattern.IsMatch(purposeText))
            {
                MessageBox.Show("Please select a valid purpose from the list.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                purposeBox?.Focus();
                return;
            }

            MessageBox.Show("ThankYou for Using CampusQ");
            string service = "";

            // Prefer explicit tag set on panel; fallback to image comparison if tag missing
            if (activePanel.Tag is string tag && !string.IsNullOrWhiteSpace(tag))
                service = tag;
            else if (activePanel.BackgroundImage == Properties.Resources.cash)
                service = "Cashier";
            else if (activePanel.BackgroundImage == Properties.Resources.Reg)
                service = "Registrar";
            else
                service = "Other";

            if (staff == null || staff.IsDisposed)
            {
                staff = new Staff();
            }
            
            staff.SetSelectedService(service);
            staff.AddToQueue(nameText, year, purposeText, service);
            if (!staff.Visible)
                staff.Show();
            else
                staff.BringToFront();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void secret_Click(object sender, EventArgs e)
        {
            if (staff == null || staff.IsDisposed)
            {
                staff = new Staff();
                staff.Show();
            }
            else
            {
                staff.BringToFront();
            }
        }

        public void ShowMessage(string text, string caption, MessageBoxIcon icon)
        {
            MessageBox.Show(text, caption, MessageBoxButtons.OK, icon);
        }

        public void AddToQueue(string name, int yearLevel, string purpose, string service)
        {
            if (staff == null || staff.IsDisposed)
            {
                staff = new Staff();
            }
            staff.AddToQueue(name, yearLevel, purpose, service);
            if (!staff.Visible) staff.Show(); else staff.BringToFront();
        }
    }
}
