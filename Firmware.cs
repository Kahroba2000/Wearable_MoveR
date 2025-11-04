using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using InTheHand.Bluetooth;
using Plugin.BLE.Abstractions;
using DrawingColor = System.Drawing.Color;
using System.Threading;
using Plugin.BLE.Abstractions.Contracts;
using System.Collections.Concurrent;
using System.IO;
using System.Net;
using System.Diagnostics;
using System.Net.Http;


namespace MoveR_Wearable
{
    public partial class Firmware : Form
    {

        private string firmwareFilePath = string.Empty;
        private BluetoothDevice selectedDevice;
        private Action<string, DrawingColor> appendToConsole;
        private Dictionary<(string, string), Action<byte[]>> characteristicHandlers;
        private BluetoothDevice selectedDevice_ota; // Declare at the class level
        private byte[] firmwareData;  // This will hold the raw binary data
        private string firmwareUrl;  // 
        private System.Windows.Forms.Timer blinkTimer;
        private bool blinkState = false;
        private bool isUpdateAvailable = false;

        private Form1 mainForm; // reference to main window

        public Firmware(Form1 parent, BluetoothDevice device, Dictionary<(string serviceUuid, string characteristicUuid), (string characteristicName, Action<byte[]>)> handlers, string firmwareUrl = null)
        {
            InitializeComponent();
            this.selectedDevice = device;
            //this.characteristicHandlers = handlers; // store it in the form
            this.firmwareUrl = firmwareUrl; // <--- STORE IT
            this.mainForm = parent;   // store reference
            InitializeOTACharacteristicHandlers();
        }



        private void InitializeOTACharacteristicHandlers()
        {
            characteristicHandlers = new Dictionary<(string, string), Action<byte[]>>
            {
                { ("0000FE20-cc7a-482a-984a-7f2ed5b3e58f", "0000FE23-8e22-4541-9d4c-21edae82ed19"), HandleConfirmationNotification },  // Example: Heart Rate
                // Add more handlers here
            };
        }


        private void HandleConfirmationNotification(byte[] data)
        {
            // Convert the byte array to a hex string for easy viewing
            string hexString = BitConverter.ToString(data).Replace("-", " ");

            // Display the message in a MessageBox
            MessageBox.Show($"Received data from FE23 characteristic:\n{hexString}", "Confirmation Notification");
        }

