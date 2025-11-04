namespace MoveR_Wearable
{
    partial class Firmware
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
            this.FW_Version = new System.Windows.Forms.Label();
            this.FirmwarePathTextBox = new System.Windows.Forms.TextBox();
            this.BrowseButton = new System.Windows.Forms.Button();
            this.Update_Button = new System.Windows.Forms.Button();
            this.Progress = new System.Windows.Forms.Label();
            this.OTA_Status = new System.Windows.Forms.CheckBox();
            this.progressBar_OTA = new System.Windows.Forms.ProgressBar();
            this.FW_Online_Check = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // FW_Version
            // 
            this.FW_Version.AutoSize = true;
            this.FW_Version.ForeColor = System.Drawing.Color.SteelBlue;
            this.FW_Version.Location = new System.Drawing.Point(12, 90);
            this.FW_Version.Name = "FW_Version";
            this.FW_Version.Size = new System.Drawing.Size(83, 16);
            this.FW_Version.TabIndex = 1;
            this.FW_Version.Text = "Version: x.x.x";
            this.FW_Version.Click += new System.EventHandler(this.FW_Version_Click);
            // 
            // FirmwarePathTextBox
            // 
            this.FirmwarePathTextBox.Location = new System.Drawing.Point(122, 13);
            this.FirmwarePathTextBox.Name = "FirmwarePathTextBox";
            this.FirmwarePathTextBox.Size = new System.Drawing.Size(458, 22);
            this.FirmwarePathTextBox.TabIndex = 2;
            // 
            // BrowseButton
            // 
            this.BrowseButton.Location = new System.Drawing.Point(12, 12);
            this.BrowseButton.Name = "BrowseButton";
            this.BrowseButton.Size = new System.Drawing.Size(104, 23);
            this.BrowseButton.TabIndex = 3;
            this.BrowseButton.Text = "Browse";
            this.BrowseButton.UseVisualStyleBackColor = true;
            this.BrowseButton.Click += new System.EventHandler(this.Browse_Button);
            // 
            // Update_Button
            // 
            this.Update_Button.Location = new System.Drawing.Point(13, 41);
            this.Update_Button.Name = "Update_Button";
            this.Update_Button.Size = new System.Drawing.Size(104, 46);
            this.Update_Button.TabIndex = 0;
            this.Update_Button.Text = "Update";
            this.Update_Button.UseVisualStyleBackColor = true;
            this.Update_Button.Click += new System.EventHandler(this.Update_FW_Button);
            // 
            // Progress
            // 
            this.Progress.AutoSize = true;
            this.Progress.Location = new System.Drawing.Point(180, 71);
            this.Progress.Name = "Progress";
            this.Progress.Size = new System.Drawing.Size(44, 16);
            this.Progress.TabIndex = 4;
            this.Progress.Text = "label1";
            // 
            // OTA_Status
            // 
            this.OTA_Status.AutoSize = true;
            this.OTA_Status.Location = new System.Drawing.Point(586, 12);
            this.OTA_Status.Name = "OTA_Status";
            this.OTA_Status.Size = new System.Drawing.Size(122, 20);
            this.OTA_Status.TabIndex = 5;
            this.OTA_Status.Text = "Already on OTA";
            this.OTA_Status.UseVisualStyleBackColor = true;
            // 
            // progressBar_OTA
            // 
            this.progressBar_OTA.Location = new System.Drawing.Point(122, 41);
            this.progressBar_OTA.Name = "progressBar_OTA";
            this.progressBar_OTA.Size = new System.Drawing.Size(586, 27);
            this.progressBar_OTA.TabIndex = 6;
            this.progressBar_OTA.Visible = false;
            // 
            // FW_Online_Check
            // 
            this.FW_Online_Check.FlatAppearance.BorderSize = 0;
            this.FW_Online_Check.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.FW_Online_Check.Image = global::MoveR_Wearable.Properties.Resources.Refresh;
            this.FW_Online_Check.Location = new System.Drawing.Point(687, 83);
            this.FW_Online_Check.Name = "FW_Online_Check";
            this.FW_Online_Check.Size = new System.Drawing.Size(21, 23);
            this.FW_Online_Check.TabIndex = 7;
            this.FW_Online_Check.UseVisualStyleBackColor = true;
            this.FW_Online_Check.Click += new System.EventHandler(this.FW_Online_Check_Click);
            // 
            // Firmware
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(714, 108);
            this.Controls.Add(this.FW_Online_Check);
            this.Controls.Add(this.progressBar_OTA);
            this.Controls.Add(this.OTA_Status);
            this.Controls.Add(this.Progress);
            this.Controls.Add(this.BrowseButton);
            this.Controls.Add(this.FirmwarePathTextBox);
            this.Controls.Add(this.FW_Version);
            this.Controls.Add(this.Update_Button);
            this.Name = "Firmware";
            this.Text = "Firmware";
            this.Load += new System.EventHandler(this.Firmware_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label FW_Version;
        private System.Windows.Forms.TextBox FirmwarePathTextBox;
        private System.Windows.Forms.Button BrowseButton;
        private System.Windows.Forms.Button Update_Button;
        private System.Windows.Forms.Label Progress;
        private System.Windows.Forms.CheckBox OTA_Status;
        private System.Windows.Forms.ProgressBar progressBar_OTA;
        private System.Windows.Forms.Button FW_Online_Check;
    }
}