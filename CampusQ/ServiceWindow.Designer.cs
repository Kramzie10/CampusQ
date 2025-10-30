namespace CampusQ
{
    partial class ServiceWindow
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
            CurrentReg = new Label();
            CurrentCash = new Label();
            SuspendLayout();
            // 
            // CurrentReg
            // 
            CurrentReg.AutoSize = true;
            CurrentReg.Location = new Point(116, 275);
            CurrentReg.Name = "CurrentReg";
            CurrentReg.Size = new Size(17, 25);
            CurrentReg.TabIndex = 0;
            CurrentReg.Text = " ";
            // 
            // CurrentCash
            // 
            CurrentCash.AutoSize = true;
            CurrentCash.Location = new Point(608, 276);
            CurrentCash.Name = "CurrentCash";
            CurrentCash.Size = new Size(17, 25);
            CurrentCash.TabIndex = 1;
            CurrentCash.Text = " ";
            // 
            // ServiceWindow
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.Purple_and_White_Minimalist_Modern_Computer_Repair_Logo__23_386_x_16_535_in___8_5_x_22_cm___500_x_500_px___11_7_x_81;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1010, 661);
            Controls.Add(CurrentCash);
            Controls.Add(CurrentReg);
            Name = "ServiceWindow";
            Text = "ServiceWindow";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label CurrentReg;
        private Label CurrentCash;
    }
}