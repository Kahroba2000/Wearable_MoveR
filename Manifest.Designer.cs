namespace MoveR_Wearable
{
    partial class Manifest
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
            this.Manifest_Card = new System.Windows.Forms.GroupBox();
            this.lblReleasedDate = new System.Windows.Forms.Label();
            this.lblSize = new System.Windows.Forms.Label();
            this.txtMinBattery = new System.Windows.Forms.Label();
            this.txtReleaseNotes = new System.Windows.Forms.Label();
            this.lblFirmwareVersion = new System.Windows.Forms.Label();
            this.lblDeviceModel = new System.Windows.Forms.Label();
            this.Device = new System.Windows.Forms.Label();
            this.FW_Version = new System.Windows.Forms.Label();
            this.RLS_Note = new System.Windows.Forms.Label();
            this.Min_Batt = new System.Windows.Forms.Label();
            this.VLM = new System.Windows.Forms.Label();
            this.Date = new System.Windows.Forms.Label();
            this.Manifest_Card.SuspendLayout();
            this.SuspendLayout();
            // 
            // Manifest_Card
            // 
            this.Manifest_Card.Controls.Add(this.Date);
            this.Manifest_Card.Controls.Add(this.VLM);
            this.Manifest_Card.Controls.Add(this.Min_Batt);
            this.Manifest_Card.Controls.Add(this.RLS_Note);
            this.Manifest_Card.Controls.Add(this.FW_Version);
            this.Manifest_Card.Controls.Add(this.Device);
            this.Manifest_Card.Controls.Add(this.lblReleasedDate);
            this.Manifest_Card.Controls.Add(this.lblSize);
            this.Manifest_Card.Controls.Add(this.txtMinBattery);
            this.Manifest_Card.Controls.Add(this.txtReleaseNotes);
            this.Manifest_Card.Controls.Add(this.lblFirmwareVersion);
            this.Manifest_Card.Controls.Add(this.lblDeviceModel);
            this.Manifest_Card.Location = new System.Drawing.Point(12, 12);
            this.Manifest_Card.Name = "Manifest_Card";
            this.Manifest_Card.Size = new System.Drawing.Size(459, 214);
            this.Manifest_Card.TabIndex = 0;
            this.Manifest_Card.TabStop = false;
            this.Manifest_Card.Text = "Manifest Card";
            this.Manifest_Card.Enter += new System.EventHandler(this.Manifest_Card_Enter);
            // 
            // lblReleasedDate
            // 
            this.lblReleasedDate.AutoSize = true;
            this.lblReleasedDate.Location = new System.Drawing.Point(158, 160);
            this.lblReleasedDate.Name = "lblReleasedDate";
            this.lblReleasedDate.Size = new System.Drawing.Size(102, 16);
            this.lblReleasedDate.TabIndex = 5;
            this.lblReleasedDate.Text = "Released Date:";
            // 
            // lblSize
            // 
            this.lblSize.AutoSize = true;
            this.lblSize.Location = new System.Drawing.Point(158, 125);
            this.lblSize.Name = "lblSize";
            this.lblSize.Size = new System.Drawing.Size(33, 16);
            this.lblSize.TabIndex = 4;
            this.lblSize.Text = "Size";
            // 
            // txtMinBattery
            // 
            this.txtMinBattery.AutoSize = true;
            this.txtMinBattery.Location = new System.Drawing.Point(158, 94);
            this.txtMinBattery.Name = "txtMinBattery";
            this.txtMinBattery.Size = new System.Drawing.Size(109, 16);
            this.txtMinBattery.TabIndex = 3;
            this.txtMinBattery.Text = "Min Battery Level";
            // 
            // txtReleaseNotes
            // 
            this.txtReleaseNotes.AutoSize = true;
            this.txtReleaseNotes.Location = new System.Drawing.Point(158, 191);
            this.txtReleaseNotes.Name = "txtReleaseNotes";
            this.txtReleaseNotes.Size = new System.Drawing.Size(94, 16);
            this.txtReleaseNotes.TabIndex = 2;
            this.txtReleaseNotes.Text = "Release Note:";
            this.txtReleaseNotes.Click += new System.EventHandler(this.txtReleaseNotes_Click);
            // 
            // lblFirmwareVersion
            // 
            this.lblFirmwareVersion.AutoSize = true;
            this.lblFirmwareVersion.Location = new System.Drawing.Point(158, 60);
            this.lblFirmwareVersion.Name = "lblFirmwareVersion";
            this.lblFirmwareVersion.Size = new System.Drawing.Size(114, 16);
            this.lblFirmwareVersion.TabIndex = 1;
            this.lblFirmwareVersion.Text = "Firmware Version:";
            // 
            // lblDeviceModel
            // 
            this.lblDeviceModel.AutoSize = true;
            this.lblDeviceModel.Location = new System.Drawing.Point(158, 29);
            this.lblDeviceModel.Name = "lblDeviceModel";
            this.lblDeviceModel.Size = new System.Drawing.Size(91, 16);
            this.lblDeviceModel.TabIndex = 0;
            this.lblDeviceModel.Text = "Device Model";
            // 
            // Device
            // 
            this.Device.AutoSize = true;
            this.Device.Location = new System.Drawing.Point(23, 29);
            this.Device.Name = "Device";
            this.Device.Size = new System.Drawing.Size(53, 16);
            this.Device.TabIndex = 6;
            this.Device.Text = "Device:";
            // 
            // FW_Version
            // 
            this.FW_Version.AutoSize = true;
            this.FW_Version.Location = new System.Drawing.Point(23, 60);
            this.FW_Version.Name = "FW_Version";
            this.FW_Version.Size = new System.Drawing.Size(80, 16);
            this.FW_Version.TabIndex = 7;
            this.FW_Version.Text = "FW Version:";
            // 
            // RLS_Note
            // 
            this.RLS_Note.AutoSize = true;
            this.RLS_Note.Location = new System.Drawing.Point(23, 191);
            this.RLS_Note.Name = "RLS_Note";
            this.RLS_Note.Size = new System.Drawing.Size(94, 16);
            this.RLS_Note.TabIndex = 8;
            this.RLS_Note.Text = "Release Note:";
            this.RLS_Note.Click += new System.EventHandler(this.RLS_Note_Click);
            // 
            // Min_Batt
            // 
            this.Min_Batt.AutoSize = true;
            this.Min_Batt.Location = new System.Drawing.Point(23, 94);
            this.Min_Batt.Name = "Min_Batt";
            this.Min_Batt.Size = new System.Drawing.Size(108, 16);
            this.Min_Batt.TabIndex = 9;
            this.Min_Batt.Text = "Minimum Battery:";
            // 
            // VLM
            // 
            this.VLM.AutoSize = true;
            this.VLM.Location = new System.Drawing.Point(23, 125);
            this.VLM.Name = "VLM";
            this.VLM.Size = new System.Drawing.Size(56, 16);
            this.VLM.TabIndex = 10;
            this.VLM.Text = "Volume:";
            // 
            // Date
            // 
            this.Date.AutoSize = true;
            this.Date.Location = new System.Drawing.Point(23, 160);
            this.Date.Name = "Date";
            this.Date.Size = new System.Drawing.Size(39, 16);
            this.Date.TabIndex = 11;
            this.Date.Text = "Date:";
            this.Date.Click += new System.EventHandler(this.Date_Click);
            // 
            // Manifest
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(481, 228);
            this.Controls.Add(this.Manifest_Card);
            this.Name = "Manifest";
            this.Text = "Manifest";
            this.Manifest_Card.ResumeLayout(false);
            this.Manifest_Card.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox Manifest_Card;
        private System.Windows.Forms.Label lblDeviceModel;
        private System.Windows.Forms.Label lblFirmwareVersion;
        private System.Windows.Forms.Label lblReleasedDate;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.Label txtMinBattery;
        private System.Windows.Forms.Label txtReleaseNotes;
        private System.Windows.Forms.Label RLS_Note;
        private System.Windows.Forms.Label FW_Version;
        private System.Windows.Forms.Label Device;
        private System.Windows.Forms.Label Date;
        private System.Windows.Forms.Label VLM;
        private System.Windows.Forms.Label Min_Batt;
    }
}