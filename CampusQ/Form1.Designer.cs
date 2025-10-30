namespace CampusQ
{
    partial class Form1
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btn_cashier = new Button();
            btn_registrar = new Button();
            secret = new Button();
            SuspendLayout();
            // 
            // btn_cashier
            // 
            btn_cashier.BackColor = Color.Transparent;
            btn_cashier.BackgroundImageLayout = ImageLayout.Stretch;
            btn_cashier.FlatStyle = FlatStyle.Popup;
            btn_cashier.ForeColor = Color.Transparent;
            btn_cashier.Location = new Point(82, 431);
            btn_cashier.Name = "btn_cashier";
            btn_cashier.Size = new Size(216, 69);
            btn_cashier.TabIndex = 1;
            btn_cashier.UseVisualStyleBackColor = false;
            btn_cashier.Click += btn_cashier_Click;
            // 
            // btn_registrar
            // 
            btn_registrar.BackColor = Color.Transparent;
            btn_registrar.BackgroundImageLayout = ImageLayout.Zoom;
            btn_registrar.FlatStyle = FlatStyle.Popup;
            btn_registrar.ForeColor = Color.Transparent;
            btn_registrar.Location = new Point(82, 301);
            btn_registrar.Name = "btn_registrar";
            btn_registrar.Size = new Size(216, 73);
            btn_registrar.TabIndex = 3;
            btn_registrar.UseVisualStyleBackColor = false;
            btn_registrar.Click += btn_registrar_Click_1;
            // 
            // secret
            // 
            secret.BackColor = Color.Transparent;
            secret.BackgroundImageLayout = ImageLayout.Stretch;
            secret.FlatStyle = FlatStyle.Popup;
            secret.ForeColor = Color.Transparent;
            secret.Location = new Point(1, 466);
            secret.Name = "secret";
            secret.Size = new Size(28, 34);
            secret.TabIndex = 4;
            secret.UseVisualStyleBackColor = false;
            secret.Click += secret_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources._12;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(963, 758);
            Controls.Add(secret);
            Controls.Add(btn_registrar);
            Controls.Add(btn_cashier);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion
        private Button btn_cashier;
        private Button btn_registrar;
        private Button secret;
    }
}