        private void Browse_Button(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Binary files (*.bin)|*.bin|All files (*.*)|*.*";
                openFileDialog.Title = "Select Firmware File";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    firmwareFilePath = openFileDialog.FileName;
                    FirmwarePathTextBox.Text = firmwareFilePath;
                    // Optional: Show a message or update UI
                }
            }
        }


        private byte[] PrepareBaseAddressPayload()
        {
            if (string.IsNullOrEmpty(firmwareFilePath) || !File.Exists(firmwareFilePath))
            {
                MessageBox.Show("Firmware file not found or not selected.");
                return null;
            }

            try
            {
                long firmwareSize = new FileInfo(firmwareFilePath).Length;

                int sectorSize = 4098;
                int numberOfSectors = (int)Math.Ceiling((double)firmwareSize / sectorSize);

                byte action = 0x02; // Application File Upload
                byte[] addressOffset = new byte[] { 0x00, 0x70, 0x00};
                byte sectorsByte = (byte)Math.Min(numberOfSectors, 0x3F);

                byte[] payload = new byte[4]; // Adjust size for the 8-byte payload
                payload[0] = action; // Action byte
                Array.Copy(addressOffset, 0, payload, 1, addressOffset.Length); // Address bytes

                string hexString = BitConverter.ToString(payload).Replace("-", " ");
                Progress.Text = $"Base Address Payload (to write to FE22):\n{hexString}\n\nSectors to erase: {numberOfSectors}";
                Progress.ForeColor = Color.Black;  // Set text color to red

                return payload;
            }
            catch (Exception ex)
            {
                Progress.Text = "Error preparing base address payload.";
                Progress.ForeColor = Color.Red;  // Set text color to red
                return null;
            }
        }



        private async void Update_FW_Button(object sender, EventArgs e)
        {
            await Update_Button_Click(sender, e); // Make sure to await since it's an async method
        }




        private async Task EndFileUpload(GattCharacteristic fe22Char)
        {
            byte[] finishCommand = new byte[] { 0x07, 0x00, 0x00, 0x00 }; // 0x07 = File upload finished
            await fe22Char.WriteValueWithoutResponseAsync(finishCommand);

            Progress.Text = "File upload finished. Waiting for indication...";  // Update Progress label with the percentage
            Progress.ForeColor = Color.Black;  // Set text color to red

        }



        // Method to read the firmware binary data
        private void LoadFirmwareData()
        {
            try
            {
                // Read all bytes from the selected binary file
                firmwareData = File.ReadAllBytes(firmwareFilePath);
                Progress.Text = $"Firmware file loaded successfully. Total {firmwareData.Length} bytes.";  // Update Progress label with the percentage
                Progress.ForeColor = Color.Black;  // Set text color to red
            }
            catch (Exception ex)
            {
                Progress.Text = "Failed to read firmware file.";  // Update Progress label with the percentage
                Progress.ForeColor = Color.Red;  // Set text color to red
            }
        }


        private async Task SendRawDataInChunks(byte[] firmwareData, GattCharacteristic fe24Char)
        {
            int chunkSize = 160; // 20 bytes per chunk
            int offset = 0;

            // Total length of the firmware data
            int totalDataSize = firmwareData.Length;
            progressBar_OTA.Visible = true;

            // Loop through the firmware data and send in 20-byte chunks
            while (offset < totalDataSize)
            {
                int remaining = totalDataSize - offset;
                int sizeToSend = Math.Min(chunkSize, remaining);

                // Create a chunk of the raw data
                byte[] chunk = new byte[sizeToSend];
                Array.Copy(firmwareData, offset, chunk, 0, sizeToSend);

                // Write the chunk to the FE24 characteristic
                await fe24Char.WriteValueWithoutResponseAsync(chunk);

                // Increase the offset for the next chunk
                offset += sizeToSend;

                // Calculate the percentage of data sent
                int progressPercentage = (int)((float)offset / totalDataSize * 100);

                // Safely update the Progress label on the UI thread
                if (Progress.InvokeRequired)  // Check if we're on the UI thread
                {
                    // Use Invoke to update the label on the UI thread
                    Progress.Invoke(new Action(() =>
                    {
                        Progress.Text = $"Progress: {progressPercentage}%";  // Update Progress label with the percentage
                        progressBar_OTA.Value = progressPercentage;
                    }));
                }
                else
                {
                    Progress.Text = $"Progress: {progressPercentage}%"; // In case we're already on the UI thread
                    progressBar_OTA.Value = progressPercentage;
                }


                // Optional: Add a small delay to avoid overwhelming the device
                await Task.Delay(5); // Adjust the delay if needed
            }

            Progress.Text = "All raw data sent.";  // Update Progress label with the percentage
            Progress.ForeColor = Color.Black;  // Set text color to red
            progressBar_OTA.Visible = false;

        }


        private async Task Update_Button_Click(object sender, EventArgs e)
        {

            bool isOTAChecked = OTA_Status.Checked;

            /////     ##############################################   CHECK THE SELECTED FIRMWARE    #######################################
            // If firmwareUrl exists → download the file from the cloud instead of browsing
            if (!string.IsNullOrEmpty(firmwareUrl))
            {
                firmwareFilePath = await DownloadFirmwareAsync(firmwareUrl);
                if (string.IsNullOrEmpty(firmwareFilePath) || !File.Exists(firmwareFilePath))
                {
                    MessageBox.Show("Failed to download firmware file from the cloud.");
                    return;
                }
            }
            else
            {
                // Check if the firmware file is selected and exists locally
                if (string.IsNullOrEmpty(firmwareFilePath) || !File.Exists(firmwareFilePath))
                {
                    MessageBox.Show("Please select a valid firmware file first.");
                    return;
                }
            }

            Progress.Text = "Valid firmware file ready.";
            Progress.ForeColor = Color.Black;

            if (blinkTimer != null)
            {
                blinkTimer.Stop();
                this.Text = "Firmware | Updating...";
            }
            //#################################################################################################################################


            /////     ##############################################  Ensure the device is already connected    #######################################
            if (!isOTAChecked)
            {
                if (selectedDevice == null || !selectedDevice.Gatt.IsConnected)
                {
                    Progress.Text = "Device not connected.";  // Update Progress label with the percentage
                    Progress.ForeColor = Color.Red;  // Set text color to red
                    return;
                }
            }


            //#################################################################################################################################



            try
            {

                if (!isOTAChecked)
                {
                    bool rebootInitiated = await Request_OTA_Reboot();
                    if (!rebootInitiated)
                    {
                        return;
                    }
                    else
                    {
                        Progress.Text = "Reboot request sent. Awaiting the OTA app ...";  // Update Progress label with the percentage
                        Progress.ForeColor = Color.Black;  // Set text color to red
                    }
                }

                // 4. Start scanning for the new device (MoveR_OTA) after reboot
                await WaitForSpecificDeviceAndConnectAsync("MoveR_OTA", TimeSpan.FromSeconds(30)); // Set the timeout to 30 seconds
                //await WaitForSpecificDeviceAndConnectAsync("STM_OTA", TimeSpan.FromSeconds(30)); // Set the timeout to 30 seconds

                if (selectedDevice_ota != null && selectedDevice_ota.Gatt.IsConnected)
                {

                    bool otaStarted = await Firmware_Update_OTA();
                    if (!otaStarted)
                    {
                        return;
                    }

                }
                else
                {
                    Progress.Text = "Failed to connect or OTA service not found.";  // Update Progress label with the percentage
                    Progress.ForeColor = Color.Red;  // Set text color to red
                }

            }
            catch (Exception ex)
            {
                Progress.Text = "Error during OTA update";  // Update Progress label with the percentage
                Progress.ForeColor = Color.Red;  // Set text color to red
            }
        }

        private async Task<bool> Firmware_Update_OTA()
        {
            try
            {
                if (selectedDevice_ota != null && selectedDevice_ota.Gatt.IsConnected)
                {
                    // 1. Prepare payload for FE22 (base address)
                    byte[] payload = PrepareBaseAddressPayload();

                    // 2. Discover OTA service (FE20)
                    var otaServices = await selectedDevice_ota.Gatt.GetPrimaryServicesAsync();
                    var otaService = otaServices.FirstOrDefault(s => s.Uuid == Guid.Parse("0000FE20-cc7a-482a-984a-7f2ed5b3e58f"));
                    if (otaService == null)
                    {
                        Progress.Text = "OTA service not found.";  // Update Progress label with the percentage
                        Progress.ForeColor = Color.Red;  // Set text color to red
                        return false;
                    }

                    // 3. Get characteristics FE22, FE23, FE24
                    var otaCharacteristics = await otaService.GetCharacteristicsAsync();
                    var fe22Char = otaCharacteristics.FirstOrDefault(c => c.Uuid == Guid.Parse("0000FE22-8e22-4541-9d4c-21edae82ed19"));
                    var fe23Char = otaCharacteristics.FirstOrDefault(c => c.Uuid == Guid.Parse("0000FE23-8e22-4541-9d4c-21edae82ed19"));
                    var fe24Char = otaCharacteristics.FirstOrDefault(c => c.Uuid == Guid.Parse("0000FE24-8e22-4541-9d4c-21edae82ed19"));

                    if (fe22Char == null || fe23Char == null || fe24Char == null)
                    {
                        Progress.Text = "One or more OTA characteristics (FE22/23/24) not found.";  // Update Progress label with the percentage
                        Progress.ForeColor = Color.Red;  // Set text color to red
                        return false;
                    }

                    // 4. Write base address (start upload)
                    await fe22Char.WriteValueWithoutResponseAsync(payload);
                    Progress.Text = "Payload sent to FE22 characteristic, sending raw data...";  // Update Progress label with the percentage
                    Progress.ForeColor = Color.Black;  // Set text color to red

                    // 5. Subscribe to FE23 notifications for OTA confirmation
                    if (fe23Char.Properties.HasFlag(GattCharacteristicProperties.Notify) ||
                        fe23Char.Properties.HasFlag(GattCharacteristicProperties.Indicate))
                    {
                        try
                        {
                            await fe23Char.StartNotificationsAsync();
                            fe23Char.CharacteristicValueChanged += OnValueChanged;
                            Progress.Text = "Subscribed to FE23 notifications.";  // Update Progress label with the percentage
                            Progress.ForeColor = Color.Black;  // Set text color to red
                        }
                        catch (Exception ex)
                        {
                            Progress.Text = "Failed to subscribe to FE23";  // Update Progress label with the percentage
                            Progress.ForeColor = Color.Red;  // Set text color to red
                            return false;
                        }
                    }
                    else
                    {
                        Progress.Text = "FE23 does not support Notify or Indicate.";  // Update Progress label with the percentage
                        Progress.ForeColor = Color.Red;  // Set text color to red
                        return false;
                    }

                    // 6. Load firmware data and send via FE24
                    LoadFirmwareData();

                    await SendRawDataInChunks(firmwareData, fe24Char);

                    // 7. Finish upload (action 0x07)
                    await EndFileUpload(fe22Char);

                    return true;
                }
                else
                {
                    Progress.Text = "OTA device is not connected.";  // Update Progress label with the percentage
                    Progress.ForeColor = Color.Red;  // Set text color to red
                    return false;
                }
            }
            catch (Exception ex)
            {
                Progress.Text = "OTA initialization failed.";  // Update Progress label with the percentage
                Progress.ForeColor = Color.Red;  // Set text color to red
                return false;
            }
        }



        private async Task<bool> Request_OTA_Reboot()
        {
            try
            {
                // 1. Discover OTA Service (FE20)
                var services = await selectedDevice.Gatt.GetPrimaryServicesAsync();
                var RebootService = services.FirstOrDefault(s => s.Uuid.ToString().ToUpper().Contains("180D"));
                if (RebootService == null)
                {
                    if (Progress.InvokeRequired)  // Check if we're on the UI thread
                    {
                        // Use Invoke to update the label on the UI thread
                        Progress.Invoke(new Action(() =>
                        {
                            Progress.Text = "OTA Service not found.";  // Update Progress label with the percentage
                            Progress.ForeColor = Color.Red;  // Set text color to red
                        }));
                    }
                    return false;
                }

                // 2. Get OTA Characteristics (FE11)
                var characteristics = await RebootService.GetCharacteristicsAsync();
                var rebootChar = characteristics.FirstOrDefault(c => c.Uuid == Guid.Parse("0000fe11-8e22-4541-9d4c-21edae82ed19"));

                if (rebootChar == null)
                {
                    if (Progress.InvokeRequired)  // Check if we're on the UI thread
                    {
                        // Use Invoke to update the label on the UI thread
                        Progress.Invoke(new Action(() =>
                        {
                            Progress.Text = "OTA Characteristics not found.";  // Update Progress label with the percentage
                            Progress.ForeColor = Color.Red;  // Set text color to red
                        }));
                    }
                    return false;
                }

                long firmwareSize = new FileInfo(firmwareFilePath).Length;
                int sectorSize = 4096;
                int numberOfSectors = (int)Math.Ceiling((double)firmwareSize / sectorSize);
                byte sectorsByte = (byte)Math.Min(numberOfSectors, 0x3F);
                //sectorsByte *= 2;

                // 3. Send Reboot Request to initiate OTA mode (write to the FE11 characteristic)
                byte[] rebootCommand = new byte[] { 0x01, 0x07, sectorsByte };
                await rebootChar.WriteValueWithoutResponseAsync(rebootCommand);

                return true;
            }
            catch (Exception ex)
            {
                if (Progress.InvokeRequired)  // Check if we're on the UI thread
                {
                    // Use Invoke to update the label on the UI thread
                    Progress.Invoke(new Action(() =>
                    {
                        Progress.Text = $"Error during OTA reboot request: {ex.Message}";  // Update Progress label with the percentage
                        Progress.ForeColor = Color.Red;  // Set text color to red
                    }));
                }
                return false;
            }
        }


        public async Task WaitForSpecificDeviceAndConnectAsync(string targetDeviceName, TimeSpan timeout)
        {
            try
            {
                // Start scanning for BLE devices
                //consoleForm.AppendMessage($"Starting scan for {targetDeviceName}...", Color.Blue);

                var cts = new CancellationTokenSource(timeout); // Create a timeout for scanning
                bool deviceFound = false;

                // Start scanning for devices
                IReadOnlyCollection<BluetoothDevice> devices = await Bluetooth.ScanForDevicesAsync();

                foreach (var device in devices)
                {
                    // Check if the device name matches the target device name
                    if (device.Name.Equals(targetDeviceName, StringComparison.OrdinalIgnoreCase))
                    {
                        //consoleForm.AppendMessage($"Device found: {device.Name}", Color.Green);
                        selectedDevice_ota = device;
                        deviceFound = true;
                        break;
                    }
                }

                if (deviceFound)
                {
                    Progress.Text = "OTA app found. Connecting...";  // Update Progress label with the percentage
                    Progress.ForeColor = Color.Black;  // Set text color to red

                    try
                    {
                        // Attempt to connect to the device using Gatt
                        await selectedDevice_ota.Gatt.ConnectAsync();

                        if (selectedDevice_ota.Gatt.IsConnected)
                        {
                            //consoleForm.AppendMessage($"Connected to {selectedDevice_ota.Name}", Color.Green);

                            // Now, retrieve the services and characteristics for the connected device
                            var services = await selectedDevice_ota.Gatt.GetPrimaryServicesAsync();
                            StringBuilder characteristicsList = new StringBuilder();

                            foreach (var service in services)
                            {
                                var characteristics = await service.GetCharacteristicsAsync();
                                characteristicsList.AppendLine($"Service: {service.Uuid}");

                                foreach (var characteristic in characteristics)
                                {
                                    characteristicsList.AppendLine($"  - Characteristic: {characteristic.Uuid}");
                                }
                            }


                        }
                        else
                        {
                            Progress.Text = "Failed to connect to the device.";  // Update Progress label with the percentage
                            Progress.ForeColor = Color.Red;  // Set text color to red
                        }
                    }
                    catch (Exception ex)
                    {
                        Progress.Text = "$\"Error connecting to {selectedDevice.Name}: {ex.Message}\", \"Connection Error\"";  // Update Progress label with the percentage
                        Progress.ForeColor = Color.Red;  // Set text color to red
                    }
                }
                else
                {
                    Progress.Text = "OTA app not found within the timeout.";  // Update Progress label with the percentage
                    Progress.ForeColor = Color.Red;  // Set text color to red
                }
            }
            catch (Exception ex)
            {
                //consoleForm.AppendMessage($"Error scanning for BLE devices: {ex.Message}", Color.Red);
            }
        }






        // This is triggered when the confirmation characteristic (FE23) sends a value back
        private void OnValueChanged(object sender, GattCharacteristicValueChangedEventArgs e)
        {

            // Check if the new value is valid
            if (e.Value != null && e.Value.Length > 0)
            {
                // Convert byte array to a hex string for easier readability
                string hexString = BitConverter.ToString(e.Value.ToArray()).Replace("-", " ");

                if (Progress.InvokeRequired)  // Check if we're on the UI thread
                {
                    // Use Invoke to update the label on the UI thread
                    Progress.Invoke(new Action(() =>
                    {
                        Progress.Text = "Successfully updated."; // In case we're already on the UI thread
                        Progress.ForeColor = Color.Green;  // Set text color to red
                    }));
                }
                else
                {
                    Progress.Text = "Successfully updated."; // In case we're already on the UI thread
                    Progress.ForeColor = Color.Green;  // Set text color to red
                }

                if (!string.IsNullOrEmpty(firmwareUrl) && File.Exists(firmwareFilePath))
                {
                    try { File.Delete(firmwareFilePath); } catch { /* ignore */ }
                }
            }
            else
            {
                if (Progress.InvokeRequired)  // Check if we're on the UI thread
                {
                    // Use Invoke to update the label on the UI thread
                    Progress.Invoke(new Action(() =>
                    {
                        Progress.Text = "Received empty or null value FE23 Notification"; // In case we're already on the UI thread
                        Progress.ForeColor = Color.Green;  // Set text color to red
                    }));
                }
                else
                {
                    Progress.Text = "Received empty or null value FE23 Notification"; // In case we're already on the UI thread
                    Progress.ForeColor = Color.Green;  // Set text color to red
                }
            }

            /*
            var characteristic = sender as GattCharacteristic;
            if (characteristic == null) return;

            var newValue = e.Value;
            if (newValue == null || newValue.Length == 0)
            {
                consoleForm.AppendMessage("Received empty or null characteristic value.", Color.Red);
                return;
            }

            // Debug: Print the raw byte array to see its contents
            consoleForm.AppendMessage($"Received raw data: {BitConverter.ToString(newValue.ToArray())}", Color.Cyan);

            // Retrieve the service and characteristic UUIDs
            string serviceUuid = characteristic.Service.Uuid.ToString();
            string characteristicUuid = characteristic.Uuid.ToString();

            // Check if a handler exists for this combination
            if (characteristicHandlers.TryGetValue((serviceUuid, characteristicUuid), out var handler))
            {
                // Call the appropriate handler with the received data
                handler(newValue.ToArray());
            }
            else
            {
                consoleForm.AppendMessage($"No handler found for Service: {serviceUuid}, Characteristic: {characteristicUuid}", Color.Red);
            }

            */
        }


        private async Task<string> DownloadFirmwareAsync(string url)
        {
            try
            {
                Progress.Text = "Downloading firmware from cloud...";
                Progress.ForeColor = Color.Blue;

                using (var httpClient = new HttpClient())
                {
                    var response = await httpClient.GetAsync(url);
                    response.EnsureSuccessStatusCode();

                    // Save it to a temporary file
                    string tempFilePath = Path.Combine(Path.GetTempPath(), "firmware_update.bin");
                    using (var fs = new FileStream(tempFilePath, FileMode.Create, FileAccess.Write))
                    {
                        await response.Content.CopyToAsync(fs);
                    }

                    Progress.Text = $"Firmware downloaded successfully ({tempFilePath})";
                    Progress.ForeColor = Color.Green;

                    return tempFilePath;
                }
            }
            catch (Exception ex)
            {
                Progress.Text = $"❌ Failed to download firmware: {ex.Message}";
                Progress.ForeColor = Color.Red;
                return null;
            }
        }



        public void ShowUpdateAvailableUI()
        {
            // Mark update as available
            isUpdateAvailable = true;

            // Disable Browse button
            BrowseButton.Enabled = false;
            BrowseButton.BackColor = Color.LightGray;

            // Update Progress label
            Progress.Text = "🔔 A new firmware update is available. Click 'Update Firmware' to start.";
            Progress.ForeColor = Color.OrangeRed;

            // Start blinking title
            if (blinkTimer != null)
            {
                blinkTimer.Stop();
                blinkTimer.Dispose();
            }

            blinkTimer = new System.Windows.Forms.Timer();
            blinkTimer.Interval = 600; // blink every 0.6 seconds
            blinkTimer.Tick += (s, ev) =>
            {
                blinkState = !blinkState;
                this.Text = blinkState
                    ? "Firmware | ⚠️ New update available"
                    : "Firmware"; // alternate title
            };
            blinkTimer.Start();
        }



        private void Firmware_Load(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(firmwareUrl))
            {
                // Mark update as available
                isUpdateAvailable = true;

                // Disable the Browse button
                BrowseButton.Enabled = false;
                OTA_Status.Enabled = true;
                BrowseButton.BackColor = Color.LightGray;

                // Set initial title
                this.Text = "Firmware | ⚠️ New update available";

                // Update label text
                Progress.Text = "🔔 A new firmware update is available.\nClick 'Update Firmware' to start.";
                Progress.ForeColor = Color.OrangeRed;

                // Start blinking title
                blinkTimer = new System.Windows.Forms.Timer();
                blinkTimer.Interval = 600; // blink every 0.6 seconds
                blinkTimer.Tick += (s, ev) =>
                {
                    blinkState = !blinkState;
                    this.Text = blinkState
                        ? "Firmware | ⚠️ New update available"
                        : "Firmware"; // alternate title
                };
                blinkTimer.Start();
            }
            else
            {
                // Normal manual mode
                isUpdateAvailable = false;
                this.Text = "Firmware";
                BrowseButton.Enabled = true;
                OTA_Status.Enabled = true;
                Progress.Text = "Please select a firmware file or wait for an update check.";
                Progress.ForeColor = Color.Black;
            }
            UpdateFWVersionLabel();
        }

        private void FW_Version_Click(object sender, EventArgs e)
        {

        }

        private void UpdateFWVersionLabel()
        {
            if (mainForm.LastDeviceManifest != null)
            {
                string currentVersion = mainForm.LastDeviceManifest.firmwareVersion;

                if (mainForm.LastCloudManifest != null)
                {
                    string newVersion = mainForm.LastCloudManifest.firmwareVersion;
                    if (mainForm.IsNewerVersion(newVersion, currentVersion))
                    {
                        FW_Version.Text = $"Current FW: {currentVersion} → {newVersion}";
                    }
                    else
                    {
                        FW_Version.Text = $"Current FW: {currentVersion}";
                    }
                }
                else
                {
                    FW_Version.Text = $"Current FW: {currentVersion}";
                }
            }
            else
            {
                FW_Version.Text = "Current FW: Unknown";
            }
        }

        private async void FW_Online_Check_Click(object sender, EventArgs e)
        {
            Progress.Text = "🔍 Checking for online firmware update...";
            Progress.ForeColor = Color.Blue;

            try
            {
                if (mainForm != null)
                {
                    await mainForm.AutoCheckFirmwareUpdate(skipFirmwarePopup: true);

                    // If update is available, show blinking title and update label
                    if (mainForm.IsFirmwareUpdateAvailable) // You can set this flag inside AutoCheckFirmwareUpdate
                    {
                        UpdateFWVersionLabel();
                        ShowUpdateAvailableUI();
                    }
                }
            }
            catch (Exception ex)
            {
                Progress.Text = $"❌ Exception during FW check: {ex.Message}";
                Progress.ForeColor = Color.Red;
            }
        }
    }
}
