namespace MoveR_Wearable
{
    partial class Communication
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.Auto_Subscribe = new System.Windows.Forms.CheckBox();
            this.Auto_Reconnect = new System.Windows.Forms.CheckBox();
            this.PPG_AutoSub = new System.Windows.Forms.CheckBox();
            this.GSR_AutoSub = new System.Windows.Forms.CheckBox();
            this.Temp_AutoSub = new System.Windows.Forms.CheckBox();
            this.Batt_AutoSub = new System.Windows.Forms.CheckBox();
            this.IMU_AutoSub = new System.Windows.Forms.CheckBox();
            this.Activity_AutoSub = new System.Windows.Forms.CheckBox();
            this.Location_AutoSub = new System.Windows.Forms.CheckBox();
            this.Flag_AutoSub = new System.Windows.Forms.CheckBox();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(395, 182);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Serial";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.Flag_AutoSub);
            this.groupBox2.Controls.Add(this.Location_AutoSub);
            this.groupBox2.Controls.Add(this.Activity_AutoSub);
            this.groupBox2.Controls.Add(this.IMU_AutoSub);
            this.groupBox2.Controls.Add(this.Batt_AutoSub);
            this.groupBox2.Controls.Add(this.Temp_AutoSub);
            this.groupBox2.Controls.Add(this.GSR_AutoSub);
            this.groupBox2.Controls.Add(this.PPG_AutoSub);
            this.groupBox2.Controls.Add(this.Auto_Reconnect);
            this.groupBox2.Controls.Add(this.Auto_Subscribe);
            this.groupBox2.Location = new System.Drawing.Point(12, 200);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(395, 182);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "BLE";
            // 
            // Auto_Subscribe
            // 
            this.Auto_Subscribe.AutoSize = true;
            this.Auto_Subscribe.Checked = true;
            this.Auto_Subscribe.CheckState = System.Windows.Forms.CheckState.Checked;
            this.Auto_Subscribe.Font = new System.Drawing.Font("Arial Rounded MT Bold", 8F, System.Drawing.FontStyle.Bold);
            this.Auto_Subscribe.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.Auto_Subscribe.Location = new System.Drawing.Point(6, 20);
            this.Auto_Subscribe.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Auto_Subscribe.Name = "Auto_Subscribe";
            this.Auto_Subscribe.Size = new System.Drawing.Size(167, 20);
            this.Auto_Subscribe.TabIndex = 50;
            this.Auto_Subscribe.Text = "Auto Subscription";
            this.Auto_Subscribe.UseVisualStyleBackColor = true;
            this.Auto_Subscribe.CheckedChanged += new System.EventHandler(this.Auto_Subscribe_CheckedChanged);
            // 
            // Auto_Reconnect
            // 
            this.Auto_Reconnect.AutoSize = true;
            this.Auto_Reconnect.Checked = true;
            this.Auto_Reconnect.CheckState = System.Windows.Forms.CheckState.Checked;
            this.Auto_Reconnect.Font = new System.Drawing.Font("Arial Rounded MT Bold", 8F, System.Drawing.FontStyle.Bold);
            this.Auto_Reconnect.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.Auto_Reconnect.Location = new System.Drawing.Point(0, 157);
            this.Auto_Reconnect.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Auto_Reconnect.Name = "Auto_Reconnect";
            this.Auto_Reconnect.Size = new System.Drawing.Size(149, 20);
            this.Auto_Reconnect.TabIndex = 51;
            this.Auto_Reconnect.Text = "Auto Reconnect";
            this.Auto_Reconnect.UseVisualStyleBackColor = true;
            // 
            // PPG_AutoSub
            // 
            this.PPG_AutoSub.AutoSize = true;
            this.PPG_AutoSub.Checked = true;
            this.PPG_AutoSub.CheckState = System.Windows.Forms.CheckState.Checked;
            this.PPG_AutoSub.Font = new System.Drawing.Font("Arial Rounded MT Bold", 7F);
            this.PPG_AutoSub.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.PPG_AutoSub.Location = new System.Drawing.Point(35, 53);
            this.PPG_AutoSub.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.PPG_AutoSub.Name = "PPG_AutoSub";
            this.PPG_AutoSub.Size = new System.Drawing.Size(55, 18);
            this.PPG_AutoSub.TabIndex = 52;
            this.PPG_AutoSub.Text = "PPG";
            this.PPG_AutoSub.UseVisualStyleBackColor = true;
            // 
            // GSR_AutoSub
            // 
            this.GSR_AutoSub.AutoSize = true;
            this.GSR_AutoSub.Checked = true;
            this.GSR_AutoSub.CheckState = System.Windows.Forms.CheckState.Checked;
            this.GSR_AutoSub.Font = new System.Drawing.Font("Arial Rounded MT Bold", 7F);
            this.GSR_AutoSub.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.GSR_AutoSub.Location = new System.Drawing.Point(134, 53);
            this.GSR_AutoSub.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.GSR_AutoSub.Name = "GSR_AutoSub";
            this.GSR_AutoSub.Size = new System.Drawing.Size(56, 18);
            this.GSR_AutoSub.TabIndex = 53;
            this.GSR_AutoSub.Text = "GSR";
            this.GSR_AutoSub.UseVisualStyleBackColor = true;
            // 
            // Temp_AutoSub
            // 
            this.Temp_AutoSub.AutoSize = true;
            this.Temp_AutoSub.Checked = true;
            this.Temp_AutoSub.CheckState = System.Windows.Forms.CheckState.Checked;
            this.Temp_AutoSub.Font = new System.Drawing.Font("Arial Rounded MT Bold", 7F);
            this.Temp_AutoSub.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.Temp_AutoSub.Location = new System.Drawing.Point(35, 75);
            this.Temp_AutoSub.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Temp_AutoSub.Name = "Temp_AutoSub";
            this.Temp_AutoSub.Size = new System.Drawing.Size(67, 18);
            this.Temp_AutoSub.TabIndex = 54;
            this.Temp_AutoSub.Text = "TEMP.";
            this.Temp_AutoSub.UseVisualStyleBackColor = true;
            // 
            // Batt_AutoSub
            // 
            this.Batt_AutoSub.AutoSize = true;
            this.Batt_AutoSub.Checked = true;
            this.Batt_AutoSub.CheckState = System.Windows.Forms.CheckState.Checked;
            this.Batt_AutoSub.Font = new System.Drawing.Font("Arial Rounded MT Bold", 7F);
            this.Batt_AutoSub.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.Batt_AutoSub.Location = new System.Drawing.Point(134, 75);
            this.Batt_AutoSub.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Batt_AutoSub.Name = "Batt_AutoSub";
            this.Batt_AutoSub.Size = new System.Drawing.Size(67, 18);
            this.Batt_AutoSub.TabIndex = 55;
            this.Batt_AutoSub.Text = "BATT.";
            this.Batt_AutoSub.UseVisualStyleBackColor = true;
            // 
            // IMU_AutoSub
            // 
            this.IMU_AutoSub.AutoSize = true;
            this.IMU_AutoSub.Checked = true;
            this.IMU_AutoSub.CheckState = System.Windows.Forms.CheckState.Checked;
            this.IMU_AutoSub.Font = new System.Drawing.Font("Arial Rounded MT Bold", 7F);
            this.IMU_AutoSub.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.IMU_AutoSub.Location = new System.Drawing.Point(35, 97);
            this.IMU_AutoSub.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.IMU_AutoSub.Name = "IMU_AutoSub";
            this.IMU_AutoSub.Size = new System.Drawing.Size(52, 18);
            this.IMU_AutoSub.TabIndex = 56;
            this.IMU_AutoSub.Text = "IMU";
            this.IMU_AutoSub.UseVisualStyleBackColor = true;
            // 
            // Activity_AutoSub
            // 
            this.Activity_AutoSub.AutoSize = true;
            this.Activity_AutoSub.Checked = true;
            this.Activity_AutoSub.CheckState = System.Windows.Forms.CheckState.Checked;
            this.Activity_AutoSub.Font = new System.Drawing.Font("Arial Rounded MT Bold", 7F);
            this.Activity_AutoSub.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.Activity_AutoSub.Location = new System.Drawing.Point(134, 97);
            this.Activity_AutoSub.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Activity_AutoSub.Name = "Activity_AutoSub";
            this.Activity_AutoSub.Size = new System.Drawing.Size(59, 18);
            this.Activity_AutoSub.TabIndex = 57;
            this.Activity_AutoSub.Text = "ACT.";
            this.Activity_AutoSub.UseVisualStyleBackColor = true;
            // 
            // Location_AutoSub
            // 
            this.Location_AutoSub.AutoSize = true;
            this.Location_AutoSub.Checked = true;
            this.Location_AutoSub.CheckState = System.Windows.Forms.CheckState.Checked;
            this.Location_AutoSub.Font = new System.Drawing.Font("Arial Rounded MT Bold", 7F);
            this.Location_AutoSub.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.Location_AutoSub.Location = new System.Drawing.Point(35, 119);
            this.Location_AutoSub.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Location_AutoSub.Name = "Location_AutoSub";
            this.Location_AutoSub.Size = new System.Drawing.Size(59, 18);
            this.Location_AutoSub.TabIndex = 58;
            this.Location_AutoSub.Text = "LOC.";
            this.Location_AutoSub.UseVisualStyleBackColor = true;
            // 
            // Flag_AutoSub
            // 
            this.Flag_AutoSub.AutoSize = true;
            this.Flag_AutoSub.Checked = true;
            this.Flag_AutoSub.CheckState = System.Windows.Forms.CheckState.Checked;
            this.Flag_AutoSub.Font = new System.Drawing.Font("Arial Rounded MT Bold", 7F);
            this.Flag_AutoSub.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.Flag_AutoSub.Location = new System.Drawing.Point(134, 119);
            this.Flag_AutoSub.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Flag_AutoSub.Name = "Flag_AutoSub";
            this.Flag_AutoSub.Size = new System.Drawing.Size(62, 18);
            this.Flag_AutoSub.TabIndex = 59;
            this.Flag_AutoSub.Text = "FLAG";
            this.Flag_AutoSub.UseVisualStyleBackColor = true;
            // 
            // Communication
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(419, 397);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Communication";
            this.Text = "Communication";
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.CheckBox Auto_Reconnect;
        private System.Windows.Forms.CheckBox Auto_Subscribe;
        private System.Windows.Forms.CheckBox PPG_AutoSub;
        private System.Windows.Forms.CheckBox GSR_AutoSub;
        private System.Windows.Forms.CheckBox Temp_AutoSub;
        private System.Windows.Forms.CheckBox IMU_AutoSub;
        private System.Windows.Forms.CheckBox Batt_AutoSub;
        private System.Windows.Forms.CheckBox Activity_AutoSub;
        private System.Windows.Forms.CheckBox Location_AutoSub;
        private System.Windows.Forms.CheckBox Flag_AutoSub;
    }
}