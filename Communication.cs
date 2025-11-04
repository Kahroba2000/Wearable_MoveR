using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MoveR_Wearable
{
    public partial class Communication : Form
    {
        public Communication()
        {
            InitializeComponent();

            // Subscribe to events
            this.Load += Communication_Load;
            this.FormClosing += Communication_FormClosing;
            Auto_Reconnect.CheckedChanged += Auto_Reconnect_CheckedChanged;
            Auto_Subscribe.CheckedChanged += Auto_Subscribe_CheckedChanged;


            // Subscribe to all AutoSub checkboxes
            PPG_AutoSub.CheckedChanged += PPG_AutoSub_CheckedChanged;
            GSR_AutoSub.CheckedChanged += GSR_AutoSub_CheckedChanged;
            Temp_AutoSub.CheckedChanged += Temp_AutoSub_CheckedChanged;
            Batt_AutoSub.CheckedChanged += Batt_AutoSub_CheckedChanged;
            IMU_AutoSub.CheckedChanged += IMU_AutoSub_CheckedChanged;
            Activity_AutoSub.CheckedChanged += Activity_AutoSub_CheckedChanged;
            Location_AutoSub.CheckedChanged += Location_AutoSub_CheckedChanged;
            Flag_AutoSub.CheckedChanged += Flag_AutoSub_CheckedChanged;

        }

        // Load saved settings when the form opens
        private void Communication_Load(object sender, EventArgs e)
        {
            Auto_Reconnect.Checked = Properties.Settings.Default.AutoReconnect;
            Auto_Subscribe.Checked = Properties.Settings.Default.AutoSubscribe;
            PPG_AutoSub.Checked = Properties.Settings.Default.PPG_AutoSub;
            GSR_AutoSub.Checked = Properties.Settings.Default.GSR_AutoSub;
            Temp_AutoSub.Checked = Properties.Settings.Default.Temp_AutoSub;
            Batt_AutoSub.Checked = Properties.Settings.Default.Batt_AutoSub;
            IMU_AutoSub.Checked = Properties.Settings.Default.IMU_AutoSub;
            Activity_AutoSub.Checked = Properties.Settings.Default.Activity_AutoSub;
            Location_AutoSub.Checked = Properties.Settings.Default.Location_AutoSub;
            Flag_AutoSub.Checked = Properties.Settings.Default.Flag_AutoSub;
        }

        // Save settings when the form closes
        private void Communication_FormClosing(object sender, FormClosingEventArgs e)
        {
            Properties.Settings.Default.AutoReconnect = Auto_Reconnect.Checked;
            Properties.Settings.Default.AutoSubscribe = Auto_Subscribe.Checked;
            Properties.Settings.Default.Save();
        }

        // Optional: Save immediately when the checkbox changes
        private void Auto_Reconnect_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.AutoReconnect = Auto_Reconnect.Checked;
            Properties.Settings.Default.Save();
        }

        private void Auto_Subscribe_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.AutoSubscribe = Auto_Subscribe.Checked;
            Properties.Settings.Default.Save();
        }

        private void PPG_AutoSub_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.PPG_AutoSub = PPG_AutoSub.Checked;
            Properties.Settings.Default.Save();
        }

        private void GSR_AutoSub_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.GSR_AutoSub = GSR_AutoSub.Checked;
            Properties.Settings.Default.Save();
        }

        private void Temp_AutoSub_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.Temp_AutoSub = Temp_AutoSub.Checked;
            Properties.Settings.Default.Save();
        }

        private void Batt_AutoSub_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.Batt_AutoSub = Batt_AutoSub.Checked;
            Properties.Settings.Default.Save();
        }

        private void IMU_AutoSub_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.IMU_AutoSub = IMU_AutoSub.Checked;
            Properties.Settings.Default.Save();
        }

        private void Activity_AutoSub_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.Activity_AutoSub = Activity_AutoSub.Checked;
            Properties.Settings.Default.Save();
        }

        private void Location_AutoSub_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.Location_AutoSub = Location_AutoSub.Checked;
            Properties.Settings.Default.Save();
        }

        private void Flag_AutoSub_CheckedChanged(object sender, EventArgs e)
        {
            Properties.Settings.Default.Flag_AutoSub = Flag_AutoSub.Checked;
            Properties.Settings.Default.Save();
        }

    }
}