using System;
using System.Windows.Forms;
using static MoveR_Wearable.Form1;

namespace MoveR_Wearable
{
    public partial class Manifest : Form
    {
        private FirmwareManifest _manifest;

        public Manifest(FirmwareManifest manifest = null)
        {
            InitializeComponent();
            _manifest = manifest;
        }

        private void Manifest_Card_Enter(object sender, EventArgs e)
        {
            // You can leave it empty if you don’t need it
        }

        public void DisplayFirmwareManifest(FirmwareManifest manifest)
        {
            if (manifest == null)
            {
                MessageBox.Show("Manifest data is empty.");
                return;
            }

            lblDeviceModel.Text = manifest.deviceModel ?? "Unknown";
            lblFirmwareVersion.Text = manifest.firmwareVersion ?? "Unknown";
            txtReleaseNotes.Text = manifest.releaseNotes ?? "No release notes available";
            lblSize.Text = manifest.artifact != null ? $"{manifest.artifact.size} KB" : "N/A";
            lblReleasedDate.Text = manifest.timestamp ?? "N/A";
            txtMinBattery.Text = manifest.minBatteryPercent.ToString() + "%";

            //lnkFirmwareUrl.Text = manifest.artifact.url;
            //lnkFirmwareUrl.Links.Clear();
            //lnkFirmwareUrl.Links.Add(0, manifest.artifact.url.Length, manifest.artifact.url);
        }

        private void lnkFirmwareUrl_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
            {
                FileName = e.Link.LinkData.ToString(),
                UseShellExecute = true
            });
        }

        private void RLS_Note_Click(object sender, EventArgs e)
        {

        }

        private void Date_Click(object sender, EventArgs e)
        {

        }

        private void txtReleaseNotes_Click(object sender, EventArgs e)
        {

        }
    }
}
