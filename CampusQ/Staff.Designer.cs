namespace CampusQ
{
    partial class Staff
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            comboBoxService = new ComboBox();
            labelService = new Label();
            buttonRefresh = new Button();
            buttonServeNext = new Button();
            labelTotal = new Label();
            dataGridViewQueue = new DataGridView();
            notifyIcon1 = new NotifyIcon(components);
            ((System.ComponentModel.ISupportInitialize)dataGridViewQueue).BeginInit();
            SuspendLayout();
            // 
            // comboBoxService
            // 
            comboBoxService.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxService.FormattingEnabled = true;
            comboBoxService.Items.AddRange(new object[] { "All", "Registrar", "Accounting", "Guidance", "Library" });
            comboBoxService.Location = new Point(86, 20);
            comboBoxService.Margin = new Padding(4, 5, 4, 5);
            comboBoxService.Name = "comboBoxService";
            comboBoxService.Size = new Size(171, 33);
            comboBoxService.TabIndex = 0;
            // 
            // labelService
            // 
            labelService.AutoSize = true;
            labelService.BackColor = Color.Transparent;
            labelService.Location = new Point(17, 25);
            labelService.Margin = new Padding(4, 0, 4, 0);
            labelService.Name = "labelService";
            labelService.Size = new Size(71, 25);
            labelService.TabIndex = 1;
            labelService.Text = "Service:";
            // 
            // buttonRefresh
            // 
            buttonRefresh.Location = new Point(286, 18);
            buttonRefresh.Margin = new Padding(4, 5, 4, 5);
            buttonRefresh.Name = "buttonRefresh";
            buttonRefresh.Size = new Size(107, 42);
            buttonRefresh.TabIndex = 2;
            buttonRefresh.Text = "Refresh";
            buttonRefresh.UseVisualStyleBackColor = true;
            // 
            // buttonServeNext
            // 
            buttonServeNext.Location = new Point(407, 18);
            buttonServeNext.Margin = new Padding(4, 5, 4, 5);
            buttonServeNext.Name = "buttonServeNext";
            buttonServeNext.Size = new Size(129, 42);
            buttonServeNext.TabIndex = 3;
            buttonServeNext.Text = "Serve Next";
            buttonServeNext.UseVisualStyleBackColor = true;
            // 
            // labelTotal
            // 
            labelTotal.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelTotal.AutoSize = true;
            labelTotal.BackColor = Color.Transparent;
            labelTotal.Location = new Point(1000, 25);
            labelTotal.Margin = new Padding(4, 0, 4, 0);
            labelTotal.Name = "labelTotal";
            labelTotal.Size = new Size(68, 25);
            labelTotal.TabIndex = 4;
            labelTotal.Text = "Total: 1";
            // 
            // dataGridViewQueue
            // 
            dataGridViewQueue.AllowUserToAddRows = false;
            dataGridViewQueue.AllowUserToDeleteRows = false;
            dataGridViewQueue.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewQueue.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewQueue.Location = new Point(17, 75);
            dataGridViewQueue.Margin = new Padding(4, 5, 4, 5);
            dataGridViewQueue.Name = "dataGridViewQueue";
            dataGridViewQueue.ReadOnly = true;
            dataGridViewQueue.RowHeadersWidth = 62;
            dataGridViewQueue.Size = new Size(1086, 583);
            dataGridViewQueue.TabIndex = 5;
            // 
            // notifyIcon1
            // 
            notifyIcon1.Text = "notifyIcon1";
            notifyIcon1.Visible = true;
            // 
            // Staff
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Purple_and_White_Minimalist_Modern_Computer_Repair_Logo__23_386_x_16_535_in___8_5_x_22_cm___500_x_500_px___11_7_x_8_27_in_;
            ClientSize = new Size(1120, 685);
            Controls.Add(dataGridViewQueue);
            Controls.Add(labelTotal);
            Controls.Add(buttonServeNext);
            Controls.Add(buttonRefresh);
            Controls.Add(labelService);
            Controls.Add(comboBoxService);
            Margin = new Padding(4, 5, 4, 5);
            Name = "Staff";
            Text = "Staff Dashboard";
            ((System.ComponentModel.ISupportInitialize)dataGridViewQueue).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.ComboBox comboBoxService;
        private System.Windows.Forms.Label labelService;
        private System.Windows.Forms.Button buttonRefresh;
        private System.Windows.Forms.Button buttonServeNext;
        private System.Windows.Forms.Label labelTotal;
        private DataGridView dataGridViewQueue;
        private NotifyIcon notifyIcon1;
    }
}