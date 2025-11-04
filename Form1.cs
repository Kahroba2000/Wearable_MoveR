using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using InTheHand.Bluetooth;
using Newtonsoft.Json;
using OxyPlot;
using OxyPlot.Axes;
using OxyPlot.Legends;
using OxyPlot.Series;
using OxyPlot.WindowsForms;
using WinFormsTimer = System.Windows.Forms.Timer;
using MoveR_Wearable.Filters;
using System.Numerics;
using System.ComponentModel;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MoveR_Wearable
{

    public partial class Form1 : Form
    {

        private HttpClient _httpClient = new HttpClient();
        private string currentFirmwareVersion = "1.2.0";
        private string Device_Name = "D1001";
        private string masterKey = "tTf6N6Jc47EwRZQ7d9G1o5bMuwK0rN6lXfRZtGYo6Qk=";


        private Dictionary<Rectangle, Block> blockRects = new Dictionary<Rectangle, Block>();



        public static bool AutoReconnect
        {
            get => Properties.Settings.Default.AutoReconnect;
            set
            {
                Properties.Settings.Default.AutoReconnect = value;
                Properties.Settings.Default.Save();
            }
        }

        public static bool AutoSubscribe
        {
            get => Properties.Settings.Default.AutoSubscribe;
            set
            {
                Properties.Settings.Default.AutoSubscribe = value;
                Properties.Settings.Default.Save();
            }
        }

        public static bool PPG_AutoSub
        {
            get => Properties.Settings.Default.PPG_AutoSub;
            set
            {
                Properties.Settings.Default.PPG_AutoSub = value;
                Properties.Settings.Default.Save();
            }
        }

        public static bool GSR_AutoSub
        {
            get => Properties.Settings.Default.GSR_AutoSub;
            set
            {
                Properties.Settings.Default.GSR_AutoSub = value;
                Properties.Settings.Default.Save();
            }
        }

        public static bool Temp_AutoSub
        {
            get => Properties.Settings.Default.Temp_AutoSub;
            set
            {
                Properties.Settings.Default.Temp_AutoSub = value;
                Properties.Settings.Default.Save();
            }
        }

        public static bool Batt_AutoSub
        {
            get => Properties.Settings.Default.Batt_AutoSub;
            set
            {
                Properties.Settings.Default.Batt_AutoSub = value;
                Properties.Settings.Default.Save();
            }
        }

        public static bool IMU_AutoSub
        {
            get => Properties.Settings.Default.IMU_AutoSub;
            set
            {
                Properties.Settings.Default.IMU_AutoSub = value;
                Properties.Settings.Default.Save();
            }
        }

        public static bool Activity_AutoSub
        {
            get => Properties.Settings.Default.Activity_AutoSub;
            set
            {
                Properties.Settings.Default.Activity_AutoSub = value;
                Properties.Settings.Default.Save();
            }
        }

        public static bool Location_AutoSub
        {
            get => Properties.Settings.Default.Location_AutoSub;
            set
            {
                Properties.Settings.Default.Location_AutoSub = value;
                Properties.Settings.Default.Save();
            }
        }

        public static bool Flag_AutoSub
        {
            get => Properties.Settings.Default.Flag_AutoSub;
            set
            {
                Properties.Settings.Default.Flag_AutoSub = value;
                Properties.Settings.Default.Save();
            }
        }

            // ✅ Put the dictionary here:
            public static readonly Dictionary<string, Func<bool>> AutoSubSettings =
            new Dictionary<string, Func<bool>>()
            {
                { "PPG", () => PPG_AutoSub },
                { "GSR", () => GSR_AutoSub },
                { "Temperature", () => Temp_AutoSub },
                { "Battery Level", () => Batt_AutoSub },
                { "IMU", () => IMU_AutoSub },
                { "Activity", () => Activity_AutoSub },
                { "Location", () => Location_AutoSub },
                { "Flag", () => Flag_AutoSub }
            };


        private bool recording = false;
        private string dataType = "";
        private StreamWriter csvFile = null;
        private readonly string magicWordStart = "1-2-4-3-6-5-8-7"; // Replace with your actual magic word
        private readonly string magicWordEnd = "7-8-5-6-3-4-2-1";   // Replace with your actual magic word
        private List<string> currentRow = new List<string>();

        // Define the dictionaries to store plot data, time data, colors, etc.
        private Dictionary<string, List<double>> plotDataDict = new Dictionary<string, List<double>>();
        private Dictionary<string, List<double>> timeDataDict = new Dictionary<string, List<double>>();
        private Dictionary<string, Color> colors = new Dictionary<string, Color>();
        private Dictionary<string, Label> labels = new Dictionary<string, Label>();  // For displaying values
        private Queue<Color> colorCycle = new Queue<Color>(new[] { Color.Red, Color.Green, Color.Blue, Color.Purple, Color.Black });

        private Dictionary<string, bool> seriesVisibility = new Dictionary<string, bool>();
        private Dictionary<string, BluetoothDevice> deviceDictionary = new Dictionary<string, BluetoothDevice>();

        private byte First_Meta_Recived = 0; // Tracks if we're waiting for the metadata batch

        private byte[] metadataBuffer = new byte[0]; // Buffer to hold incomplete metadata
        private readonly byte[] startMagicWord = { 2, 1, 4, 3, 6, 5, 8, 7 }; // Start magic word
        private readonly byte[] endMagicWord = { 7, 8, 5, 6, 3, 4, 2, 1 };   // End magic word

        // Global variables to manage data reception
        private bool awaitingMetadata = false;  // For metadata (0x07 request)
        private bool awaitingManifest = true;  // For metadata (0x07 request)

        private bool awaitingData = false;      // For serialized data (0x06 request)
        private List<byte> dataBuffer = new List<byte>();  // Buffer to hold serialized data

        private Dictionary<string, PlotView> plotViewsDict = new Dictionary<string, PlotView>();
        private DateTime? dataStartTime;
        private int dataPacketCount = 0;
        private int data_Dwnld_PacketCount = 0;
        private int totalExpectedPackets;
        private CircularProgressBar.CircularProgressBar circularProgressBar;

        // Define a concurrent queue to store incoming packets
        private ConcurrentQueue<byte[]> dataQueue = new ConcurrentQueue<byte[]>();
        private bool isProcessingQueue = false;

        bool notificationSubscribed = false;
        private DateTime? lastReceivedTime = null;  // Store the last received time (nullable)

        private string selectedDeviceModel = "MoveR-Lite"; // You can set this based on user selection (e.g., from ComboBox)
        
        private bool visualisationPaused = false;


        private bool enableAreaFill = false;
        private bool enableInterpolation = false;
        private bool enableAutoScaleY = false;
        private bool enableMarkers = false;
        private bool enableSmoothing = false;
        private bool enableDotPlot = false;

        public Device_FirmwareManifest LastDeviceManifest { get; private set; }
        public FirmwareManifest LastCloudManifest { get; set; } = null;



        public class MetadataEntry
        {
            public string ID { get; set; }
            public ulong StartTime { get; set; }
            public ulong EndTime { get; set; }
            public uint StartPage { get; set; }
            public uint EndPage { get; set; }
            public uint NumPages { get; set; }
        }


        public class BleServiceCharacteristic
        {
            public string ServiceName { get; set; }
            public string ServiceUuid { get; set; }
            public string CharacteristicUuid { get; set; }
            public string Properties { get; set; }
        }
        public static class BleDataStore
        {
            public static List<BleServiceCharacteristic> ServiceCharacteristics { get; set; }
                = new List<BleServiceCharacteristic>();
        }

        // Dictionary to store metadata for each category (ACC, PPG, etc.)
        private Dictionary<string, List<MetadataEntry>> metadataDictionary = new Dictionary<string, List<MetadataEntry>>();
        private Dictionary<string, List<Dictionary<string, object>>> metadataStore = new Dictionary<string, List<Dictionary<string, object>>>();
        private Dictionary<string, List<string>> dicMetadata = new Dictionary<string, List<string>>();
        private Dictionary<(string serviceUuid, string characteristicUuid), (string characteristicName, Action<byte[]>)> characteristicHandlers;
        private List<string> discoveredMetrics = new List<string>();


        private BluetoothDevice selectedDevice; // Declare at the class level

        private SerialPort serialPort;

        private string greenValue = null;
        private string accX = null;
        private string accY = null;
        private string accZ = null;
        private string accTimestamp = null;
        private string tempValue = null;
        private string tempTimestamp = null;
        private string gsrValue = null;
        private string gsrTimestamp = null;

        private double HR;
        private DateTime startTime;
        private Action<string> ManifestReceived;


        private uint lastSpo2 = 0;  // Store the last received value
        private uint PPG_missed = 0; // Store the total missed values
        private bool isFirstPacket = true; // Flag to handle the first received value
        private uint totalReceived = 0; // Store the total received values

        private Map mapForm; // Declare at the class level if you want to reuse it
        private readonly double sampleRateHz = 50; // or whatever your actual GSR sampling rate is


        private bool Record_Data_Live = false;
        private bool isRecording = false;

        private StreamWriter dataWriter; // For PPG
        private string currentFilePath;

        private StreamWriter imuWriter;  // For IMU
        private string imuFilePath;


        private StreamWriter tempWriter;
        private string tempFilePath;


        private StreamWriter gsrWriter;
        private string gsrFilePath;

        private BLE_Analyser bleAnalyserForm;
        private Communication communicationForm;

        class PpgSample
        {
            public float Green;
            public float Red;
            public float Ir;
            public byte Spo2;
            public byte Hr;
            public byte Hrv;
            public byte Rr;
            public uint Timestamp;
        }

        private List<PpgSample> sampleBuffer = new List<PpgSample>();
        private CancellationTokenSource playbackCts;
        private Task playbackTask;


        private List<double> ppgValues = new List<double>();
        private List<double> ppgTimestamps = new List<double>();
        private DateTime plotStartTime;
        private uint firstTimestamp = 0;



        public class GsrSample
        {
            public float GsrMean { get; set; }
            public uint Timestamp { get; set; }
        }

        private List<GsrSample> gsrSampleBuffer = new List<GsrSample>();
        private List<double> gsrValues = new List<double>();
        private List<double> gsrTimestamps = new List<double>();

        private bool gsrPlotInitialized = false;
        private uint gsrFirstTimestamp = 0;
        private DateTime gsrPlotStartTime;
        private CancellationTokenSource gsrPlaybackCts;
        private Task gsrPlaybackTask;



        // Class-level variables
        private int PPGmtuPacketCount = 0;
        private Stopwatch ppgStopwatch = Stopwatch.StartNew();
        private long lastSampleRateUpdate = 0;  // milliseconds elapsed in stopwatch
        private readonly int sampleRateUpdateIntervalMs = 1000; // update every 1 second
        private readonly int PPGsamplesPerMtu = 28;  // fixed samples per MTU
        private double latestPpgSampleRate = 0.0;


        // Class-level variables (similar to PPG)
        private int GSRmtuPacketCount = 0;
        private Stopwatch gsrStopwatch = Stopwatch.StartNew();
        private long lastGsrSampleRateUpdate = 0;
        private readonly int GSRsamplesPerMtu = 56;  // fixed samples per GSR MTU
        private double latestGsrSampleRate = 0.0;

        // --- ACC tracking variables (modeled after GSR) ---
        private int ACCmtuPacketCount = 0;
        private Stopwatch accStopwatch = Stopwatch.StartNew();
        private long lastAccSampleRateUpdate = 0;
        private readonly int ACCsamplesPerMtu = 28;  // Example: adjust based on firmware MAX_ACC_SAMPLES
        private double latestAccSampleRate = 0.0;

        private int IMUmtuPacketCount = 0;
        private Stopwatch imuStopwatch = Stopwatch.StartNew();
        private long lastImuSampleRateUpdate = 0;  // ms elapsed in stopwatch
        private readonly int IMUsamplesPerMtu = 28;  // fixed samples per MTU
        private double latestImuSampleRate = 0.0;
        public bool IsFirmwareUpdateAvailable { get; set; } = false;


        public class AccSample
        {
            public float X;
            public float Y;
            public float Z;
            public uint Timestamp;
        }

        // Shared buffer
        private List<AccSample> accSampleBuffer = new List<AccSample>();
        private CancellationTokenSource accPlaybackCts;
        private Task accPlaybackTask;

        private List<double> accTimestamps = new List<double>();
        private List<double> accXValues = new List<double>();
        private List<double> accYValues = new List<double>();
        private List<double> accZValues = new List<double>();

        private uint accFirstTimestamp = 0;
        private bool accPlotInitialized = false;


        private List<(float green, float red, float ir, float timestamp)> ppgBuffer =
            new List<(float green, float red, float ir, float timestamp)>();

        private List<(float gsr, float gsrMean, float timestamp)> gsrBuffer =
            new List<(float gsr, float gsrMean, float timestamp)>();

        private List<(float X, float Y, float Z, float Timestamp, ushort sampleCount)> accBuffer =
            new List<(float X, float Y, float Z, float Timestamp, ushort sampleCount)>();

        private object bufferLock = new object();
        private System.Windows.Forms.Timer playbackTimer;
        private CancellationTokenSource cts = new CancellationTokenSource();
        private float playbackStartTime;
        private bool playbackStarted;


        private bool plotInitialized = false;

        public Form1()
        {
            InitializeComponent();
            LoadAvailablePorts();
            CreatePlot();
            InitializeImageList();
            InitializeCharacteristicHandlers();

            consoleForm = new Console(this);
            consoleForm.Hide(); // keep it hidden until needed
            this.Load += Form1_Load;  // subscribe to the Load event

            panel2.Paint += Panel2_Paint;
            panel2.MouseClick += Panel2_MouseClick;

            CreateSampleBlocks();
            //DrawBlocks();

        }


        private void Panel2_MouseClick(object sender, MouseEventArgs e)
        {
            // Check if click is inside any block
            foreach (var kvp in blockRects)
            {
                Rectangle rect = kvp.Key;
                Block block = kvp.Value;

                if (rect.Contains(e.Location))
                {
                    // ✅ Block clicked — open Add_Filter form
                    if (ADDFILTER == null || ADDFILTER.IsDisposed)
                    {
                        ADDFILTER = new Add_Filter(blocks, this);
                        ADDFILTER.SignalName_received = block.Signal;
                        ADDFILTER.FilterId_received = block.Id;
                        ADDFILTER.Priority_received = block.Priority;
                        ADDFILTER.FilterType_received = block.Mode;
                        ADDFILTER.Method_received = block.Method;
                        ADDFILTER.Show();
                    }
                    else
                    {
                        // Bring to front and update data if already open
                        ADDFILTER.SignalName_received = block.Signal;
                        ADDFILTER.FilterId_received = block.Id;
                        ADDFILTER.Priority_received = block.Priority;
                        ADDFILTER.FilterType_received = block.Mode;
                        ADDFILTER.Method_received = block.Method;
                        ADDFILTER.BringToFront();
                    }

                    break; // Stop after finding the first hit
                }
            }
        }

        public void RefreshBlocksPanel()
        {
            // Force panel repaint, which will redraw blocks and recalc blockRects
            panel2.Invalidate();
        }


        private void Panel2_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int startY = 40;
            int lineGap = 100;
            int margin = 20;
            int blockHeight = 60;
            int gapX = 20;

            if (blocks == null) return;

            // clear previous rectangles for click detection
            blockRects.Clear();

            string[] signals = { "PPG", "GSR", "ACC", "TEMP", "ECG", "BIOZ" };

            // load icons safely
            var signalIcons = new Dictionary<string, Image>
            {
                ["PPG"] = Properties.Resources.OFE,
                ["GSR"] = Properties.Resources.Electrodes,
                ["ACC"] = Properties.Resources.IMU,
                ["TEMP"] = Properties.Resources.Thermometer,
                ["ECG"] = Properties.Resources.Electrodes,
                ["BIOZ"] = Properties.Resources.Electrodes
            };

            // --- Compute maximum blocks in any row ---
            int maxBlocksInAnyRow = blocks
                .GroupBy(b => b.Signal)
                .Select(g => g.Count())
                .DefaultIfEmpty(1)
                .Max();

            // --- Fixed block width for all rows ---
            int availableWidth = panel2.Width - 2 * margin - (gapX * (maxBlocksInAnyRow - 1));
            int fixedBlockWidth = Math.Min(100, availableWidth / maxBlocksInAnyRow);

            int plotWidth = 2 * fixedBlockWidth;
            int plotPadding = 20; // distance from panel edge

            foreach (string signal in signals)
            {
                int yOffset = startY + Array.IndexOf(signals, signal) * lineGap;
                Image icon = signalIcons.ContainsKey(signal) ? signalIcons[signal] : null;

                DrawSignalChain(e.Graphics, signal, yOffset, margin, blockHeight, gapX, icon, fixedBlockWidth, plotWidth, plotPadding);
            }
        }

        private void DrawSignalChain(Graphics g, string signal, int y, int margin, int blockHeight, int gapX, Image startIcon, int blockWidth, int plotWidth, int plotPadding)
        {
            var signalBlocks = blocks
                .Where(b => b.Signal == signal)
                .OrderBy(b => b.Priority)
                .ToList();

            int iconSize = 130;
            int x = margin;
            Rectangle iconRect = Rectangle.Empty;

            // --- Draw start icon ---
            if (startIcon != null)
            {
                iconRect = new Rectangle(x, y, iconSize, iconSize / 2);
                g.DrawImage(startIcon, iconRect);
                x += iconSize + 10;
            }

            // --- Draw filter blocks ---
            List<Rectangle> blockRectsInOrder = new List<Rectangle>();

            foreach (var block in signalBlocks)
            {
                Rectangle rect = new Rectangle(x, y, blockWidth, blockHeight);
                blockRects[rect] = block;
                blockRectsInOrder.Add(rect);

                Color blockColor = Color.LightSteelBlue;
                using (Pen borderPen = new Pen(Color.Gray, 1))
                    DrawRoundedRectangle(g, borderPen, rect, 8, blockColor);

                // Draw block label
                string freqText = "";
                string type = block.Mode?.Trim() ?? "";

                if (type.Equals("High Pass", StringComparison.OrdinalIgnoreCase))
                    freqText = "F: " + (block.F1.Length > 0 ? block.F1[0] : 0) + " Hz";
                else if (type.Equals("Low Pass", StringComparison.OrdinalIgnoreCase))
                    freqText = "F: " + (block.F2.Length > 0 ? block.F2[0] : 0) + " Hz";
                else if (type.Equals("Band Pass", StringComparison.OrdinalIgnoreCase) ||
                         type.Equals("Band Stop", StringComparison.OrdinalIgnoreCase))
                    freqText = "F1: " + (block.F1.Length > 0 ? block.F1[0] : 0) + "  F2: " + (block.F2.Length > 0 ? block.F2[0] : 0) + " Hz";
                else if (type.Equals("Moving Average", StringComparison.OrdinalIgnoreCase))
                    freqText = "Window: " + block.WindowSize;

                string labelText = type + "  " + freqText + "  " + block.Method;
                g.DrawString(labelText, this.Font, Brushes.Black,
                    new RectangleF(rect.X + 5, rect.Y + 5, rect.Width / 2 - 10, rect.Height - 10));

                DrawProfessionalResponse(g, rect, block);

                x += blockWidth + gapX;
            }

            // --- Determine last rectangle ---
            Rectangle lastRect = blockRectsInOrder.Count > 0 ? blockRectsInOrder.Last() : new Rectangle(x, y, 0, blockHeight);

            // --- Draw arrows ---
            using (Pen arrowPen = new Pen(Color.Gray, 3) { EndCap = System.Drawing.Drawing2D.LineCap.ArrowAnchor })
            {
                for (int i = 0; i < blockRectsInOrder.Count; i++)
                {
                    Point start = (i == 0 && startIcon != null)
                        ? new Point(iconRect.Right, iconRect.Top + iconRect.Height / 2)
                        : new Point(blockRectsInOrder[i - 1].Right, blockRectsInOrder[i - 1].Top + blockRectsInOrder[i - 1].Height / 2);

                    Point end = new Point(blockRectsInOrder[i].Left, blockRectsInOrder[i].Top + blockRectsInOrder[i].Height / 2);
                    g.DrawLine(arrowPen, start, end);
                }
            }

            // --- Draw last arrow partially behind the plot ---
            Rectangle plotRect = new Rectangle(panel2.Width - margin - plotPadding - plotWidth, lastRect.Top, plotWidth, blockHeight);

            Point arrowStart = new Point(lastRect.Right, lastRect.Top + lastRect.Height / 2);
            Point arrowEnd = new Point(panel2.Width - margin, lastRect.Top + lastRect.Height / 2);
            int plotLeft = plotRect.Left;
            int plotRight = plotRect.Right;

            // Segment before plot
            if (arrowStart.X < plotLeft)
            {
                using (Pen pen = new Pen(Color.Gray, 3) { EndCap = System.Drawing.Drawing2D.LineCap.Flat })
                    g.DrawLine(pen, arrowStart, new Point(plotLeft, arrowStart.Y));
            }

            // Segment under plot (faded)
            if (plotLeft < plotRight)
            {
                using (Pen pen = new Pen(Color.FromArgb(100, 128, 128, 128), 3) { EndCap = System.Drawing.Drawing2D.LineCap.Flat })
                    g.DrawLine(pen, new Point(plotLeft, arrowStart.Y), new Point(plotRight, arrowEnd.Y));
            }

            // Segment after plot
            if (plotRight < arrowEnd.X)
            {
                using (Pen pen = new Pen(Color.Gray, 3) { EndCap = System.Drawing.Drawing2D.LineCap.ArrowAnchor })
                    g.DrawLine(pen, new Point(plotRight, arrowStart.Y), arrowEnd);
            }

            // --- Draw professional 2D plot with cascaded response in panel2 ---
            DrawProfessional2DPlot(g, plotRect, signalBlocks);
        }


        private void DrawProfessional2DPlot(Graphics g, Rectangle rect, List<Block> chain = null)
        {
            // --- Transparent background ---
            using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(60, 200, 200, 200)))
                g.FillRectangle(bgBrush, rect);

            // --- Draw grid lines ---
            using (Pen gridPen = new Pen(Color.LightGray))
            {
                int verticalLevels = 5;
                int horizontalLevels = 5;

                for (int i = 1; i < verticalLevels; i++)
                    g.DrawLine(gridPen, rect.Left + i * rect.Width / verticalLevels, rect.Top, rect.Left + i * rect.Width / verticalLevels, rect.Bottom);

                for (int i = 1; i < horizontalLevels; i++)
                    g.DrawLine(gridPen, rect.Left, rect.Top + i * rect.Height / horizontalLevels, rect.Right, rect.Top + i * rect.Height / horizontalLevels);
            }

            // --- Draw frequency response if chain provided ---
            if (chain != null && chain.Count > 0)
            {
                var (freq, gain) = ComputeCascadedResponse(chain);

                // --- Clamped display range for better visualization ---
                double displayMin = -40;   // minimum dB to show
                double displayMax = 5;     // maximum dB to show
                double gainRange = displayMax - displayMin;

                double plotMargin = 0.05; // 5% top/bottom margin
                int points = freq.Length;
                Point[] wavePoints = new Point[points];

                for (int i = 0; i < points; i++)
                {
                    double xRatio = freq[i] / (chain[0].SampleRate / 2.0);

                    // --- Clamp gain to display range ---
                    double clampedGain = Math.Max(displayMin, Math.Min(displayMax, gain[i]));
                    double yRatio = (clampedGain - displayMin) / gainRange;

                    // Add top/bottom margin
                    yRatio = plotMargin + yRatio * (1 - 2 * plotMargin);

                    int x = rect.Left + (int)(xRatio * rect.Width);
                    int y = rect.Bottom - (int)(yRatio * rect.Height);

                    // Clamp coordinates to avoid overflow
                    x = Math.Max(rect.Left, Math.Min(rect.Right, x));
                    y = Math.Max(rect.Top, Math.Min(rect.Bottom, y));

                    wavePoints[i] = new Point(x, y);
                }

                using (Pen wavePen = new Pen(Color.DarkBlue, 2))
                    g.DrawLines(wavePen, wavePoints);
            }

            // --- Draw border ---
            using (Pen borderPen = new Pen(Color.Black, 1))
                g.DrawRectangle(borderPen, rect);
        }


        // --- Compute cascaded response ---
        private (double[] freq, double[] gain) ComputeCascadedResponse(List<Block> chain, int samplePoints = 512)
        {
            if (chain.Count == 0) return (new double[0], new double[0]);

            double[] freq = null;
            double[] gain = null;

            foreach (var block in chain)
            {
                var (f, g) = ComputeFrequencyResponse(block, samplePoints);

                if (freq == null)
                {
                    freq = f;
                    gain = g;
                }
                else
                {
                    for (int i = 0; i < g.Length; i++)
                        gain[i] += g[i]; // dB addition for cascaded filters
                }
            }

            return (freq, gain);
        }

        // --- Compute single block frequency response ---
        private (double[] freq, double[] gain) ComputeFrequencyResponse(Block block, int samplePoints = 512)
        {
            double fs = block.SampleRate;
            double[] freqs = new double[samplePoints];
            double[] gain = new double[samplePoints];

            for (int i = 0; i < samplePoints; i++)
                freqs[i] = (i / (double)samplePoints) * (fs / 2.0);

            if (block.FilterImplementation == "IIR")
            {
                for (int i = 0; i < samplePoints; i++)
                {
                    double w = 2 * Math.PI * freqs[i] / fs;
                    Complex num = new Complex(block.B0[0], 0) + new Complex(block.B1[0], 0) * Complex.Exp(-Complex.ImaginaryOne * w) + new Complex(block.B2[0], 0) * Complex.Exp(-Complex.ImaginaryOne * 2 * w);
                    Complex den = Complex.One - new Complex(block.A1[0], 0) * Complex.Exp(-Complex.ImaginaryOne * w) - new Complex(block.A2[0], 0) * Complex.Exp(-Complex.ImaginaryOne * 2 * w);
                    Complex H = num / den;
                    gain[i] = 20 * Math.Log10(H.Magnitude);
                }
            }
            else if (block.FilterImplementation == "Moving Average")
            {
                int N = block.WindowSize;
                for (int i = 0; i < samplePoints; i++)
                {
                    double w = 2 * Math.PI * freqs[i] / fs;
                    Complex H = Complex.Zero;
                    for (int k = 0; k < N; k++)
                        H += Complex.Exp(-Complex.ImaginaryOne * w * k);
                    H /= N;
                    gain[i] = 20 * Math.Log10(H.Magnitude);
                }
            }

            return (freqs, gain);
        }


        // Rounded rectangle helper
        private void DrawRoundedRectangle(Graphics g, Pen pen, Rectangle rect, int radius, Color fillColor)
        {
            var path = new System.Drawing.Drawing2D.GraphicsPath();
            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
            path.CloseFigure();

            g.FillPath(new SolidBrush(fillColor), path);
            g.DrawPath(pen, path);
        }


        private List<Block> GetBlocksForSignal(string signal)
        {
            return blocks.Where(b => b.Signal == signal).ToList();
        }



        // Draw frequency response or moving average curve on the right half
        private void DrawProfessionalResponse(Graphics g, Rectangle rect, Block block)
        {
            int margin = 5;
            Rectangle plotRect = new Rectangle(
                rect.X + rect.Width / 2 + margin, // right half of block
                rect.Y + margin,
                rect.Width / 2 - 2 * margin,
                rect.Height - 2 * margin
            );

            // --- Draw light grid for professional look ---
            using (Pen gridPen = new Pen(Color.LightGray, 1))
            {
                for (int i = 0; i <= 4; i++)
                {
                    float y = plotRect.Top + i * (plotRect.Height / 4f);
                    g.DrawLine(gridPen, plotRect.Left, y, plotRect.Right, y);

                    float x = plotRect.Left + i * (plotRect.Width / 4f);
                    g.DrawLine(gridPen, x, plotRect.Top, x, plotRect.Bottom);
                }
            }

            int nPoints = 50;
            PointF[] points = new PointF[nPoints];

            string type = block.Mode?.Trim() ?? "";

            // --- Moving Average visualization ---
            if (type.Equals("Moving Average", StringComparison.OrdinalIgnoreCase))
            {
                Random rand = new Random(block.Id.GetHashCode());
                float[] noise = new float[nPoints];
                for (int i = 0; i < nPoints; i++)
                    noise[i] = (float)(rand.NextDouble() * 10);

                int window = Math.Max(1, block.WindowSize);
                float[] smooth = new float[nPoints];

                for (int i = 0; i < nPoints; i++)
                {
                    int start = Math.Max(0, i - window + 1);
                    int count = i - start + 1;
                    float sum = 0;
                    for (int j = start; j <= i; j++) sum += noise[j];
                    smooth[i] = sum / count;
                }

                // --- Draw noisy signal ---
                for (int i = 0; i < nPoints; i++)
                {
                    float x = plotRect.X + i * (plotRect.Width / (float)(nPoints - 1));
                    float y = plotRect.Bottom - (noise[i] / 10f * plotRect.Height);
                    points[i] = new PointF(x, y);
                }
                using (Pen pen = new Pen(Color.FromArgb(120, Color.Gray), 1))
                    g.DrawLines(pen, points);

                // --- Draw smoothed signal ---
                for (int i = 0; i < nPoints; i++)
                {
                    float x = plotRect.X + i * (plotRect.Width / (float)(nPoints - 1));
                    float y = plotRect.Bottom - (smooth[i] / 10f * plotRect.Height);
                    points[i] = new PointF(x, y);
                }
                using (Pen pen = new Pen(Color.Blue, 2))
                    g.DrawLines(pen, points);
            }
            else
            {
                // --- Generic filter responses ---
                for (int i = 0; i < nPoints; i++)
                {
                    float t = i / (float)(nPoints - 1);
                    float y = plotRect.Bottom;

                    if (type.Equals("High Pass", StringComparison.OrdinalIgnoreCase))
                    {
                        // low frequencies attenuated, high frequencies passed
                        y = plotRect.Bottom - (float)Math.Pow(t, 2) * plotRect.Height;
                    }
                    else if (type.Equals("Low Pass", StringComparison.OrdinalIgnoreCase))
                    {
                        // high frequencies attenuated
                        y = plotRect.Top + (float)Math.Pow(t, 2) * plotRect.Height;
                    }
                    else if (type.Equals("Band Pass", StringComparison.OrdinalIgnoreCase))
                    {
                        // mid frequencies passed
                        y = plotRect.Top + (float)(Math.Sin(t * Math.PI) * plotRect.Height);
                    }
                    else if (type.Equals("Band Stop", StringComparison.OrdinalIgnoreCase))
                    {
                        // mid frequencies attenuated
                        y = plotRect.Bottom - (float)(Math.Sin(t * Math.PI) * plotRect.Height);
                    }
                    else
                    {
                        // default slope for unknown types
                        y = plotRect.Bottom - t * plotRect.Height;
                    }

                    float x = plotRect.X + i * (plotRect.Width / (float)(nPoints - 1));
                    points[i] = new PointF(x, y);
                }

                using (Pen pen = new Pen(Color.Blue, 2))
                    g.DrawLines(pen, points);
            }

            // --- Draw axes ---
            using (Pen axisPen = new Pen(Color.Black, 1))
            {
                g.DrawLine(axisPen, plotRect.Left, plotRect.Top, plotRect.Left, plotRect.Bottom); // Y-axis
                g.DrawLine(axisPen, plotRect.Left, plotRect.Bottom, plotRect.Right, plotRect.Bottom); // X-axis
            }
        }



        private ImageList imageListDevices;


        /*private void InitializeCharacteristicHandlers()
        {
            characteristicHandlers = new Dictionary<(string, string), Action<byte[]>>
            {
                //{ ("180D", "2A37"), HandleHeartRateNotification },  // Example: Heart Rate
                { ("180D", "2A37"), HandlePpgNotification },  // Example: Heart Rate
                //{ ("180D", "2A38"), HandleGSRNotification },  // Example: GSR
                { ("180D", "2A38"), HandleGsrNotification },  // Example: GSR
                { ("1809", "2A1C"), HandleTEMPNotification },  // Example: Temperature
                { ("180F", "2A19"), HandleBatteryLevelNotification }, // Example: Battery Level
                //{ ("0011", "00E0"), HandleIMUNotification }, // Example: Battery Level
                { ("0011", "00E0"), HandleimuNotification }, // Example: Battery Level
                { ("FE40", "FE41"), HandleDATANotification }, // Example: Battery Level
                { ("FE40", "FE42"), HandleFlagNotification }, // Example: Flag
                { ("0011", "2B47"), HandleActivityNotification }, // Example: Activity and Pedo
                { ("0011", "2B48"), HandleLocationNotification }, // Example: Activity and Pedo

                // Add more handlers here
            };
        }*/
        private void InitializeCharacteristicHandlers()
        {
            characteristicHandlers = new Dictionary<(string, string), (string, Action<byte[]>)>();

            if (selectedDeviceModel == "MoveR-Lite")
            {
                characteristicHandlers.Add(("180D", "2A37"), ("PPG", HandleHeartRateNotification));
                characteristicHandlers.Add(("180D", "2A38"), ("GSR", HandleGSRNotification));
                characteristicHandlers.Add(("1809", "2A1C"), ("Temperature", HandleTEMPNotification));
                characteristicHandlers.Add(("180F", "2A19"), ("Battery Level", HandleBatteryLevelNotification));
                characteristicHandlers.Add(("0011", "00E0"), ("IMU", HandleIMUNotification));
                characteristicHandlers.Add(("FE40", "FE41"), ("Data", HandleDATANotification));
                characteristicHandlers.Add(("FE40", "FE42"), ("Flag", HandleFlagNotification));
                characteristicHandlers.Add(("0011", "2B47"), ("Activity", HandleActivityNotification));
                characteristicHandlers.Add(("0011", "2B48"), ("Location", HandleLocationNotification));
            }
            else if (selectedDeviceModel == "MoveR-Flex")
            {
                characteristicHandlers.Add(("180D", "2A37"), ("PPG", HandlePpgNotification));
                characteristicHandlers.Add(("180D", "2A38"), ("GSR", HandleGsrNotification));
                characteristicHandlers.Add(("1809", "2A1C"), ("Temperature", HandleTEMPNotification));
                characteristicHandlers.Add(("180F", "2A19"), ("Battery Level", HandleBatteryLevelNotification));
                characteristicHandlers.Add(("0011", "00E0"), ("IMU", HandleimuNotification));
                characteristicHandlers.Add(("FE40", "FE41"), ("Data", HandleDATANotification));
                characteristicHandlers.Add(("FE40", "FE42"), ("Flag", HandleFlagNotification));
                characteristicHandlers.Add(("0011", "2B47"), ("Activity", HandleActivityNotification));
                characteristicHandlers.Add(("0011", "2B48"), ("Location", HandleLocationNotification));
            }
            else
            {
                // Default handlers or throw an exception if model is not supported
                throw new NotSupportedException($"Device model '{selectedDeviceModel}' is not supported.");
            }
        }


        private void InitializeImageList()
        {
            // Initialize ImageList and set properties
            imageListDevices = new ImageList();
            imageListDevices.ColorDepth = ColorDepth.Depth32Bit;
            imageListDevices.ImageSize = new Size(32, 32); // You can adjust the size as needed

            // Load icons from the application's directory
            string appDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string watchIconPath = Path.Combine(appDirectory, "./icon/watch.jpg");
            string phoneIconPath = Path.Combine(appDirectory, "./icon/phone.jpg");

            // Add icons to the ImageList
            imageListDevices.Images.Add("watch", Image.FromFile(watchIconPath));
            imageListDevices.Images.Add("phone", Image.FromFile(phoneIconPath));

            // Assign the ImageList to the ListView
            BLEList.SmallImageList = imageListDevices; // or LargeImageList if needed
            BLEList.View = View.SmallIcon;  // Ensure that the ListView is set to show images
        }

        private void CreateOfflinePlots()
        {
            // Clear existing plots in the container
            Plots_off.Controls.Clear();

            // Define a mapping of checkboxes to their corresponding CSV file paths
            var checkboxFileMapping = new Dictionary<CheckBox, string>
            {
                { GSR_CHECKBOX, @"GSR.csv" },
                { PPG_CHECKBOX, @"PPG.csv" },
                { ACC_CHECKBOX, @"ACC.csv" },
                { Temp_CHECKBOX, @"TEMP.csv" }
            };

            // Count the number of checked checkboxes
            int plotCount = checkboxFileMapping.Count(cb => cb.Key.Checked);
            if (plotCount == 0)
            {
                consoleForm.AppendMessage("No checkboxes selected. No plots to display.", Color.Red);
                return;
            }

            // Calculate plot height based on container size and number of plots
            int labelHeight = 25;          // reserve space for labels on top of each plot
            int spacingBetweenPlots = 5;   // vertical spacing between plots
            int totalVerticalSpacing = (plotCount - 1) * spacingBetweenPlots;
            int plotHeight = (Plots_off.ClientSize.Height - totalVerticalSpacing - labelHeight * plotCount) / plotCount;
            int yOffset = 0; // Initialize vertical offset

            // Loop through each checkbox and corresponding file
            foreach (var pair in checkboxFileMapping)
            {
                if (pair.Key.Checked) // Only process if the checkbox is checked
                {
                    // Create and configure a new PlotView
                    var plotView = new PlotView
                    {
                        // Do NOT use DockStyle.Top; control stacking manually
                        Height = plotHeight + labelHeight,  // add extra space for top labels
                        Width = Plots_off.ClientSize.Width,
                        Location = new Point(0, yOffset)
                    };

                    // Add the PlotView to the container
                    Plots_off.Controls.Add(plotView);

                    // Plot the data from the file and get plotted series info
                    var plottedSeries = PlotDataFromFile(plotView, pair.Value, pair.Key.Text);

                    // Add clickable labels on top of the plot
                    AddSeriesLabels(plotView, plottedSeries);

                    // Update vertical offset for the next plot
                    yOffset += plotHeight + labelHeight + spacingBetweenPlots;
                }
            }
        }



        private List<Block> blocks = new List<Block>();
        private Dictionary<string, Panel> blockPanels = new Dictionary<string, Panel>();

        private void CreateSampleBlocks()
        {
            blocks.Clear();

            // -------------------------
            // PPG FILTER CHAIN
            // -------------------------
            var hpBlock = new Block
            {
                Id = "B1",
                Signal = "PPG",
                Mode = "High Pass",
                FilterImplementation = "IIR",
                Method = "Butterworth",
                Order = 2,
                Priority = 3,
                SampleRate = 30, // Hz
                F1 = new double[] { 0.5, 0, 0 }, // cutoff 0.5 Hz
                F2 = new double[] { 0, 0, 0 },
                Bandwidth = new double[] { 0, 0, 0 },
                B0 = new double[] { 0.9891, 0, 0 },
                B1 = new double[] { -1.9782, 0, 0 },
                B2 = new double[] { 0.9891, 0, 0 },
                A1 = new double[] { -1.9780, 0, 0 },
                A2 = new double[] { 0.9785, 0, 0 },
                NextBlocks = new List<string> { "B2" }
            };

            var lpBlock = new Block
            {
                Id = "B2",
                Signal = "PPG",
                Mode = "Low Pass",
                FilterImplementation = "IIR",
                Method = "Butterworth",
                Order = 4,
                Priority = 2,
                SampleRate = 30,
                F1 = new double[] { 0, 0, 0 },
                F2 = new double[] { 35, 0, 0 }, // cutoff 35 Hz
                Bandwidth = new double[] { 0, 0, 0 },
                B0 = new double[] { 0.0015, 0.0015, 0 },
                B1 = new double[] { 0.0030, 0.0030, 0 },
                B2 = new double[] { 0.0015, 0.0015, 0 },
                A1 = new double[] { -1.8890, -1.7780, 0 },
                A2 = new double[] { 0.9003, 0.8000, 0 },
                NextBlocks = new List<string> { "B3" }
            };

            var maBlock = new Block
            {
                Id = "B3",
                Signal = "PPG",
                Mode = "Moving Average",
                FilterImplementation = "Moving Average",
                Method = "—",
                Priority = 1,
                WindowSize = 10,
                SampleRate = 30
            };

            blocks.Add(hpBlock);
            blocks.Add(lpBlock);
            blocks.Add(maBlock);
            
            
            // -------------------------
            // GSR FILTER CHAIN
            // -------------------------
            var gsrHpBlock = new Block
            {
                Id = "G1",
                Signal = "GSR",
                Mode = "High Pass",
                FilterImplementation = "IIR",
                Method = "Butterworth",
                Order = 2,
                Priority = 1,
                SampleRate = 50,
                F1 = new double[] { 0.05, 0, 0 },
                F2 = new double[] { 0, 0, 0 },
                Bandwidth = new double[] { 0, 0, 0 },
                B0 = new double[] { 0.995, 0, 0 },
                B1 = new double[] { -1.99, 0, 0 },
                B2 = new double[] { 0.995, 0, 0 },
                A1 = new double[] { -1.989, 0, 0 },
                A2 = new double[] { 0.989, 0, 0 },
                NextBlocks = new List<string> { "G2" }
            };

            var gsrLpBlock = new Block
            {
                Id = "G2",
                Signal = "GSR",
                Mode = "Low Pass",
                FilterImplementation = "IIR",
                Method = "Butterworth",
                Order = 2,
                Priority = 2,
                SampleRate = 30,
                F1 = new double[] { 0, 0, 0 },
                F2 = new double[] { 1.0, 0, 0 }, // cutoff 1 Hz
                Bandwidth = new double[] { 0, 0, 0 },
                B0 = new double[] { 0.0201, 0, 0 },
                B1 = new double[] { 0.0402, 0, 0 },
                B2 = new double[] { 0.0201, 0, 0 },
                A1 = new double[] { -1.5610, 0, 0 },
                A2 = new double[] { 0.6413, 0, 0 }
            };

            blocks.Add(gsrHpBlock);
            blocks.Add(gsrLpBlock);
        }


        public class ModernMenuRenderer : ToolStripProfessionalRenderer
        {
            public ModernMenuRenderer() : base(new ModernColorTable()) { }

            protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
            {
                Rectangle rect = new Rectangle(Point.Empty, e.Item.Size);

                if (e.Item.Selected)
                {
                    // Highlight on hover
                    e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(230, 240, 255)), rect);
                    e.Item.ForeColor = Color.DodgerBlue;
                }
                else
                {
                    e.Graphics.FillRectangle(new SolidBrush(Color.White), rect);
                    e.Item.ForeColor = Color.Black;
                }
            }
        }

        public class ModernColorTable : ProfessionalColorTable
        {
            public override Color MenuBorder => Color.LightGray;
            public override Color MenuItemBorder => Color.Transparent;
            public override Color MenuItemSelected => Color.FromArgb(230, 240, 255);
            public override Color ToolStripDropDownBackground => Color.White;
        }


        private PlotModel BuildPlotModelFromFile(string filePath, string yAxisTitle)
        {
            var plotModel = new PlotModel { Title = yAxisTitle };
            var dataColumns = ReadCsvDataWithColumns(filePath);

            // Add axes
            plotModel.Axes.Add(new LinearAxis { Position = AxisPosition.Bottom, Title = "Time" });
            plotModel.Axes.Add(new LinearAxis { Position = AxisPosition.Left, Title = yAxisTitle });

            var colors = GetUniqueColorPalette(yAxisTitle);
            int colorIndex = 0;

            foreach (var column in dataColumns)
            {
                var series = new LineSeries
                {
                    Title = column.Key,
                    Color = colors[colorIndex % colors.Length],
                    StrokeThickness = 2
                };
                series.Points.AddRange(column.Value);
                plotModel.Series.Add(series);
                colorIndex++;
            }

            return plotModel;
        }




        private List<DataPoint> RemoveOutliers(List<DataPoint> dataPoints)
        {
            if (dataPoints.Count < 4)
                return dataPoints; // Not enough data to filter outliers

            var values = dataPoints.Select(dp => dp.Y).OrderBy(y => y).ToList();

            int q1Index = values.Count / 4;
            int q3Index = 3 * values.Count / 4;

            double q1 = values[q1Index];
            double q3 = values[q3Index];
            double iqr = q3 - q1;

            double lowerBound = q1 - 1.5 * iqr;
            double upperBound = q3 + 1.5 * iqr;

            return dataPoints.Where(dp => dp.Y >= lowerBound && dp.Y <= upperBound).ToList();
        }


        private List<(LineSeries series, string title, OxyColor color, bool hasData)> PlotDataFromFile(
            PlotView plotView, string filePath, string yAxisTitle)
        {
            var plottedSeries = new List<(LineSeries, string, OxyColor, bool)>();

            try
            {
                var dataColumns = ReadCsvDataWithColumns(filePath);
                if (dataColumns.Count == 0)
                {
                    consoleForm.AppendMessage($"No valid data found in {filePath}.", Color.Red);
                    return plottedSeries;
                }

                // Create PlotModel with transparent background
                var plotModel = new PlotModel
                {
                    PlotAreaBackground = OxyColors.Transparent,
                    Background = OxyColors.Transparent
                };

                // X-axis (no title)
                plotModel.Axes.Add(new LinearAxis
                {
                    Position = AxisPosition.Bottom,
                    Title = "",
                    MajorGridlineStyle = LineStyle.Solid,
                    MinorGridlineStyle = LineStyle.Dot,
                    MajorGridlineColor = OxyColor.FromRgb(220, 220, 220),
                    MinorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                    FontSize = 10
                });

                // Y-axis
                plotModel.Axes.Add(new LinearAxis
                {
                    Position = AxisPosition.Left,
                    Title = yAxisTitle,
                    MajorGridlineStyle = LineStyle.Solid,
                    MinorGridlineStyle = LineStyle.Dot,
                    MajorGridlineColor = OxyColor.FromRgb(220, 220, 220),
                    MinorGridlineColor = OxyColor.FromRgb(240, 240, 240),
                    FontSize = 10
                });

                var colorPalette = GenerateProfessionalColorPalette(dataColumns.Count);
                int colorIndex = 0;

                // Detect timestamp column
                string timestampColumn = dataColumns.Keys.FirstOrDefault(k =>
                    k.Trim().Equals("timestamp", StringComparison.OrdinalIgnoreCase));
                List<double> timestamps = timestampColumn != null
                    ? dataColumns[timestampColumn].Select(dp => dp.Y).ToList()
                    : null;

                foreach (var column in dataColumns)
                {
                    if (column.Key.Equals(timestampColumn, StringComparison.OrdinalIgnoreCase))
                        continue;

                    var points = column.Value;

                    // Zero-column handling
                    if (points.Count == 0 || points.All(p => Math.Abs(p.Y) < 1e-9))
                    {
                        plottedSeries.Add((null, column.Key, OxyColors.Gray, false));
                        consoleForm.AppendMessage($"Column '{column.Key}' contains all zeros. Skipping plot.", Color.Gray);
                        continue;
                    }

                    var series = new LineSeries
                    {
                        Title = column.Key,
                        Color = colorPalette[colorIndex % colorPalette.Length],
                        StrokeThickness = 2,
                        CanTrackerInterpolatePoints = false
                    };

                    for (int i = 0; i < points.Count; i++)
                    {
                        double x = timestamps != null && i < timestamps.Count ? timestamps[i] : i / sampleRateHz;
                        series.Points.Add(new DataPoint(x, points[i].Y));
                    }

                    plottedSeries.Add((series, column.Key, series.Color, true));
                    plotModel.Series.Add(series);
                    colorIndex++;
                    consoleForm.AppendMessage($"Plotting column '{column.Key}' with {points.Count} points.", Color.Green);
                }

                plotView.Model = plotModel;
                plotView.BackColor = Color.Transparent; // make the PlotView itself transparent
                plotView.InvalidatePlot(true);
            }
            catch (Exception ex)
            {
                consoleForm.AppendMessage($"Error reading or plotting data from {filePath}: {ex.Message}", Color.Red);
            }

            return plottedSeries;
        }



        private void AddSeriesLabels(PlotView plotView, List<(LineSeries series, string title, OxyColor color, bool hasData)> plottedSeries)
        {
            // Remove previous labels
            foreach (Control c in plotView.Controls.OfType<Label>().ToList())
                plotView.Controls.Remove(c);

            int spacing = 15;
            int yOffset = 5;

            // Calculate total width to center labels
            int totalWidth = plottedSeries.Sum(item =>
            {
                using (var tempLabel = new Label { Text = item.title, AutoSize = true, Font = new Font("Segoe UI", 9, FontStyle.Bold) })
                    return tempLabel.Width + spacing;
            }) - spacing;

            int xOffset = (plotView.Width - totalWidth) / 2;

            foreach (var item in plottedSeries)
            {
                var label = new Label
                {
                    Text = item.title,
                    AutoSize = true,
                    BackColor = Color.Transparent,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    Location = new Point(xOffset, yOffset),
                    Cursor = item.hasData ? Cursors.Hand : Cursors.Default,
                    ForeColor = item.hasData ? ColorTranslator.FromHtml(item.color.ToString()) : Color.Gray
                };

                if (item.hasData && item.series != null)
                {
                    label.Click += (s, e) =>
                    {
                        item.series.IsVisible = !item.series.IsVisible;
                        plotView.InvalidatePlot(true);
                        label.ForeColor = item.series.IsVisible ? ColorTranslator.FromHtml(item.color.ToString()) : Color.Gray;
                    };
                }

                plotView.Controls.Add(label);
                xOffset += label.Width + spacing;
            }
        }




        private OxyColor[] GenerateProfessionalColorPalette(int n)
        {
            // Use soft, professional, visually distinct colors
            OxyColor[] palette = new OxyColor[]
            {
        OxyColor.FromRgb(31, 119, 180),   // blue
        OxyColor.FromRgb(255, 127, 14),   // orange
        OxyColor.FromRgb(44, 160, 44),    // green
        OxyColor.FromRgb(214, 39, 40),    // red
        OxyColor.FromRgb(148, 103, 189),  // purple
        OxyColor.FromRgb(140, 86, 75),    // brown
        OxyColor.FromRgb(227, 119, 194),  // pink
        OxyColor.FromRgb(127, 127, 127),  // gray
        OxyColor.FromRgb(188, 189, 34),   // yellow-green
        OxyColor.FromRgb(23, 190, 207)    // cyan
            };

            // Repeat colors if n > palette.Length
            OxyColor[] result = new OxyColor[n];
            for (int i = 0; i < n; i++)
                result[i] = palette[i % palette.Length];

            return result;
        }




        public void StartProgram()
        {
            // Set the start time when the program begins
            startTime = DateTime.Now;
        }


        public async Task ScanForBLEDevices()
        {
            try
            {
                // Clear the ListView before starting the scan
                BLEList.Items.Clear();
                deviceDictionary.Clear(); // Clear any previous device references

                consoleForm.AppendMessage("Starting scan for Bluetooth LE devices...", Color.Blue);

                // Get a read-only collection of nearby devices
                IReadOnlyCollection<BluetoothDevice> devices = await Bluetooth.ScanForDevicesAsync();
                
                    
                if (devices.Count == 0)
                {
                    consoleForm.AppendMessage("No devices found.", Color.Gray);
                    ShowFloatingMessage("No BLE Device Was Found!", Color.Yellow);
                    BLE_Waiting_box.Visible = false;
                }
                else
                {
                    foreach (var device in devices)
                    {
                        
                        string deviceName = !string.IsNullOrEmpty(device.Name) ? device.Name : "Unnamed device";

                        // Append to console as well
                        consoleForm.AppendMessage($"Device found: {deviceName}", Color.Green);

                        // Choose the appropriate icon based on device name
                        //string iconKey = deviceName.StartsWith("M", StringComparison.OrdinalIgnoreCase) ? "watch" : "phone";

                        // Create a new ListView item with the device name and corresponding icon
                        //ListViewItem listViewItem = new ListViewItem(deviceName, iconKey);

                        // Add the device to the dictionary for future reference
                        if (!deviceDictionary.ContainsKey(deviceName))
                        {
                            deviceDictionary.Add(deviceName, device);
                        }

                        // Add the item to the ListView
                        //BLEList.Items.Add(listViewItem);
                    }
                    RefreshDeviceList();

                    ShowFloatingMessage("BLE Search Complete", Color.Green);
                    BLE_Waiting_box.Visible = false;
                }
            }
            catch (Exception ex)
            {
                BLE_Waiting_box.Visible = false;
                ShowFloatingMessage("Unwanted Error!", Color.Red);
                consoleForm.AppendMessage($"Error scanning for BLE devices: {ex.Message}", Color.Red);
            }
        }


        private OxyColor[] GetUniqueColorPalette(string fileType)
        {
            switch (fileType)
            {
                case "GSR":
                    return new[] { OxyColors.Green, OxyColors.DarkGreen };
                case "PPG":
                    return new[] { OxyColors.Red, OxyColors.DarkRed };
                case "ACC":
                    return new[] { OxyColors.Blue, OxyColors.Green, OxyColors.Red };
                case "TEMP":
                    return new[] { OxyColors.Orange, OxyColors.DarkOrange };
                default:
                    return new[] { OxyColors.Gray }; // Default color for unknown types
            }
        }


        private Dictionary<string, List<DataPoint>> ReadCsvDataWithColumns(string filePath)
        {
            var dataColumns = new Dictionary<string, List<DataPoint>>();

            try
            {
                using (var reader = new StreamReader(filePath))
                {
                    string line;
                    string[] headers = null;

                    int rowIndex = 0;

                    while ((line = reader.ReadLine()) != null)
                    {
                        var values = line.Split(',');

                        if (rowIndex == 0)
                        {
                            // Assume the first row contains headers
                            headers = values;
                            foreach (var header in headers)
                            {
                                dataColumns[header] = new List<DataPoint>();
                            }
                        }
                        else
                        {
                            // Parse the data rows
                            double timestamp = rowIndex; // Default X-axis value if no timestamp column exists
                            if (double.TryParse(values[headers.Length - 1], out var parsedTimestamp))
                            {
                                timestamp = parsedTimestamp;
                            }

                            for (int i = 0; i < headers.Length - 1; i++)
                            {
                                if (double.TryParse(values[i], out var value))
                                {
                                    dataColumns[headers[i]].Add(new DataPoint(timestamp, value));
                                }
                            }
                        }

                        rowIndex++;
                    }
                }
            }
            catch (Exception ex)
            {
                consoleForm.AppendMessage($"Error reading CSV file: {filePath}. Exception: {ex.Message}", Color.Red);
            }

            return dataColumns;
        }


        private void CreatePlot()
        {
            // Create a PlotView control (this is where the chart will be displayed)
            var ACC_plotView = new PlotView();
            ACC_plotView.Dock = DockStyle.Fill;  // Make the plot fill the GroupBox
            var ACC_plotModel = new PlotModel { };
            ACC_plotView.Model = ACC_plotModel;

            var PPG_plotView = new PlotView();
            PPG_plotView.Dock = DockStyle.Fill;  // Make the plot fill the GroupBox
            var PPG_plotModel = new PlotModel { };
            PPG_plotView.Model = PPG_plotModel;

            var GSR_plotView = new PlotView();
            GSR_plotView.Dock = DockStyle.Fill;  // Make the plot fill the GroupBox
            var GSR_plotModel = new PlotModel { };
            GSR_plotView.Model = GSR_plotModel;

            // Add the PlotView control to Plot_Panel
            Plot_Panel_PPG.Controls.Add(PPG_plotView);
            Plot_Panel_ACC.Controls.Add(ACC_plotView);
            Plot_Panel_GSR.Controls.Add(GSR_plotView);
        }


        private List<DataPoint> ReadCsvData(string filePath)
        {
            var dataPoints = new List<DataPoint>();
            try
            {
                using (var reader = new StreamReader(filePath))
                {
                    string headerLine = reader.ReadLine(); // Read header
                    while (!reader.EndOfStream)
                    {
                        var line = reader.ReadLine();
                        var parts = line.Split(',');

                        if (parts.Length == 2 &&
                            double.TryParse(parts[0], out double value) &&
                            double.TryParse(parts[1], out double timestamp))
                        {
                            dataPoints.Add(new DataPoint(timestamp, value));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                consoleForm.AppendMessage($"Error reading CSV file: {ex.Message}", Color.Red);
            }

            return dataPoints;
        }

        private void LoadAvailablePorts()
        {
            // Get the list of available ports
            string[] ports = SerialPort.GetPortNames();
            Ports.Items.Clear(); // Clear any existing items
            Ports.Items.AddRange(ports);

            if (ports.Length > 0)
            {
                Ports.SelectedIndex = 0; // Select the first port by default
            }
            else
            {
                MessageBox.Show("No serial ports available.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void WriteHeaders()
        {
            if (csvFile != null)
            {
                switch (dataType)
                {
                    case "ACC":
                        csvFile.WriteLine("X,Y,Z,Timestamp");
                        break;
                    case "TEMP":
                        csvFile.WriteLine("TEMP_Mean,Timestamp");
                        break;
                    case "PPG":
                        csvFile.WriteLine("Green, Red, Ir, Spo2, HR, HRV, RR ,Timestamp");
                        break;
                    case "GSR":
                        csvFile.WriteLine("GSR, GSR_Mean,Timestamp");
                        break;
                }
                csvFile.Flush();
            }
        }

        private void SendCustomCommand()
        {
            if (serialPort != null && serialPort.IsOpen)
            {
                // Send the magic word
                byte[] magicWord = { 2, 1, 4, 3, 6, 5, 8, 7 };
                foreach (byte num in magicWord)
                {
                    serialPort.Write(new byte[] { num }, 0, 1); // Send each byte
                    consoleForm.AppendMessage($"Sent Magic Word: {num}", Color.Black);
                }

                // Send the marker '015'
                string markerValue = "015";
                serialPort.Write(Encoding.ASCII.GetBytes(markerValue), 0, markerValue.Length);
                consoleForm.AppendMessage($"Sent Marker: {markerValue}", Color.Black);

                // Send the request 'SUP'
                string request = "SUP";
                serialPort.Write(Encoding.ASCII.GetBytes(request), 0, request.Length);
                consoleForm.AppendMessage($"Sent Request: {request}", Color.Black);

                // Read values from PWR and CLK NumericUpDown controls
                int pwrValue = (int)PWR_CFG_Value.Value;

                // Send PWR value
                serialPort.Write(new byte[] { (byte)pwrValue }, 0, 1);
                consoleForm.AppendMessage($"Sent PWR Value: {pwrValue:X2}", Color.Black);

            }
            else
            {
                consoleForm.AppendMessage("Serial port is not open.", Color.Red);
            }
        }


        private async Task SendPrintRequestCommand()
        {
            if (serialPort != null && serialPort.IsOpen)
            {
                // Sequence of bytes to send
                byte[] sequence = { 2, 1, 4, 3, 6, 5, 8, 7 };
                foreach (byte num in sequence)
                {
                    serialPort.Write(new byte[] { num }, 0, 1); // Send each byte
                    consoleForm.AppendMessage($"Sent: {num}", Color.Black);
                }

                // Generate the marker value based on checkbox states
                string markerValue = CalculateMarker();
                serialPort.Write(Encoding.ASCII.GetBytes(markerValue), 0, markerValue.Length);
                consoleForm.AppendMessage($"Sent: {markerValue}", Color.Black);

                // Send the "REC" command
                string command = "PRT";
                serialPort.Write(Encoding.ASCII.GetBytes(command), 0, command.Length);
                consoleForm.AppendMessage($"Sent: {command}", Color.Black);
            }
            else
            {
                
                consoleForm.AppendMessage("Serial port is not open. Checking BLE connection...", Color.Black);

                // Check if BLE is connected
                if (selectedDevice != null && selectedDevice.Gatt.IsConnected)
                {
                    try
                    {
                        // Retrieve the service and characteristic
                        var services = await selectedDevice.Gatt.GetPrimaryServicesAsync();
                        var service = services.FirstOrDefault(s => s.Uuid.ToString() == "FE40");

                        if (service == null)
                        {
                            consoleForm.AppendMessage("Service 0xFE40 not found.", Color.Red);
                            return;
                        }

                        var characteristics = await service.GetCharacteristicsAsync();
                        var characteristic = characteristics.FirstOrDefault(c => c.Uuid.ToString() == "FE43");

                        if (characteristic == null)
                        {
                            consoleForm.AppendMessage("Characteristic 0xFE43 not found.", Color.Red);
                            return;
                        }


                        string marker = CalculateMarker();  // Example: "032"
                        byte markerByte = byte.Parse(marker);  // Converts "032" to byte 32

                        // Construct the value to write
                        byte[] valueToWrite = new byte[]
                        {
                        0x02, 0x01, 0x04, 0x03, 0x06, 0x05, 0x08, 0x07, // Magic Word (8 bytes)
                        markerByte,                                           // Marker (1 byte)
                        0x05                                          // Request (1 byte) for Print request
                        };

                        // Send the value via BLE
                        await characteristic.WriteValueWithoutResponseAsync(valueToWrite);
                        await SubscribeToAllServicesAsync();  // Subscribe to all services after sending the request

                        consoleForm.AppendMessage("Data successfully written to BLE characteristic.", Color.Green);


                    }
                    catch (Exception ex)
                    {
                        consoleForm.AppendMessage($"Error sending data via BLE: {ex.Message}", Color.Red);
                    }
                }
                else
                {
                    consoleForm.AppendMessage("BLE device is not connected. Please connect to a BLE device or serial port first.", Color.Red);
                    MessageBox.Show("Neither serial port nor BLE is connected. Please connect first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            
        }

        private async Task SubscribeToAllServicesAsync()
        {
            // Ensure the device is connected
            if (selectedDevice == null || !selectedDevice.Gatt.IsConnected)
            {
                consoleForm.AppendMessage("Device is not connected or selected device is unavailable.", Color.Red);
                return;
            }

            // Retrieve all primary services from the device
            var services = await selectedDevice.Gatt.GetPrimaryServicesAsync();
            foreach (var service in services)
            {
                // Retrieve the characteristics of the selected service
                var characteristics = await service.GetCharacteristicsAsync();
                foreach (var characteristic in characteristics)
                {
                    // Check if the characteristic supports notifications
                    if (characteristic.Properties.HasFlag(GattCharacteristicProperties.Notify))
                    {
                        try
                        {
                            // Subscribe to notifications for this characteristic
                            await characteristic.StartNotificationsAsync();
                            characteristic.CharacteristicValueChanged += OnValueChanged;

                            consoleForm.AppendMessage($"Subscribed to notifications for characteristic {characteristic.Uuid}.", Color.Green);
                        }
                        catch (Exception subscriptionEx)
                        {
                            consoleForm.AppendMessage($"Error subscribing to notifications for {characteristic.Uuid}: {subscriptionEx.Message}", Color.Red);
                        }
                    }
                    else if (characteristic.Properties.HasFlag(GattCharacteristicProperties.Read))
                    {
                        // Read the characteristic value (if it supports Read)
                        try
                        {
                            var value = await characteristic.ReadValueAsync();
                            var data = value.ToArray();
                            consoleForm.AppendMessage($"Characteristic {characteristic.Uuid} value: {BitConverter.ToString(data)}", Color.Green);
                        }
                        catch (Exception readEx)
                        {
                            consoleForm.AppendMessage($"Error reading value from {characteristic.Uuid}: {readEx.Message}", Color.Red);
                        }
                    }
                }
            }

            // Now that we are subscribed to notifications, we can wait for data asynchronously
            consoleForm.AppendMessage("Subscribed to all services and waiting for notifications.", Color.Green);
        }



        private async Task SendRecordingCommand()
        {
            if (serialPort != null && serialPort.IsOpen)
            {
                // Sequence of bytes to send
                byte[] sequence = { 2, 1, 4, 3, 6, 5, 8, 7 };
                foreach (byte num in sequence)
                {
                    serialPort.Write(new byte[] { num }, 0, 1); // Send each byte
                    consoleForm.AppendMessage($"Sent: {num}", Color.Black);
                }

                // Generate the marker value based on checkbox states
                string markerValue = CalculateMarker();
                serialPort.Write(Encoding.ASCII.GetBytes(markerValue), 0, markerValue.Length);
                consoleForm.AppendMessage($"Sent: {markerValue}", Color.Black);

                // Send the "REC" command
                string command = "REC";
                serialPort.Write(Encoding.ASCII.GetBytes(command), 0, command.Length);
                consoleForm.AppendMessage($"Sent: {command}", Color.Black);
            }
            else
            {
                consoleForm.AppendMessage("Serial port is not open. Checking BLE connection...", Color.Black);

                // Check if BLE is connected
                if (selectedDevice != null && selectedDevice.Gatt.IsConnected)
                {
                    try
                    {
                        // Retrieve the service and characteristic
                        var services = await selectedDevice.Gatt.GetPrimaryServicesAsync();
                        var service = services.FirstOrDefault(s => s.Uuid.ToString() == "FE40");

                        if (service == null)
                        {
                            consoleForm.AppendMessage("Service 0xFE40 not found.", Color.Red);
                            return;
                        }

                        var characteristics = await service.GetCharacteristicsAsync();
                        var characteristic = characteristics.FirstOrDefault(c => c.Uuid.ToString() == "FE43");

                        if (characteristic == null)
                        {
                            consoleForm.AppendMessage("Characteristic 0xFE43 not found.", Color.Red);
                            return;
                        }


                        string marker = CalculateMarker();  // Example: "032"
                        byte markerByte = byte.Parse(marker);  // Converts "032" to byte 32

                        // Construct the value to write
                        byte[] valueToWrite = new byte[]
                        {
                            0x02, 0x01, 0x04, 0x03, 0x06, 0x05, 0x08, 0x07, // Magic Word (8 bytes)
                            markerByte,                                           // Marker (1 byte)
                            0x03                                          // Request (1 byte) for start recording
                        };

                        // Send the value via BLE
                        await characteristic.WriteValueWithoutResponseAsync(valueToWrite);

                        consoleForm.AppendMessage("Data successfully written to BLE characteristic.", Color.Green);

                    }
                    catch (Exception ex)
                    {
                        consoleForm.AppendMessage($"Error sending data via BLE: {ex.Message}", Color.Red);
                    }
                }
                else
                {
                    consoleForm.AppendMessage("BLE device is not connected. Please connect to a BLE device or serial port first.", Color.Red);
                    MessageBox.Show("Neither serial port nor BLE is connected. Please connect first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }


        private async Task SendPedoResetCommand()
        {
            if (serialPort != null && serialPort.IsOpen)
            {
                // Sequence of bytes to send
                byte[] sequence = { 2, 1, 4, 3, 6, 5, 8, 7 };
                foreach (byte num in sequence)
                {
                    serialPort.Write(new byte[] { num }, 0, 1); // Send each byte
                    consoleForm.AppendMessage($"Sent: {num}", Color.Black);
                }

                // Send "ALL"s
                string allCommand = "ALL";
                serialPort.Write(Encoding.ASCII.GetBytes(allCommand), 0, allCommand.Length);
                consoleForm.AppendMessage($"Sent: {allCommand}", Color.Black);

                // Send the "STP" command
                string command = "PDR";  // Reset the pedometer 
                serialPort.Write(Encoding.ASCII.GetBytes(command), 0, command.Length);
                consoleForm.AppendMessage($"Sent: {command}", Color.Black);
            }
            else
            {
                consoleForm.AppendMessage("Serial port is not open. Checking BLE connection...", Color.Black);

                // Check if BLE is connected
                if (selectedDevice != null && selectedDevice.Gatt.IsConnected)
                {
                    try
                    {
                        // Retrieve the service and characteristic
                        var services = await selectedDevice.Gatt.GetPrimaryServicesAsync();
                        var service = services.FirstOrDefault(s => s.Uuid.ToString() == "FE40");

                        if (service == null)
                        {
                            consoleForm.AppendMessage("Service 0xFE40 not found.", Color.Red);
                            return;
                        }

                        var characteristics = await service.GetCharacteristicsAsync();
                        var characteristic = characteristics.FirstOrDefault(c => c.Uuid.ToString() == "FE43");

                        if (characteristic == null)
                        {
                            consoleForm.AppendMessage("Characteristic 0xFE43 not found.", Color.Red);
                            return;
                        }


                        string marker = CalculateMarker();  // Example: "032"
                        byte markerByte = byte.Parse(marker);  // Converts "032" to byte 32

                        // Construct the value to write
                        byte[] valueToWrite = new byte[]
                        {
                            0x02, 0x01, 0x04, 0x03, 0x06, 0x05, 0x08, 0x07, // Magic Word (8 bytes)
                            markerByte,                                           // Marker (1 byte)
                            0x08                                          // Request (1 byte) for Falsh clear
                        };

                        // Send the value via BLE
                        await characteristic.WriteValueWithoutResponseAsync(valueToWrite);

                        consoleForm.AppendMessage("Data successfully written to BLE characteristic.", Color.Green);


                    }
                    catch (Exception ex)
                    {
                        consoleForm.AppendMessage($"Error sending data via BLE: {ex.Message}", Color.Red);
                    }
                }
                else
                {
                    consoleForm.AppendMessage("BLE device is not connected. Please connect to a BLE device or serial port first.", Color.Red);
                    MessageBox.Show("Neither serial port nor BLE is connected. Please connect first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }


        private async Task SendRecordingStopCommand()
        {
            if (serialPort != null && serialPort.IsOpen)
            {
                // Sequence of bytes to send
                byte[] sequence = { 2, 1, 4, 3, 6, 5, 8, 7 };
                foreach (byte num in sequence)
                {
                    serialPort.Write(new byte[] { num }, 0, 1); // Send each byte
                    consoleForm.AppendMessage($"Sent: {num}", Color.Black);
                }

                // Send "ALL"s
                string allCommand = "ALL";
                serialPort.Write(Encoding.ASCII.GetBytes(allCommand), 0, allCommand.Length);
                consoleForm.AppendMessage($"Sent: {allCommand}", Color.Black);

                // Send the "STP" command
                string command = "STP";
                serialPort.Write(Encoding.ASCII.GetBytes(command), 0, command.Length);
                consoleForm.AppendMessage($"Sent: {command}", Color.Black);
            }
            else
            {
                consoleForm.AppendMessage("Serial port is not open. Checking BLE connection...", Color.Black);

                // Check if BLE is connected
                if (selectedDevice != null && selectedDevice.Gatt.IsConnected)
                {
                    try
                    {
                        // Retrieve the service and characteristic
                        var services = await selectedDevice.Gatt.GetPrimaryServicesAsync();
                        var service = services.FirstOrDefault(s => s.Uuid.ToString() == "FE40");

                        if (service == null)
                        {
                            consoleForm.AppendMessage("Service 0xFE40 not found.", Color.Red);
                            return;
                        }

                        var characteristics = await service.GetCharacteristicsAsync();
                        var characteristic = characteristics.FirstOrDefault(c => c.Uuid.ToString() == "FE43");

                        if (characteristic == null)
                        {
                            consoleForm.AppendMessage("Characteristic 0xFE43 not found.", Color.Red);
                            return;
                        }


                        string marker = CalculateMarker();  // Example: "032"
                        byte markerByte = byte.Parse(marker);  // Converts "032" to byte 32

                        // Construct the value to write
                        byte[] valueToWrite = new byte[]
                        {
                            0x02, 0x01, 0x04, 0x03, 0x06, 0x05, 0x08, 0x07, // Magic Word (8 bytes)
                            markerByte,                                           // Marker (1 byte)
                            0x04                                          // Request (1 byte) for Falsh clear
                        };

                        // Send the value via BLE
                        await characteristic.WriteValueWithoutResponseAsync(valueToWrite);

                        consoleForm.AppendMessage("Data successfully written to BLE characteristic.", Color.Green);


                    }
                    catch (Exception ex)
                    {
                        consoleForm.AppendMessage($"Error sending data via BLE: {ex.Message}", Color.Red);
                    }
                }
                else
                {
                    consoleForm.AppendMessage("BLE device is not connected. Please connect to a BLE device or serial port first.", Color.Red);
                    MessageBox.Show("Neither serial port nor BLE is connected. Please connect first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }


        private void ProcessData(string line)
        {
            switch (dataType)
            {
                case "ACC":
                    ProcessAcc(line);
                    break;
                case "TEMP":
                    ProcessTemp(line);
                    break;
                case "PPG":
                    ProcessPpg(line);
                    break;
                case "GSR":
                    ProcessGsr(line);
                    break;
            }
        }


        private void ProcessAcc(string line)
        {
            Regex xRegex = new Regex(@"X: ([\d\.\-e]+)");
            Regex yRegex = new Regex(@"Y: ([\d\.\-e]+)");
            Regex zRegex = new Regex(@"Z: ([\d\.\-e]+)");
            Regex timestampRegex = new Regex(@"Timestamp: (\d+)");

            Match xMatch = xRegex.Match(line);
            Match yMatch = yRegex.Match(line);
            Match zMatch = zRegex.Match(line);
            Match timestampMatch = timestampRegex.Match(line);

            // Store X, Y, Z, or Timestamp when a match is found
            if (xMatch.Success)
            {
                accX = xMatch.Groups[1].Value;
            }
            else if (yMatch.Success)
            {
                accY = yMatch.Groups[1].Value;
            }
            else if (zMatch.Success)
            {
                accZ = zMatch.Groups[1].Value;
            }
            else if (timestampMatch.Success)
            {
                accTimestamp = timestampMatch.Groups[1].Value;

                // Write to CSV only when all four components are present
                if (accX != null && accY != null && accZ != null && accTimestamp != null)
                {
                    csvFile.WriteLine($"{accX},{accY},{accZ},{accTimestamp}");
                    csvFile.Flush();

                    // Clear stored values after writing a complete sample
                    accX = null;
                    accY = null;
                    accZ = null;
                    accTimestamp = null;
                }
            }
        }

        private void ProcessTemp(string line)
        {
            Regex tempRegex = new Regex(@"TEMP_Mean: ([\d\.\-e]+)");
            Regex timestampRegex = new Regex(@"Timestamp: (\d+)");

            Match tempMatch = tempRegex.Match(line);
            Match timestampMatch = timestampRegex.Match(line);

            if (tempMatch.Success)
            {
                // Store the temperature value
                tempValue = tempMatch.Groups[1].Value;
            }
            else if (timestampMatch.Success)
            {
                // Store the timestamp value
                tempTimestamp = timestampMatch.Groups[1].Value;

                // Write to CSV only if both temperature and timestamp are available
                if (tempValue != null && tempTimestamp != null)
                {
                    csvFile.WriteLine($"{tempValue},{tempTimestamp}");
                    csvFile.Flush();

                    // Clear stored values after writing a complete sample
                    tempValue = null;
                    tempTimestamp = null;
                }
            }
        }


        private void ProcessPpg(string line)
        {
            Regex greenRegex = new Regex(@"G: ([\d\.\-e]+)");
            Regex timestampRegex = new Regex(@"T: (\d+)");

            Match greenMatch = greenRegex.Match(line);
            Match timestampMatch = timestampRegex.Match(line);

            if (greenMatch.Success)
            {
                // Store the green value
                greenValue = greenMatch.Groups[1].Value;
            }
            else if (timestampMatch.Success && greenValue != null)
            {
                // Write the line only if we have both green and timestamp values
                string timestampValue = timestampMatch.Groups[1].Value;
                csvFile.WriteLine($"{greenValue},{timestampValue}");
                csvFile.Flush();

                // Clear the green value after writing
                greenValue = null;
            }
        }

        private void ProcessGsr(string line)
        {
            Regex gsrRegex = new Regex(@"G: ([\d\.\-e]+)");
            Regex timestampRegex = new Regex(@"T: (\d+)");

            Match gsrMatch = gsrRegex.Match(line);
            Match timestampMatch = timestampRegex.Match(line);

            if (gsrMatch.Success)
            {
                // Store the GSR value
                gsrValue = gsrMatch.Groups[1].Value;
            }
            else if (timestampMatch.Success)
            {
                // Store the timestamp
                gsrTimestamp = timestampMatch.Groups[1].Value;

                // Write to CSV only if both GSR value and timestamp are available
                if (gsrValue != null && gsrTimestamp != null)
                {
                    //consoleForm.AppendMessage($"GSR value : {gsrValue}", Color.Red);

                    csvFile.WriteLine($"{gsrValue},{gsrTimestamp}");
                    csvFile.Flush();

                    // Clear stored values after writing a complete sample
                    gsrValue = null;
                    gsrTimestamp = null;
                }
            }
        }





        public class FloatingToast : UserControl
        {
            WinFormsTimer fadeTimer = new WinFormsTimer();
            private int opacity = 50; // initial transparency (0-255)
            private int displayDuration = 1500; // milliseconds

            public FloatingToast(string message, Color textColor)
            {
                this.Width = 300;
                this.Height = 30;
                this.BackColor = Color.FromArgb(opacity, 30, 30, 30); // more transparent
                this.ForeColor = textColor;
                this.DoubleBuffered = true;

                // Rounded corners
                this.Paint += (s, e) =>
                {
                    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                    using (var brush = new SolidBrush(this.BackColor))
                    using (var path = RoundedRect(new Rectangle(0, 0, this.Width, this.Height), 10))
                    {
                        e.Graphics.FillPath(brush, path);
                    }
                };

                Label lbl = new Label();
                lbl.Text = message;
                lbl.ForeColor = textColor;
                lbl.Font = new Font("Segoe UI", 8, FontStyle.Bold);
                lbl.Dock = DockStyle.Fill;
                lbl.TextAlign = ContentAlignment.MiddleCenter;
                lbl.BackColor = Color.Transparent;
                this.Controls.Add(lbl);

                // Timer for fade-in/out
                var fadeTimer = new WinFormsTimer();
                fadeTimer.Interval = 60;
                int ticks = 0;
                fadeTimer.Tick += (s, e) =>
                {
                    if (ticks < 10)
                    {
                        // Fade in
                        opacity += 20;
                        if (opacity > 200) opacity = 200;
                        this.BackColor = Color.FromArgb(opacity, 30, 30, 30);
                    }
                    else if (ticks > 180)
                    {
                        // Fade out
                        opacity -= 20;
                        if (opacity <= 0)
                        {
                            fadeTimer.Stop();
                            this.Dispose(); // remove toast
                        }
                        else
                        {
                            this.BackColor = Color.FromArgb(opacity, 30, 30, 30);
                        }
                    }
                    ticks++;
                };
                fadeTimer.Start();
            }

            // Helper for rounded rectangle
            private System.Drawing.Drawing2D.GraphicsPath RoundedRect(Rectangle bounds, int radius)
            {
                int diameter = radius * 2;
                var path = new System.Drawing.Drawing2D.GraphicsPath();
                path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180, 90);
                path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270, 90);
                path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
                path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90, 90);
                path.CloseFigure();
                return path;
            }
        }

        List<FloatingToast> activeToasts = new List<FloatingToast>();
        int toastMargin = 10;

        private void ShowFloatingMessage(string message, Color textColor)
        {
            FloatingToast toast = new FloatingToast(message, textColor);
            this.Controls.Add(toast);
            toast.BringToFront();

            // Position below previous toast
            int yPos = 20;
            foreach (var t in activeToasts)
            {
                yPos += t.Height + toastMargin;
            }
            toast.Location = new Point(this.Width - toast.Width - 20, yPos);

            activeToasts.Add(toast);

            // Handle removal when disposed
            toast.Disposed += (s, e) =>
            {
                activeToasts.Remove(toast);

                // Move remaining toasts up
                int y = 20;
                foreach (var t in activeToasts)
                {
                    t.Location = new Point(t.Location.X, y);
                    y += t.Height + toastMargin;
                }
            };
        }
       

        private void HandleDictionaryData(string dataType)
        {
            // Create a list to store the metadata for the given DIC type
            if (!dicMetadata.ContainsKey(dataType))
            {
                dicMetadata[dataType] = new List<string>();
            }

            // Read the metadata lines until we encounter the end magic word
            while (serialPort.BytesToRead > 0)
            {
                string line = serialPort.ReadLine().Trim();
                consoleForm.AppendMessage($"Received line: '{line}'", Color.Black);  // Debugging line to log the received data

                // End magic word handling
                if (line.Trim() == magicWordEnd.Trim())  // Compare trimmed strings to avoid hidden characters
                {
                    consoleForm.AppendMessage($"Found magic end wordddd: {magicWordEnd}", Color.Black);  // Debugging line
                    UpdateListViewWithMetadata(dataType);  // Update the ListView with the metadata
                    break;
                }

                // Process lines that start with "|", i.e., metadata entries
                if (line.StartsWith("|"))
                {
                    dicMetadata[dataType].Add(line);  // Add metadata row to dictionary
                }
            }

            // After receiving all the metadata, append the metadata to the console
            consoleForm.AppendMessage($"Received {dataType} metadata.", Color.Black);
            PrintMetadataTable(dataType);  // Print metadata table for this DIC type
            //UpdateListViewWithMetadata(dataType);  // Update the ListView with the metadata
        }




        // Method to initialize the ListView columns
        private void SetupListViewColumns()
        {
            // Set up column headers for the ListView
            Explorer_View.Columns.Add("DIC Type", 100);  // First column for DIC type
            Explorer_View.Columns.Add("Start Time", 150); // Second column for Start Time
            Explorer_View.Columns.Add("End Time", 150);   // Third column for End Time
        }
        private void SetupImageList()
        {
            // Create the ImageList
            ImageList imgList = new ImageList();

            // Use a standard file icon (you can change it to any of the system icons)
            imgList.Images.Add("FileIcon", SystemIcons.Information);  // Default icon for each item (file icon)

            // Assign the image list to the ListView
            Explorer_View.LargeImageList = imgList;
        }



        private void UpdateListViewWithAllMetadata()
        {
            if (Explorer_View.InvokeRequired)
            {
                Explorer_View.Invoke(new Action(UpdateListViewWithAllMetadata));
                return;
            }

            try
            {
                // Ensure Explorer_View is in Details view mode
                Explorer_View.View = View.Details;

                // Enable checkboxes for each row
                Explorer_View.CheckBoxes = true;

                // Clear existing items and columns
                Explorer_View.Items.Clear();
                Explorer_View.Columns.Clear();

                // Initialize column headers
                Explorer_View.Columns.Add("Data Type", 100);  // First column for the Data Type
                Explorer_View.Columns.Add("Start", 100);      // Start time
                Explorer_View.Columns.Add("End", 100);        // End time
                Explorer_View.Columns.Add("Size", 100);       // NumPages as Size

                // Adjust column width for better visibility
                Explorer_View.Columns[0].Width = 100; // Data Type column
                Explorer_View.Columns[1].Width = 80;  // Start column
                Explorer_View.Columns[2].Width = 80;  // End column
                Explorer_View.Columns[3].Width = 50;  // Size column

                // Load icons into an ImageList
                ImageList imageList = new ImageList();
                imageList.Images.Add("acc", Image.FromFile("icon\\acc.jpg"));   // ACC icon
                imageList.Images.Add("gsr", Image.FromFile("icon\\gsr.jpg"));   // GSR icon
                imageList.Images.Add("ppg", Image.FromFile("icon\\ppg.jpg"));   // PPG icon
                imageList.Images.Add("temp", Image.FromFile("icon\\temp.jpg")); // TEMP icon
                imageList.Images.Add("act", Image.FromFile("icon\\act.jpg"));   // ACT icon
                imageList.Images.Add("loc", Image.FromFile("icon\\loc.jpg"));   // LOC icon
                Explorer_View.SmallImageList = imageList;


                foreach (var kvp in dicMetadata)
                {
                    string dataType = kvp.Key;
                    var metadata = kvp.Value;

                    // Ensure correct metadata is being assigned
                    if (metadata == null || metadata.Count == 0)
                    {
                        consoleForm.AppendMessage($"No metadata found for {dataType}.", Color.Black);
                        continue;
                    }

                    // Iterate through the metadata lines and add rows
                    for (int i = 0; i < metadata.Count; i++)
                    {
                        string metadataLine = metadata[i];
                        consoleForm.AppendMessage($"Processing metadata line for {dataType}: {metadataLine}", Color.Blue);

                        // Extract data from the metadata line
                        string[] columns = metadataLine.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries);

                        if (columns.Length >= 6)
                        {
                            // Create a new ListViewItem for each entry to avoid overwriting
                            ListViewItem item = new ListViewItem(dataType);

                            // Assign the correct icon for the dataType
                            if (dataType == "DIC_ACC")
                                item.ImageKey = "acc";
                            else if (dataType == "DIC_GSR")
                                item.ImageKey = "gsr";
                            else if (dataType == "DIC_PPG")
                                item.ImageKey = "ppg";
                            else if (dataType == "DIC_TEMP")
                                item.ImageKey = "temp";
                            else if (dataType == "DIC_ACT")
                                item.ImageKey = "act";
                            else if (dataType == "DIC_LOC")
                                item.ImageKey = "loc";

                            // Add metadata values as subitems (ensure no reference issues)
                            item.SubItems.Add(columns[1].Trim()); // Start
                            item.SubItems.Add(columns[2].Trim()); // End
                            item.SubItems.Add(columns[5].Trim()); // Size (previously NumPages)

                            // Ensure unique addition per metadata type
                            Explorer_View.Items.Add((ListViewItem)item.Clone());
                        }
                        else
                        {
                            consoleForm.AppendMessage($"Skipping invalid metadata line for {dataType}: {metadataLine}", Color.Black);
                        }
                    }
                }

                // Ensure ListView refreshes after items are added
                Explorer_View.Refresh();
            }
            catch (Exception ex)
            {
                consoleForm.AppendMessage($"Error updating ListView with all metadata: {ex.Message}", Color.Red);
            }
        }



        private byte[] BuildRegisterPayload(Dictionary<string, string> registerMap, byte registerCategory, string categoryName)
        {
            List<byte> payload = new List<byte> { registerCategory };

            consoleForm?.AppendMessage($"[INFO] Building {categoryName} Register Config (Category: 0x{registerCategory:X2})", Color.DarkCyan);

            foreach (var kvp in registerMap)
            {
                string controlName = kvp.Key;
                string description = kvp.Value;

                var control = this.Controls.Find(controlName, true).FirstOrDefault();

                if (control is NumericUpDown nud)
                {
                    byte value = (byte)nud.Value;
                    payload.Add(value);
                    consoleForm?.AppendMessage($"[{description}] = 0x{value:X2}", Color.DarkCyan);
                }
                else
                {
                    consoleForm?.AppendMessage($"⚠️ Control '{controlName}' not found or not NumericUpDown.", Color.OrangeRed);
                }
            }

            consoleForm?.AppendMessage($"[DEBUG] Final {categoryName} Payload: {BitConverter.ToString(payload.ToArray()).Replace("-", " ")}", Color.Blue);

            return payload.ToArray();
        }


        private readonly Dictionary<string, string> PPG_Register_Map = new Dictionary<string, string>
            {
                { "LED1_ICTRL_Value", "LED1 Current Control" },
                { "LED2_ICTRL_Value", "LED2 Current Control" },
                { "LED3_ICTRL_Value", "LED3 Current Control" },
                { "LED4_ICTRL_Value", "LED4 Current Control" },
                { "LED5_ICTRL_Value", "LED5 Current Control" },
                { "LED6_ICTRL_Value", "LED6 Current Control" },
                { "LED7_ICTRL_Value", "LED7 Current Control" },
                { "LED8_ICTRL_Value", "LED8 Current Control" },

                { "LED_SUB1_Value", "Select the LED used in subsample 1" },
                { "LED_SUB2_Value", "Select the LED used in subsample 2" },
                { "LED_SUB3_Value", "Select the LED used in subsample 3" },
                { "LED_SUB4_Value", "Select the LED used in subsample 4" },
                { "LED_SUB5_Value", "Select the LED used in subsample 5" },
                { "LED_SUB6_Value", "Select the LED used in subsample 6" },
                { "LED_SUB7_Value", "Select the LED used in subsample 7" },
                { "LED_SUB8_Value", "Select the LED used in subsample 8" },

                { "PPG1_PDSEL1_Value", "Selects PD1 For MOD1 " },
                { "PPG1_PDSEL2_Value", "Selects PD2 For MOD1 " },
                { "PPG1_PDSEL3_Value", "Selects PD3 For MOD1 " },
                { "PPG1_PDSEL4_Value", "Selects PD4 For MOD1 " },
                { "PPG1_PDSEL5_Value", "Selects PD5 For MOD1 " },
                { "PPG1_PDSEL6_Value", "Selects PD6 For MOD1 " },
                { "PPG1_PDSEL7_Value", "Selects PD7 For MOD1 " },
                { "PPG1_PDSEL8_Value", "Selects PD8 For MOD1 " },

                { "PPG2_PDSEL1_Value", "Selects PD1 For MOD2 " },
                { "PPG2_PDSEL2_Value", "Selects PD2 For MOD2 " },
                { "PPG2_PDSEL3_Value", "Selects PD3 For MOD2 " },
                { "PPG2_PDSEL4_Value", "Selects PD4 For MOD2 " },
                { "PPG2_PDSEL5_Value", "Selects PD5 For MOD2 " },
                { "PPG2_PDSEL6_Value", "Selects PD6 For MOD2 " },
                { "PPG2_PDSEL7_Value", "Selects PD7 For MOD2 " },
                { "PPG2_PDSEL8_Value", "Selects PD8 For MOD2 " },

                { "PDSEL_CFG_Value", "Select the PDREF voltage" },

                { "PPG_FREQ_L_Value", "PPG FREQ_L" },
                { "PPG_FREQ_H_Value", "PPG FREQ_L" },
                { "PPGMOD1_CFG1_Value", "PPGMOD1 CFG1" },
                { "PPGMOD1_CFG2_Value", "PPGMOD1 CFG2" },
                { "PPGMOD1_CFG3_Value", "PPGMOD1 CFG3" },
                { "PPG_SINC_CFGA_Value", "Oversampling function of the data provided by the SINC filter" },
                { "PPG_SINC_CFGB_Value", "The delay after which data is valid for the averagecalculation" },
                { "PPG_CFG_Value", "This bit disables the FREQ registers of PPG and ECG" },
                { "PPG1_SUB_EN_Value", "Enable subsamples for Modulator1" },
                { "PPG2_SUB_EN_Value", "Enable subsamples for Modulator2" },

                //{ "LED2_ICTRL_Value", "LED2 Current Control" },
                //{ "LED3_ICTRL_Value", "LED3 Current Control" },
                //{ "PPG_FREQ_L_Value", "PPG_FREQ_L_Value" },
                //{ "PPG_FREQ_H_Value", "PPG_FREQ_H_Value" }
                // Add more registers as needed
            };
        private readonly Dictionary<string, string> Power_Register_Map = new Dictionary<string, string>
            {
                { "PWR_CFG_Value", "Power of different sequencers" },
                { "CLK_ISO_Value", "Isolation of power" },
                { "CLK_CFG_Value", "Clock of the IC" },
                { "IF_CFG_Value", "GPIO pins configs" },
                //{ "LED3_ICTRL_Value", "LED3 Current Control" },
                //{ "PPG_FREQ_L_Value", "PPG_FREQ_L_Value" },
                //{ "PPG_FREQ_H_Value", "PPG_FREQ_H_Value" }
                // Add more registers as needed
            };
        private readonly Dictionary<string, string> Control_Register_Map = new Dictionary<string, string>
            {
                //{ "LED1_ICTRL_Value", "LED1 Current Control" },
                //{ "LED2_ICTRL_Value", "LED2 Current Control" },
                //{ "LED3_ICTRL_Value", "LED3 Current Control" },
                //{ "PPG_FREQ_L_Value", "PPG_FREQ_L_Value" },
                //{ "PPG_FREQ_H_Value", "PPG_FREQ_H_Value" }
                // Add more registers as needed
            };
        private readonly Dictionary<string, string> LEDDriver_Register_Map = new Dictionary<string, string>
            {
                //{ "LED1_ICTRL_Value", "LED1 Current Control" },
                //{ "LED2_ICTRL_Value", "LED2 Current Control" },
                //{ "LED3_ICTRL_Value", "LED3 Current Control" },
                //{ "PPG_FREQ_L_Value", "PPG_FREQ_L_Value" },
                //{ "PPG_FREQ_H_Value", "PPG_FREQ_H_Value" }
                // Add more registers as needed
            };

        private byte[] BuildPPGConfigFromRegisters() => BuildRegisterPayload(PPG_Register_Map, 0x03, "PPG");
        private byte[] BuildPowerConfigFromRegisters() => BuildRegisterPayload(Power_Register_Map, 0x01, "Power");
        private byte[] BuildControlConfigFromRegisters() => BuildRegisterPayload(Control_Register_Map, 0x02, "Control");
        private byte[] BuildLEDDriverConfigFromRegisters() => BuildRegisterPayload(LEDDriver_Register_Map, 0x04, "LED Driver");


        private void UpdateListViewWithMetadata(string dataType)
        {
            if (Explorer_View.InvokeRequired)
            {
                Explorer_View.Invoke(new Action(() => UpdateListViewWithMetadata(dataType)));
                return;
            }

            try
            {
                // Ensure Explorer_View is in Details view mode
                Explorer_View.View = View.Details;

                // Enable checkboxes for each row
                Explorer_View.CheckBoxes = true;

                // Clear existing items and columns
                Explorer_View.Items.Clear();
                Explorer_View.Columns.Clear();

                // Debugging line to check if data is present for the given dataType
                consoleForm.AppendMessage($"Updating ListView with {dataType} metadata...", Color.Red);

                if (!dicMetadata.ContainsKey(dataType))
                {
                    consoleForm.AppendMessage($"No metadata found for {dataType}.", Color.Black);
                    return;
                }

                // Initialize column headers, leaving the DIC Type header empty
                Explorer_View.Columns.Add("", 100);  // First column for icon (DIC Type) - Empty header
                Explorer_View.Columns.Add("Start", 100);  // Renamed StartTime to Start
                Explorer_View.Columns.Add("End", 100);  // Renamed EndTime to End
                Explorer_View.Columns.Add("Size", 100);  // Size (previously NumPages)

                // Adjust column width for better visibility
                Explorer_View.Columns[0].Width = 50; // DIC Type column (for the icon)
                Explorer_View.Columns[1].Width = 80; // Start column
                Explorer_View.Columns[2].Width = 80; // End column
                Explorer_View.Columns[3].Width = 50; // Size column

                // Load icons into an ImageList
                ImageList imageList = new ImageList();
                imageList.Images.Add("acc", Image.FromFile("icon\\acc.jpg")); // Ensure you have the acc.png in your "icon" folder
                Explorer_View.SmallImageList = imageList;  // Assign the image list to the ListView

                // Iterate through the metadata and add rows
                var metadata = dicMetadata[dataType];
                for (int i = 1; i < metadata.Count; i++) // Start from 1 to skip the header
                {
                    string metadataLine = metadata[i];
                    string[] columns = metadataLine.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries);

                    if (columns.Length >= 6)
                    {
                        ListViewItem item;

                        // Check if the dataType is DIC_ACC and add the icon in the DIC Type column
                        if (dataType == "DIC_ACC")
                        {
                            item = new ListViewItem("", 0); // First column will be the icon for DIC Type
                        }
                        else
                        {
                            item = new ListViewItem("");  // If not DIC_ACC, no icon in the first column
                        }

                        // Add the metadata values as subitems (columns)
                        item.SubItems.Add(columns[1].Trim()); // Start
                        item.SubItems.Add(columns[2].Trim()); // End
                        item.SubItems.Add(columns[5].Trim()); // Size (previously NumPages)

                        // Add the item to the ListView
                        Explorer_View.Items.Add(item);
                    }
                    else
                    {
                        consoleForm.AppendMessage($"Skipping invalid metadata line: {metadataLine}", Color.Black);
                    }
                }

                // Ensure ListView refreshes after items are added
                Explorer_View.Refresh();
            }
            catch (Exception ex)
            {
                consoleForm.AppendMessage($"Error updating ListView: {ex.Message}", Color.Red);
            }
        }










        private void PrintMetadataTable(string dataType)
        {
            // If the dictionary contains the data type
            if (dicMetadata.ContainsKey(dataType))
            {
                // Print the metadata in a table format
                consoleForm.AppendMessage($"-------------------- {dataType} Metadata --------------------", Color.Black);
                consoleForm.AppendMessage("| ID  | StartTime  | EndTime    | StartPage | EndPage   | NumPages  |", Color.Black);
                consoleForm.AppendMessage("---------------------------------------------------------------", Color.Black);

                // Iterate through each metadata line and print it
                foreach (var metadataLine in dicMetadata[dataType])
                {
                    // Print each row of metadata
                    consoleForm.AppendMessage(metadataLine, Color.Black);
                }

                consoleForm.AppendMessage("---------------------------------------------------------------", Color.Black);
            }
        }




        private void StoreMetadata(string dataType, List<Dictionary<string, object>> metadataList)
        {
            if (metadataStore.ContainsKey(dataType))
            {
                metadataStore[dataType] = metadataList;
            }
            else
            {
                metadataStore.Add(dataType, metadataList);
            }
            consoleForm.AppendMessage($"{dataType} metadata stored successfully.", Color.Black);
        }


        private void serialPort_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            try
            {
                // Read the entire available data in the buffer
                string data = serialPort.ReadExisting();
                // Split the data into lines for processing
                string[] lines = data.Split(new[] { "\r\n", "\n" }, StringSplitOptions.RemoveEmptyEntries);
                foreach (string line in lines)
                {
                    string trimmedLine = line.Trim();

                    //if (Serial_plotter.Checked)
                    //{
                        // If Serial_plotter is checked, process data for plotting
                        DateTime unixEpoch = new DateTime(1970, 1, 1);
                        double currentTime = (DateTime.Now - unixEpoch).TotalSeconds;
                        ProcessSerialplotterData(trimmedLine, currentTime);
                        continue;
                    //}

                    // Handle magic words and data types
                    if (trimmedLine.Contains(magicWordStart))
                    {
                        recording = true;
                        consoleForm.AppendMessage("Data is downloading, please wait...", Color.Black);

                        // Read the next line to detect the data type
                        dataType = serialPort.ReadLine().Trim();
                        consoleForm.AppendMessage($"Data Type: {dataType}", Color.Black);

                        if (dataType.StartsWith("DIC_END"))
                        {
                            // Handle dictionary types (DIC_ACC, DIC_PPG, etc.)
                            UpdateListViewWithAllMetadata();
                            continue;
                        }

                        if (dataType.StartsWith("DIC_"))
                        {
                            // Handle dictionary types (DIC_ACC, DIC_PPG, etc.)
                            HandleDictionaryData(dataType);
                            continue;
                        }

                        else if (dataType == "CLR_ACK")
                        {
                            // For CLR_ACK, wait for end magic word and show popup
                            continue;
                        }
                        csvFile?.Close();

                        string baseFileName = $"{dataType}.csv";
                        string fileName = baseFileName;
                        int index = 1;

                        // Check if the file already exists, and if so, add an index
                        while (File.Exists(fileName))
                        {
                            fileName = $"{Path.GetFileNameWithoutExtension(baseFileName)}_{index}{Path.GetExtension(baseFileName)}";
                            index++;
                        }

                        // Create the StreamWriter with the unique file name
                        csvFile = new StreamWriter(fileName, false);
                        WriteHeaders();

                    }
                    else if (trimmedLine.Contains(magicWordEnd))
                    {

                        if (dataType == "CLR_ACK")
                        {
                            MessageBox.Show("The flash has been cleared", "Flash Cleared", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            Update_Explorere();
                        }
                        else if (dataType.StartsWith("DIC_"))
                        {
                            consoleForm.AppendMessage($"Completed receiving metadata for {dataType}.", Color.Red);
                            // Print the metadata table
                            PrintMetadataTable(dataType);
                            consoleForm.AppendMessage($"Updating Lisdsfsdsdfsfsfsf", Color.Blue);

                           //UpdateListViewWithMetadata(dataType);  // Update the ListView with the metadata
                        }
                        else
                        {
                            recording = false;
                            consoleForm.AppendMessage("Stopped recording.", Color.Black);
                            csvFile?.Close();
                            csvFile = null;
                        }

                    }
                    else if (recording && !dataType.StartsWith("DIC_"))
                    {
                        ProcessData(trimmedLine);
                    }
                }
            }
            catch (Exception ex)
            {
                consoleForm.AppendMessage($"Error: {ex.Message}", Color.Black);
            }
        }


        private void ResetPlot()
        {
            try
            {
                // Clear all data dictionaries
                plotDataDict.Clear();
                timeDataDict.Clear();
                seriesVisibility.Clear();

                // Optionally reset other UI elements like labels
                foreach (var label in labels.Values)
                {
                    label.Text = string.Empty;
                }

                // Clear the PlotView
                var plotView = Plot_Panel_PPG.Controls.OfType<PlotView>().FirstOrDefault();
                if (plotView != null)
                {
                    plotView.Model = new PlotModel(); // Assign an empty model to clear the plot
                    plotView.InvalidatePlot(true);    // Refresh the plot view
                }

                consoleForm.AppendMessage("Plot reset successfully.", Color.Green);
            }
            catch (Exception ex)
            {
                consoleForm.AppendMessage($"Error resetting plot: {ex.Message}", Color.Red);
            }
        }


        private void ProcessSerialplotterData(string line, double currentTime)
        {
            try
            {
                // Remove the outer braces from the line
                string trimmedLine = line.Substring(1, line.Length - 2);

                // Split the data into mode and key-value pairs
                string mode, keyValuePairs;
                var parts = trimmedLine.Split(new string[] { ":{" }, StringSplitOptions.None);

                mode = parts[0].Trim(); // Extract the mode (like 'GP', 'PPG', etc.)
                keyValuePairs = parts[1].TrimEnd('}'); // Remove the closing brace

                // Split the key-value pairs by comma
                string[] keyValueList = keyValuePairs.Split(',');

                foreach (string keyValue in keyValueList)
                {
                    // Print the key-value pair before splitting

                    // Split the key and value (e.g., "GSR_RAW(329112.000000)")
                    var pair = keyValue.Split('(');
                    if (pair.Length != 2)
                    {
                        continue;  // Skip this iteration if the pair is malformed
                    }

                    string key = pair[0].Trim(); // Extract the key (e.g., 'GSR_RAW')
                    string valueStr = pair[1].TrimEnd(')').Trim(); // Extract the value and remove the closing parenthesis

                    // Print the extracted key and value

                    try
                    {
                        // Parse the value as a float
                        double value = double.Parse(valueStr, CultureInfo.InvariantCulture);

                        // Add a new entry for this key if it's not already in the dictionary
                        if (!plotDataDict.ContainsKey(key))
                        {
                            plotDataDict[key] = new List<double>();
                            timeDataDict[key] = new List<double>();

                            // Get the next color for the data series (using the color cycle)
                            colors[key] = colorCycle.Dequeue();
                            colorCycle.Enqueue(colors[key]);  // Re-enqueue the color for future use
                        }

                        // Add the new data value to the respective lists
                        plotDataDict[key].Add(value);
                        timeDataDict[key].Add(currentTime);
                        //consoleForm.AppendMessage($"VAlue of GSR: {value}", Color.Red);

                        // Limit the data points to the latest 100 (for smooth scrolling)
                        if (plotDataDict[key].Count > 100)
                        {
                            plotDataDict[key].RemoveAt(0);
                            timeDataDict[key].RemoveAt(0);
                        }

                        // Optionally, update the UI with the latest value (e.g., on a label)
                        if (labels.ContainsKey(key))
                        {
                            labels[key].Text = $"{key}: {value:F2}";
                        }

                    }
                    catch (Exception ex)
                    {
                        consoleForm.AppendMessage($"Error parsing value for {key}: {ex.Message}", Color.Red);
                    }
                }

                // After processing, update the plot with the new data
                UpdatePlot("ACC");

            }
            catch (Exception ex)
            {

            }
        }


        private List<double> SmoothData(List<double> data, int windowSize = 5)
        {
            List<double> smoothed = new List<double>();
            for (int i = 0; i < data.Count; i++)
            {
                int start = Math.Max(0, i - windowSize / 2);
                int end = Math.Min(data.Count - 1, i + windowSize / 2);
                double sum = 0;
                int count = 0;
                for (int j = start; j <= end; j++)
                {
                    sum += data[j];
                    count++;
                }
                smoothed.Add(sum / count);
            }
            return smoothed;
        }


        private void UpdatePlot(string plotType)
        {

            if (!visualisationPaused)
            {
                PlotView plotView = null;

                if (plotType == "ACC")
                    plotView = Plot_Panel_ACC.Controls.OfType<PlotView>().FirstOrDefault();
                else if (plotType == "GSR")
                    plotView = Plot_Panel_GSR.Controls.OfType<PlotView>().FirstOrDefault();
                else if (plotType == "PPG")
                    plotView = Plot_Panel_PPG.Controls.OfType<PlotView>().FirstOrDefault();

                if (plotView == null) return;

                var plotModel = new PlotModel
                {
                    Background = OxyColor.FromRgb(245, 245, 245),
                    PlotAreaBorderColor = OxyColors.LightGray
                };

                plotModel.Legends.Add(new Legend
                {
                    LegendPosition = LegendPosition.TopCenter,
                    LegendPlacement = LegendPlacement.Outside,
                    LegendOrientation = LegendOrientation.Horizontal,
                    LegendItemAlignment = OxyPlot.HorizontalAlignment.Center
                });

                double minY = double.MaxValue;
                double maxY = double.MinValue;

                if (plotType != "ACC")
                {
                    foreach (var val in plotDataDict[plotType])
                    {
                        minY = Math.Min(minY, val);
                        maxY = Math.Max(maxY, val);
                    }
                }
                else
                {
                    string[] keys = { "AccX", "AccY", "AccZ" };
                    foreach (var key in keys)
                    {
                        foreach (var val in plotDataDict[key])
                        {
                            minY = Math.Min(minY, val);
                            maxY = Math.Max(maxY, val);
                        }
                    }
                }

                // X-axis as sample index
                var xAxis = new LinearAxis
                {
                    Position = AxisPosition.Bottom,
                    MajorGridlineStyle = LineStyle.Solid,
                    MinorGridlineStyle = LineStyle.Dot,
                    MajorGridlineColor = OxyColors.LightGray,
                    MinorGridlineColor = OxyColors.Gainsboro,
                    Angle = -60,
                    StringFormat = "0",
                    Minimum = 0
                };

                var yAxis = new LinearAxis
                {
                    Position = AxisPosition.Left,
                    MajorGridlineStyle = LineStyle.Solid,
                    MinorGridlineStyle = LineStyle.Dot,
                    MajorGridlineColor = OxyColors.LightGray,
                    MinorGridlineColor = OxyColors.Gainsboro
                };

                plotModel.Axes.Add(xAxis);
                plotModel.Axes.Add(yAxis);

                if (plotType != "ACC")
                {
                    if (!seriesVisibility.ContainsKey(plotType))
                        seriesVisibility[plotType] = true;

                    int smoothingWindow = (int)this.MA_Value.Value;

                    var dataToPlot = enableSmoothing ? SmoothData(plotDataDict[plotType], smoothingWindow) : new List<double>(plotDataDict[plotType]);

                    if (enableInterpolation && dataToPlot.Count > 1)
                        dataToPlot = Interpolate(dataToPlot, 5);

                    if (plotType == "PPG" && dataToPlot.Count > 0)
                    {
                        double minPPG = dataToPlot.Min();
                        dataToPlot = dataToPlot.Select(v => v - minPPG).ToList();
                    }

                    if (enableAutoScaleY)
                    {
                        yAxis.Minimum = (plotType == "PPG" ? 0 : minY - (maxY - minY) * 0.1);
                        yAxis.Maximum = (plotType == "PPG" ? dataToPlot.Max() * 1.1 : maxY + (maxY - minY) * 0.1);
                    }
                    else
                    {
                        yAxis.Minimum = (plotType == "PPG" ? 0 : minY);
                        yAxis.Maximum = (plotType == "PPG" ? dataToPlot.Max() : maxY);
                    }

                    var series = new LineSeries
                    {
                        Color = OxyColor.FromArgb(255, colors[plotType].R, colors[plotType].G, colors[plotType].B), // fully opaque
                        StrokeThickness = 2,
                        LineStyle = LineStyle.Solid,
                        MarkerType = enableDotPlot ? MarkerType.None : MarkerType.Circle,
                        MarkerSize = enableDotPlot ? 1 : 0,
                        MarkerFill = OxyColors.White,
                        TrackerFormatString = $"{plotType}\nIndex: {{2:0}}, Value: {{4:0.00}}",
                        IsVisible = seriesVisibility[plotType]
                    };

                    for (int i = 0; i < dataToPlot.Count; i++)
                        series.Points.Add(new DataPoint(i * (enableInterpolation ? 1.0 / 5 : 1.0), dataToPlot[i]));

                    series.MouseDown += (s, e) =>
                    {
                        series.IsVisible = !series.IsVisible;
                        seriesVisibility[plotType] = series.IsVisible;
                        plotView.InvalidatePlot(true);
                    };
                    plotModel.Series.Add(series);

                    if (enableAreaFill)
                    {
                        var areaSeries = new AreaSeries
                        {
                            Color = OxyColor.FromArgb(100, colors[plotType].R, colors[plotType].G, colors[plotType].B)
                        };
                        for (int i = 0; i < dataToPlot.Count; i++)
                        {
                            areaSeries.Points.Add(new DataPoint(i * (enableInterpolation ? 1.0 / 5 : 1.0), dataToPlot[i]));
                            areaSeries.Points2.Add(new DataPoint(i * (enableInterpolation ? 1.0 / 5 : 1.0), plotType == "PPG" ? 0 : minY));
                        }
                        plotModel.Series.Add(areaSeries);
                    }
                }
                else
                {
                    string[] keys = { "AccX", "AccY", "AccZ" };
                    foreach (var key in keys)
                    {
                        if (!seriesVisibility.ContainsKey(key))
                            seriesVisibility[key] = true;


                        int smoothingWindow = (int)this.MA_Value.Value;
                        var dataToPlot = enableSmoothing ? SmoothData(plotDataDict[key], smoothingWindow) : new List<double>(plotDataDict[key]);

                        if (enableInterpolation && dataToPlot.Count > 1)
                            dataToPlot = Interpolate(dataToPlot, 5);

                        var series = new LineSeries
                        {
                            Color = OxyColor.FromArgb(255, colors[key].R, colors[key].G, colors[key].B),
                            StrokeThickness = 2,
                            LineStyle = LineStyle.Solid,
                            MarkerType = enableDotPlot ? MarkerType.None : MarkerType.Circle,
                            MarkerSize = enableDotPlot ? 1 : 0,
                            TrackerFormatString = $"{key}\nIndex: {{2:0}}, Value: {{4:0.00}}",
                            IsVisible = seriesVisibility[key]
                        };

                        for (int i = 0; i < dataToPlot.Count; i++)
                            series.Points.Add(new DataPoint(i * (enableInterpolation ? 1.0 / 5 : 1.0), dataToPlot[i]));

                        series.MouseDown += (s, e) =>
                        {
                            series.IsVisible = !series.IsVisible;
                            seriesVisibility[key] = series.IsVisible;
                            plotView.InvalidatePlot(true);
                        };

                        plotModel.Series.Add(series);
                    }

                    yAxis.Minimum = enableAutoScaleY ? minY - (maxY - minY) * 0.1 : minY;
                    yAxis.Maximum = enableAutoScaleY ? maxY + (maxY - minY) * 0.1 : maxY;
                }

                plotView.Model = plotModel;
                plotView.InvalidatePlot(true);
            }

        }





        List<double> Interpolate(List<double> yData, int factor)
        {
            // factor = number of points to insert between each actual sample
            List<double> interpolated = new List<double>();
            for (int i = 0; i < yData.Count - 1; i++)
            {
                double start = yData[i];
                double end = yData[i + 1];
                interpolated.Add(start);
                for (int j = 1; j < factor; j++)
                {
                    double t = (double)j / factor;
                    interpolated.Add(start + t * (end - start));
                }
            }
            interpolated.Add(yData.Last());
            return interpolated;
        }


        private string CalculateMarker()
        {
            // Determine the states of the checkboxes
            bool isACTChecked = ACT_CHECKBOX.Checked;
            bool isBIOChecked = LOC_CHECKBOX.Checked;
            bool isACCChecked = ACC_CHECKBOX.Checked;
            bool isGSRChecked = GSR_CHECKBOX.Checked;
            bool isPPGChecked = PPG_CHECKBOX.Checked;
            bool isTempChecked = Temp_CHECKBOX.Checked;

            // Calculate the marker as a binary string (6 bits total)
            string markerBinary = (isACTChecked ? "1" : "0") +
                                  (isBIOChecked ? "1" : "0") +
                                  (isACCChecked ? "1" : "0") +
                                  (isGSRChecked ? "1" : "0") +
                                  (isPPGChecked ? "1" : "0") +
                                  (isTempChecked ? "1" : "0");

            // Convert the binary string to a decimal number
            int markerValue = Convert.ToInt32(markerBinary, 2);

            // Return the marker value as a 3-character string, with leading zeros if necessary
            string marker = markerValue.ToString("D3"); // Formats the number as a 3-digit string with leading zeros

            return marker;
        }


        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged_1(object sender, EventArgs e)
        {

        }

        private async void Form1_Load(object sender, EventArgs e)
        {

            menuStrip1.Renderer = new ModernMenuRenderer();
            menuStrip1.BackColor = Color.White;
            menuStrip1.Font = new Font("Segoe UI", 10, FontStyle.Regular);
            menuStrip1.ForeColor = Color.Black;

        }

        public async Task AutoCheckFirmwareUpdate(bool skipFirmwarePopup = false)
        {
            try
            {
                consoleForm.AppendMessage("🔍 Starting automatic firmware check...", Color.Green);

                // 1️⃣ Ask the device to send its manifest
                consoleForm.AppendMessage("Requesting device manifest via BLE...", Color.Blue);
                Manifest_Request(); // sends BLE 0x0D request marker

                // 2️⃣ Wait asynchronously for manifest to arrive
                string deviceManifestJson = await WaitForManifestAsync(timeoutMs: 8000);
                if (deviceManifestJson == null)
                {
                    consoleForm.AppendMessage("❌ Device manifest not received (timeout).", Color.Red);
                    return;
                }

                // Parse the device manifest JSON
                var deviceManifest = JsonConvert.DeserializeObject<Device_FirmwareManifest>(deviceManifestJson);
                consoleForm.AppendMessage($"📄 Device Manifest:\n" +
                                          $"  Model: {deviceManifest.deviceModel}\n" +
                                          $"  Version: {deviceManifest.firmwareVersion}\n" +
                                          $"  Timestamp: {deviceManifest.timestamp}", Color.DarkCyan);

                // 3️⃣ Get latest manifest from backend
                string fwApiUrl = "http://localhost:7071/api/FWAPI";
                string apiKey = GenerateApiKey(Device_Name, masterKey);

                var request = new HttpRequestMessage(HttpMethod.Get, fwApiUrl);
                request.Headers.Add("x-device-id", Device_Name);
                request.Headers.Add("x-device-model", deviceManifest.deviceModel); // ✅ Add device model header
                request.Headers.Add("x-api-key", apiKey);

                consoleForm.AppendMessage("Fetching cloud manifest from backend...", Color.Blue);
                HttpResponseMessage response = await _httpClient.SendAsync(request);
                string json = await response.Content.ReadAsStringAsync();

                if (!response.IsSuccessStatusCode)
                {
                    consoleForm.AppendMessage($"❌ Error fetching manifest: {response.StatusCode}", Color.Red);
                    return;
                }

                var cloudManifest = JsonConvert.DeserializeObject<FirmwareManifest>(json);
                LastCloudManifest = cloudManifest; // <-- store globally
                consoleForm.AppendMessage($"🌐 Cloud Manifest Version: {cloudManifest.firmwareVersion}", Color.Blue);

                // 4️⃣ Compare versions
                if (IsNewerVersion(cloudManifest.firmwareVersion, deviceManifest.firmwareVersion))
                {
                    IsFirmwareUpdateAvailable = true;
                    consoleForm.AppendMessage($"⬆️ Firmware update available! {deviceManifest.firmwareVersion} → {cloudManifest.firmwareVersion}", Color.Orange);

                    string fwUrl = cloudManifest.artifact.url;
                    consoleForm.AppendMessage($"Download URL: {fwUrl}", Color.Blue);

                    if (!skipFirmwarePopup)
                    {
                        // Only open a new Firmware window if not called from firmware window itself
                        Firmware fwPopup = new Firmware(this, selectedDevice, characteristicHandlers, fwUrl);
                        fwPopup.ShowDialog();
                    }
                    else
                    {
                        consoleForm.AppendMessage($"💡 Firmware update is available. Ready to update in this window.", Color.Orange);
                    }
                }
                else
                {
                    IsFirmwareUpdateAvailable = false;
                    consoleForm.AppendMessage($"✅ Device firmware ({deviceManifest.firmwareVersion}) is up to date.", Color.Green);
                }
            }
            catch (Exception ex)
            {
                consoleForm.AppendMessage($"❌ Exception in AutoCheckFirmwareUpdate: {ex.Message}", Color.Red);
            }
        }

        public bool IsNewerVersion(string serverVersion, string deviceVersion)
        {
            Version server = new Version(serverVersion);
            Version device = new Version(deviceVersion);
            return server > device;
        }


        private Task<string> WaitForManifestAsync(int timeoutMs = 8000)
        {
            var tcs = new TaskCompletionSource<string>();

            void OnManifestReceived(string json)
            {
                tcs.TrySetResult(json);
            }

            // Hook into your existing BLE data handler
            ManifestReceived = OnManifestReceived;

            // Timeout fallback
            Task.Delay(timeoutMs).ContinueWith(_ => tcs.TrySetResult(null));

            return tcs.Task;
        }


        private async Task CheckForFirmwareUpdate()
        {
            try
            {
                string fwApiUrl = "http://localhost:7071/api/FWAPI";

                // Generate HMAC-SHA256 API key
                string apiKey = GenerateApiKey(Device_Name, masterKey);

                var request = new HttpRequestMessage(HttpMethod.Get, fwApiUrl);
                request.Headers.Add("x-device-id", Device_Name);
                request.Headers.Add("x-api-key", apiKey);

                HttpResponseMessage response = await _httpClient.SendAsync(request);
                string json = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    var manifest = JsonConvert.DeserializeObject<FirmwareManifest>(json);

                    // Show the Manifest form
                    Manifest manifestForm = new Manifest();
                    manifestForm.DisplayFirmwareManifest(manifest);
                    manifestForm.Show();
                }
                else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                {
                    consoleForm.AppendMessage("❌ Invalid device or API key.", Color.Red);
                }
                else
                {
                    consoleForm.AppendMessage($"Error fetching manifest: {response.StatusCode}", Color.Red);
                }
            }
            catch (Exception ex)
            {
                consoleForm.AppendMessage($"Exception: {ex.Message}", Color.Red);
            }
        }

        private string GenerateApiKey(string deviceId, string masterKey)
        {
            using (var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(masterKey)))
            {
                byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(deviceId));
                return BitConverter.ToString(hash).Replace("-", "").ToLower();
            }
        }


        public class Device_FirmwareManifest
        {
            public string deviceModel { get; set; }
            public string firmwareVersion { get; set; }
            public string semver { get; set; }
            public string timestamp { get; set; }
        }


        public class FirmwareManifest
        {
            public string deviceModel { get; set; }
            public string firmwareVersion { get; set; }
            public string semver { get; set; }
            public string releaseNotes { get; set; }
            public Artifact artifact { get; set; }
            public string minAppVersion { get; set; }
            public int minBatteryPercent { get; set; }
            public bool mandatory { get; set; }
            public Rollout rollout { get; set; }
            public string timestamp { get; set; }
            public string signature { get; set; }
        }

        public class Artifact
        {
            public string url { get; set; }
            public string hash { get; set; }
            public int size { get; set; }
            public string[] deltaFrom { get; set; }
        }

        public class Rollout
        {
            public string cohort { get; set; }
            public int percent { get; set; }
            public string startDate { get; set; }
        }

        private void checkBox1_CheckedChanged_2(object sender, EventArgs e)
        {

        }

        private void BioZ_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void Connect_Click(object sender, EventArgs e)
        {

            if (serialPort != null && serialPort.IsOpen)
            {
                serialPort.Close();
                MessageBox.Show($"Disconnected from {serialPort.PortName}.", "Disconnected", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Connect.Text = "Connect";
            }
            else
            {
                try
                {
                    string selectedPort = Ports.SelectedItem.ToString();
                    serialPort = new SerialPort(selectedPort, 9600, Parity.None, 8, StopBits.One);
                    serialPort.DataReceived += serialPort_DataReceived;  // Subscribe to the DataReceived event
                    serialPort.Open();
                    MessageBox.Show($"Connected to {selectedPort} successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    Connect.Text = "Disconnect";
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Failed to connect: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }




        private void ALL_CheckedChanged(object sender, EventArgs e)
        {
            // When "All" checkbox is checked/unchecked, update others
            bool isChecked = ALL_CHECKBOX.Checked;
            GSR_CHECKBOX.Checked = isChecked;
            PPG_CHECKBOX.Checked = isChecked;
            ACC_CHECKBOX.Checked = isChecked;
            Temp_CHECKBOX.Checked = isChecked;
            ECG_CHECKBOX.Checked = isChecked;
            BioZ_CHECKBOX.Checked = isChecked;

        }




        private async Task Reset_Request()
        {
            if (serialPort != null && serialPort.IsOpen)
            {
                try
                {
                    // Define the sequence of bytes to send
                    byte[] sequence = { 2, 1, 4, 3, 6, 5, 8, 7 };

                    // Send each byte in the sequence
                    foreach (byte num in sequence)
                    {
                        serialPort.Write(new byte[] { num }, 0, 1); // Send the byte
                        consoleForm.AppendMessage($"Sent: {num}", Color.Black);
                    }

                    // Calculate the marker based on checkbox states
                    string marker = CalculateMarker();

                    // Send the marker
                    serialPort.Write(marker);
                    consoleForm.AppendMessage($"Sent: {marker}", Color.Black);

                    // Send the download command
                    serialPort.Write("RST");
                    consoleForm.AppendMessage("Sent: DWN", Color.Black);

                }
                catch (Exception ex)
                {
                    consoleForm.AppendMessage($"Error: {ex.Message}", Color.Black);
                    MessageBox.Show($"Error sending download command: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {

                consoleForm.AppendMessage("Serial port is not open. Checking BLE connection...", Color.Black);

                // Check if BLE is connected
                if (selectedDevice != null && selectedDevice.Gatt.IsConnected)
                {
                    try
                    {
                        // Retrieve the service and characteristic
                        var services = await selectedDevice.Gatt.GetPrimaryServicesAsync();
                        var service = services.FirstOrDefault(s => s.Uuid.ToString() == "FE40");

                        if (service == null)
                        {
                            consoleForm.AppendMessage("Service 0xFE40 not found.", Color.Red);
                            return;
                        }

                        var characteristics = await service.GetCharacteristicsAsync();
                        var characteristic = characteristics.FirstOrDefault(c => c.Uuid.ToString() == "FE43");

                        if (characteristic == null)
                        {
                            consoleForm.AppendMessage("Characteristic 0xFE43 not found.", Color.Red);
                            return;
                        }

                        // Construct the value to write
                        byte[] valueToWrite = new byte[]
                        {
                        0x02, 0x01, 0x04, 0x03, 0x06, 0x05, 0x08, 0x07, // Magic Word (8 bytes)
                        0x00,                                           // Marker (1 byte)
                        0x01                                          // Request (1 byte) for download request
                        };

                        // Send the value via BLE
                        await characteristic.WriteValueWithoutResponseAsync(valueToWrite);

                        consoleForm.AppendMessage("Data successfully written to BLE characteristic.", Color.Green);


                    }
                    catch (Exception ex)
                    {
                        consoleForm.AppendMessage($"Error sending data via BLE: {ex.Message}", Color.Red);
                    }
                }
                else
                {
                    consoleForm.AppendMessage("BLE device is not connected. Please connect to a BLE device or serial port first.", Color.Red);
                    MessageBox.Show("Neither serial port nor BLE is connected. Please connect first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

            }
        }


        private void button2_Click_1(object sender, EventArgs e)
        {


            Reset_Request();

         }

        private async Task Download_Request()
        {
            if (serialPort != null && serialPort.IsOpen)
            {
                try
                {
                    // Define the sequence of bytes to send
                    byte[] sequence = { 2, 1, 4, 3, 6, 5, 8, 7 };

                    // Send each byte in the sequence
                    foreach (byte num in sequence)
                    {
                        serialPort.Write(new byte[] { num }, 0, 1); // Send the byte
                        consoleForm.AppendMessage($"Sent: {num}", Color.Black);
                    }

                    // Calculate the marker based on checkbox states
                    string marker = CalculateMarker();

                    // Send the marker
                    serialPort.Write(marker);
                    consoleForm.AppendMessage($"Sent: {marker}", Color.Black);

                    // Send the download command
                    serialPort.Write("DWN");
                    consoleForm.AppendMessage("Sent: DWN", Color.Black);

                }
                catch (Exception ex)
                {
                    consoleForm.AppendMessage($"Error: {ex.Message}", Color.Black);
                    MessageBox.Show($"Error sending download command: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {

                consoleForm.AppendMessage("Serial port is not open. Checking BLE connection...", Color.Black);

                // Check if BLE is connected
                if (selectedDevice != null && selectedDevice.Gatt.IsConnected)
                {
                    try
                    {
                        // Retrieve the service and characteristic
                        var services = await selectedDevice.Gatt.GetPrimaryServicesAsync();
                        var service = services.FirstOrDefault(s => s.Uuid.ToString() == "FE40");

                        if (service == null)
                        {
                            consoleForm.AppendMessage("Service 0xFE40 not found.", Color.Red);
                            return;
                        }

                        var characteristics = await service.GetCharacteristicsAsync();
                        var characteristic = characteristics.FirstOrDefault(c => c.Uuid.ToString() == "FE43");

                        if (characteristic == null)
                        {
                            consoleForm.AppendMessage("Characteristic 0xFE43 not found.", Color.Red);
                            return;
                        }

                        string marker = CalculateMarker();  // Example: "032"
                        byte markerByte = byte.Parse(marker);  // Converts "032" to byte 32

                        // Construct the value to write
                        byte[] valueToWrite = new byte[]
                        {
                        0x02, 0x01, 0x04, 0x03, 0x06, 0x05, 0x08, 0x07, // Magic Word (8 bytes)
                        markerByte,                                           // Marker (1 byte)
                        0x06                                          // Request (1 byte) for download request
                        };

                        // Send the value via BLE
                        await characteristic.WriteValueWithoutResponseAsync(valueToWrite);

                        consoleForm.AppendMessage("Data successfully written to BLE characteristic.", Color.Green);


                    }
                    catch (Exception ex)
                    {
                        consoleForm.AppendMessage($"Error sending data via BLE: {ex.Message}", Color.Red);
                    }
                }
                else
                {
                    consoleForm.AppendMessage("BLE device is not connected. Please connect to a BLE device or serial port first.", Color.Red);
                    MessageBox.Show("Neither serial port nor BLE is connected. Please connect first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            Download_Request();
        }

        private void Start_Rec_Click(object sender, EventArgs e)
        {
            SendRecordingCommand();
        }

        private void Pedo_Reset(object sender,EventArgs e)
        {
            SendPedoResetCommand();
        }

        private void Stop_Rec_Click(object sender, EventArgs e)
        {
            SendRecordingStopCommand();
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }

        private void Plotter_Enter(object sender, EventArgs e)
        {

        }

        private void button2_Click_2(object sender, EventArgs e)
        {

        }

        private void Plot_Panel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Legends_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Print_EN_Click(object sender, EventArgs e)
        {


            //SendPrintRequestCommand();
            //CreatePlot();
            //ResetPlot();
        }

        private void Offline_Plot_But_Click(object sender, EventArgs e)
        {
            string filePath = @"PPG.CSV"; // Update with your file path
            CreateOfflinePlots();

        }

        private string GetUniqueFileName(string baseName, string extension)
        {
            int index = 0;
            string directory = AppDomain.CurrentDomain.BaseDirectory;
            string fileName;

            do
            {
                string suffix = index == 0 ? "" : $"_{index}";
                fileName = Path.Combine(directory, $"{baseName}{suffix}{extension}");
                index++;
            } while (File.Exists(fileName));

            return fileName;
        }

        private void StartRecording()
        {
            isRecording = true;

            currentFilePath = GetUniqueFileName("PPG", ".csv");
            dataWriter = new StreamWriter(currentFilePath);
            dataWriter.WriteLine("Green, Red, Ir, Spo2, HR, HRV, RR ,Timestamp");
            //dataWriter.WriteLine("Green,Timestamp");


            imuFilePath = GetUniqueFileName("ACC", ".csv");
            imuWriter = new StreamWriter(imuFilePath);
            //imuWriter.WriteLine("X,Y,Z,Timestamp,G_X,G_Y,G_Z");
            imuWriter.WriteLine("X,Y,Z,Timestamp");


            tempFilePath = GetUniqueFileName("TEMP", ".csv");
            tempWriter = new StreamWriter(tempFilePath);
            tempWriter.WriteLine("TEMP_Mean,Timestamp");

            gsrFilePath = GetUniqueFileName("GSR", ".csv");
            gsrWriter = new StreamWriter(gsrFilePath);
            gsrWriter.WriteLine("GSR, GSR_Mean,Timestamp");

        }

        private void StopRecording()
        {
            isRecording = false;

            dataWriter?.Flush();
            dataWriter?.Close();
            dataWriter = null;

            imuWriter?.Flush();
            imuWriter?.Close();
            imuWriter = null;

            tempWriter?.Flush();
            tempWriter?.Close();
            tempWriter = null;

            gsrWriter?.Flush();
            gsrWriter?.Close();
            gsrWriter = null;
        }


        public async Task Record_Recvived_Data()
        {
            try
            {
                if (!Record_Data_Live)
                {
                    // Start recording
                    StartRecording();
                    Record_Data_Live = true;

                    // Update button image to "On"
                    Record_But.Image = global::MoveR_Wearable.Properties.Resources.Rec;

                    consoleForm.AppendMessage("Live data recording started.", Color.Green);
                }
                else
                {
                    // Stop recording
                    StopRecording();
                    Record_Data_Live = false;

                    // Update button image to "Off"
                    Record_But.Image = global::MoveR_Wearable.Properties.Resources.Rec_Off;

                    consoleForm.AppendMessage("Live data recording stopped.", Color.Red);
                }
            }
            catch (Exception ex)
            {
                consoleForm.AppendMessage($"Recording error: {ex.Message}", Color.Red);
            }
        }


        private async void Record_Data(object sender, EventArgs e)
        {
            await Record_Recvived_Data();

            /*
            // Clear existing items (optional)

            BLEList.Items.Clear();

            // Create new ListViewItems and associate with images
            ListViewItem watchItem = new ListViewItem("Watch");
            watchItem.ImageIndex = imageListDevices.Images.IndexOfKey("watch"); // Associate the image

            ListViewItem phoneItem = new ListViewItem("Phone");
            phoneItem.ImageIndex = imageListDevices.Images.IndexOfKey("phone"); // Associate the image

            // Add items to the ListView
            BLEList.Items.Add(watchItem);
            BLEList.Items.Add(phoneItem);
            */
        }


        private async void Start_BLE_Scan(object sender, EventArgs e)
        {
            BLE_Waiting_box.Visible = true;
            await ScanForBLEDevices();


            /*
            // Clear existing items (optional)

            BLEList.Items.Clear();

            // Create new ListViewItems and associate with images
            ListViewItem watchItem = new ListViewItem("Watch");
            watchItem.ImageIndex = imageListDevices.Images.IndexOfKey("watch"); // Associate the image

            ListViewItem phoneItem = new ListViewItem("Phone");
            phoneItem.ImageIndex = imageListDevices.Images.IndexOfKey("phone"); // Associate the image

            // Add items to the ListView
            BLEList.Items.Add(watchItem);
            BLEList.Items.Add(phoneItem);
            */
        }

        private async void BLE_Connect(object sender, EventArgs e)
        {
            // Check if a device is already selected and connected
            if (selectedDevice != null && selectedDevice.Gatt.IsConnected)
            {
                // If the button is pressed while connected, disconnect
                DisconnectDevice(); // No 'await' needed here
                return;
            }

            // Ensure a device is selected
            if (BLEList.SelectedItems.Count == 0)
            {
                consoleForm.AppendMessage("Please select a device to connect.", Color.Red);
                return;
            }

            // Get the selected item from the ListView
            ListViewItem selectedItem = BLEList.SelectedItems[0];
            string selectedDeviceName = selectedItem.Text;

            // Retrieve the device from the dictionary
            if (deviceDictionary.ContainsKey(selectedDeviceName))
            {
                selectedDevice = deviceDictionary[selectedDeviceName];

                try
                {
                    consoleForm.AppendMessage($"Attempting to connect to {selectedDeviceName}...", Color.Yellow);

                    // Attempt to connect using ConnectAsync
                    await selectedDevice.Gatt.ConnectAsync();

                    // Check if the device is now connected
                    if (selectedDevice.Gatt.IsConnected)
                    {
                        consoleForm.AppendMessage($"{selectedDeviceName} connected successfully.", Color.Green);
                        ShowFloatingMessage($"{selectedDeviceName} connected successfully.", Color.Green);

                        BLEConnect.Text = "Disconnect"; // Change button text to 'Disconnect'

                        // Retrieve and print the RSSI value
                        var rssi = await selectedDevice.Gatt.ReadRssi();
                        if (rssi != 0)
                        {
                            consoleForm.AppendMessage($"RSSI: {rssi} dBm", Color.Cyan);
                        }
                        else
                        {
                            consoleForm.AppendMessage("RSSI: Unable to retrieve valid RSSI value.", Color.Red);
                        }

                        
                        //StartGsrPlayback();
                        //StartAccPlayback();

                        // Call the Subscribe function after connection
                        await Subscribe(selectedDevice);
                        await AutoSubscribeToDefaultCharacteristics(selectedDevice);
                        await AutoCheckFirmwareUpdate();


                        StartPpgPlayback();

                    }
                    else
                    {
                        consoleForm.AppendMessage($"Failed to connect to {selectedDeviceName}.", Color.Red);
                    }
                }
                catch (Exception ex)
                {
                    consoleForm.AppendMessage($"Error connecting to {selectedDeviceName}: {ex.Message}", Color.Red);
                }
            }
            else
            {
                consoleForm.AppendMessage($"Device {selectedDeviceName} not found in the dictionary.", Color.Red);
            }
        }


        private async Task AutoSubscribeToDefaultCharacteristics(BluetoothDevice selectedDevice)
        {
            try
            {
                if (!Form1.AutoSubscribe)
                {
                    consoleForm.AppendMessage("Global AutoSubscribe is disabled.", Color.Gray);
                    return;
                }

                if (selectedDevice == null || !selectedDevice.Gatt.IsConnected)
                {
                    consoleForm.AppendMessage("Device not connected. Cannot auto-subscribe.", Color.Red);
                    return;
                }

                var services = await selectedDevice.Gatt.GetPrimaryServicesAsync();

                foreach (var kvp in characteristicHandlers)
                {
                    var (serviceUuid, characteristicUuid) = kvp.Key;
                    var (metricName, handler) = kvp.Value;

                    // Only auto-subscribe if the setting for this metric is enabled
                    if (Form1.AutoSubSettings.TryGetValue(metricName, out var enabledCheck) && enabledCheck())
                    {
                        var service = services.FirstOrDefault(s => NormalizeUuid(s.Uuid.ToString()) == serviceUuid);
                        if (service == null)
                        {
                            consoleForm.AppendMessage($"Service {serviceUuid} for {metricName} not found.", Color.DarkRed);
                            continue;
                        }

                        var characteristics = await service.GetCharacteristicsAsync();
                        var characteristic = characteristics.FirstOrDefault(c => NormalizeUuid(c.Uuid.ToString()) == characteristicUuid);

                        if (characteristic == null)
                        {
                            consoleForm.AppendMessage($"Characteristic {characteristicUuid} for {metricName} not found.", Color.DarkRed);
                            continue;
                        }

                        if (characteristic.Properties.HasFlag(GattCharacteristicProperties.Notify))
                        {
                            await characteristic.StartNotificationsAsync();

                            // ✅ Wrap Action<byte[]> into EventHandler<GattCharacteristicValueChangedEventArgs>
                            characteristic.CharacteristicValueChanged += (sender, e) =>
                            {
                                var data = e.Value?.ToArray();
                                if (data != null)
                                {
                                    handler(data); // call your existing handler
                                }
                            };

                            consoleForm.AppendMessage($"✅ Auto-subscribed to {metricName} ({serviceUuid}:{characteristicUuid}).", Color.Green);
                        }
                        else
                        {
                            consoleForm.AppendMessage($"Characteristic {characteristicUuid} for {metricName} does not support Notify.", Color.Gray);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                consoleForm.AppendMessage($"Error during auto-subscribe: {ex.Message}", Color.Red);
            }
        }


        private void DisconnectDevice()
        {
            if (selectedDevice == null)
            {
                consoleForm.AppendMessage("No device is currently connected.", Color.Red);
                return;
            }

            string selectedDeviceName = selectedDevice.Name;
            consoleForm.AppendMessage($"Attempting to disconnect from {selectedDeviceName}...", Color.Yellow);

            try
            {
                // Check if device is connected before attempting to disconnect
                if (selectedDevice.Gatt.IsConnected)
                {
                    selectedDevice.Gatt.Disconnect();

                    // Introduce a short delay to allow the background process to complete (if needed)
                    Task.Delay(2000).Wait(); // 500 ms delay (you can adjust this if necessary)

                    // Check the connection status again after the delay
                    if (!selectedDevice.Gatt.IsConnected)
                    {
                        consoleForm.AppendMessage($"{selectedDeviceName} disconnected successfully.", Color.Green);
                        selectedDevice = null; // Clear the selected device reference
                        BLEConnect.Text = "Connect"; // Change button text back to 'Connect'
                    }
                    else
                    {
                        consoleForm.AppendMessage($"Failed to disconnect from {selectedDeviceName}.", Color.Red);
                    }
                }
                else
                {
                    consoleForm.AppendMessage("Device is already disconnected.", Color.Yellow);
                }
            }
            catch (Exception ex)
            {
                consoleForm.AppendMessage($"Error while disconnecting from {selectedDeviceName}: {ex.Message}", Color.Red);
            }
        }


        private void UpdateGSRPlot(double currentGSR)
        {
            // Assume 'currentTime' is being tracked, you can use a timestamp or timer to get the current time
            double currentTime = (DateTime.Now - startTime).TotalSeconds; // You need to implement this or pass the current time as needed

            // Process the HR value for plotting, similar to how ProcessSerialplotterData works
            string key = "GSR";  // Use 'HR' as the key for the plot data

            // If this key is not already in the dictionary, initialize it
            if (!plotDataDict.ContainsKey(key))
            {
                plotDataDict[key] = new List<double>();
                timeDataDict[key] = new List<double>();

                // Get the next color for the data series (using the color cycle)
                colors[key] = colorCycle.Dequeue();
                colorCycle.Enqueue(colors[key]);  // Re-enqueue the color for future use
            }

            // Add the new HR value to the plot data list
            plotDataDict[key].Add(currentGSR);
            timeDataDict[key].Add(currentTime);

            // Limit the data points to the latest 100 (for smooth scrolling)
            if (plotDataDict[key].Count > 100)
            {
                plotDataDict[key].RemoveAt(0);
                timeDataDict[key].RemoveAt(0);
            }

            // Optionally, update the UI with the latest HR value (e.g., on a label)
            if (labels.ContainsKey(key))
            {
                labels[key].Text = $"{key}: {currentGSR:F2}";
            }


            double sampleRate = ComputeSampleRate(key);
            // Safely update the GSR_SR label on the UI thread
            if (GSR_SR.InvokeRequired)  // Check if we're on the UI thread
            {
                // Use Invoke to update the label on the UI thread
                GSR_SR.Invoke(new Action(() =>
                {
                    GSR_SR.Text = $"GSR: {sampleRate:F0}";  // Update GSR_SR label with the sample rate value
                }));
            }
            // After processing, update the plot with the new data
            UpdatePlot("GSR");
        }

        private void UpdateTEMPPlot(double currentTEMP)
        {
            // Assume 'currentTime' is being tracked, you can use a timestamp or timer to get the current time
            double currentTime = (DateTime.Now - startTime).TotalSeconds; // You need to implement this or pass the current time as needed

            // Process the HR value for plotting, similar to how ProcessSerialplotterData works
            string key = "TEMP";  // Use 'HR' as the key for the plot data

            // If this key is not already in the dictionary, initialize it
            if (!plotDataDict.ContainsKey(key))
            {
                plotDataDict[key] = new List<double>();
                timeDataDict[key] = new List<double>();

                // Get the next color for the data series (using the color cycle)
                colors[key] = colorCycle.Dequeue();
                colorCycle.Enqueue(colors[key]);  // Re-enqueue the color for future use
            }

            // Add the new HR value to the plot data list
            plotDataDict[key].Add(currentTEMP);
            timeDataDict[key].Add(currentTime);

            // Limit the data points to the latest 100 (for smooth scrolling)
            if (plotDataDict[key].Count > 100)
            {
                plotDataDict[key].RemoveAt(0);
                timeDataDict[key].RemoveAt(0);
            }

            // Optionally, update the UI with the latest HR value (e.g., on a label)
            if (labels.ContainsKey(key))
            {
                labels[key].Text = $"{key}: {currentTEMP:F2}";
            }


            double sampleRate = ComputeSampleRate(key);
            // Safely update the GSR_SR label on the UI thread
            if (TEMP_SR.InvokeRequired)  // Check if we're on the UI thread
            {
                // Use Invoke to update the label on the UI thread
                TEMP_SR.Invoke(new Action(() =>
                {
                    TEMP_SR.Text = $"TEMP: {sampleRate:F0}";  // Update GSR_SR label with the sample rate value
                }));
            }



            // After processing, update the plot with the new data
            //UpdatePlot();
        }


        private void UpdateHRPlot(double currentHR)
        {
            // Assume 'currentTime' is being tracked, you can use a timestamp or timer to get the current time
            double currentTime = (DateTime.Now - startTime).TotalSeconds; // You need to implement this or pass the current time as needed

            // Process the HR value for plotting, similar to how ProcessSerialplotterData works
            string key = "PPG";  // Use 'HR' as the key for the plot data

            // If this key is not already in the dictionary, initialize it
            if (!plotDataDict.ContainsKey(key))
            {
                plotDataDict[key] = new List<double>();
                timeDataDict[key] = new List<double>();

                // Get the next color for the data series (using the color cycle)
                colors[key] = colorCycle.Dequeue();
                colorCycle.Enqueue(colors[key]);  // Re-enqueue the color for future use
            }

            // Add the new HR value to the plot data list
            plotDataDict[key].Add(currentHR);
            timeDataDict[key].Add(currentTime);

            // Limit the data points to the latest 100 (for smooth scrolling)
            if (plotDataDict[key].Count > 100)
            {
                plotDataDict[key].RemoveAt(0);
                timeDataDict[key].RemoveAt(0);
            }

            // Optionally, update the UI with the latest HR value (e.g., on a label)
            if (labels.ContainsKey(key))
            {
                labels[key].Text = $"{key}: {currentHR:F2}";
            }


            double sampleRate = ComputeSampleRate(key);
            // Safely update the GSR_SR label on the UI thread
            if (PPG_SR.InvokeRequired)  // Check if we're on the UI thread
            {
                // Use Invoke to update the label on the UI thread
                PPG_SR.Invoke(new Action(() =>
                {
                    PPG_SR.Text = $"PPG: {sampleRate:F0}";  // Update GSR_SR label with the sample rate value
                }));
            }
            //consoleForm.AppendMessage($"Sample rate: {sampleRate}", Color.Green);


            // After processing, update the plot with the new data
            UpdatePlot("PPG");
        }




        private void OnValueChanged(object sender, GattCharacteristicValueChangedEventArgs args)
        {


            var characteristic = sender as GattCharacteristic;
            if (characteristic == null) return;

            var newValue = args.Value;
            if (newValue == null || newValue.Length == 0)
            {
                consoleForm.AppendMessage("Received empty or null characteristic value.", Color.Red);
                return;
            }

            string serviceUuid = characteristic.Service.Uuid.ToString();
            string characteristicUuid = characteristic.Uuid.ToString();

            if (characteristicHandlers.TryGetValue((serviceUuid, characteristicUuid), out var entry))
            {
                var (charName, action) = entry;
                action(newValue.ToArray());

                // --- Highlight characteristic in BLE_Analyser ---
                if (bleAnalyserForm != null && !bleAnalyserForm.IsDisposed)
                {
                    bleAnalyserForm.HighlightCharacteristicInListView(characteristicUuid);
                }
            }
            else
            {
                consoleForm.AppendMessage($"No handler found for Service: {serviceUuid}, Characteristic: {characteristicUuid}", Color.Red);
            }
        }




        private void StartAccPlayback()
        {
            accPlaybackCts = new CancellationTokenSource();
            accPlaybackTask = Task.Run(async () =>
            {
                AccSample prevSample = null;

                while (!accPlaybackCts.IsCancellationRequested)
                {
                    AccSample sample = null;

                    lock (accSampleBuffer)
                    {
                        if (accSampleBuffer.Count > 0)
                        {
                            sample = accSampleBuffer[0];
                            accSampleBuffer.RemoveAt(0);
                        }
                    }

                    if (sample != null)
                    {
                        if (prevSample != null)
                        {

                            int delayMs = (int)(1000.0 / latestImuSampleRate);

                            if (delayMs < 1) delayMs = 1;
                            if (delayMs > 1000) delayMs = 1000;

                            await Task.Delay(delayMs - 6);

                            /*int delay = (int)(sample.Timestamp - prevSample.Timestamp);

                            var stopwatch = new Stopwatch();
                            stopwatch.Start();

                            if (delay > 0 && delay < 2000)
                                await Task.Delay(delay - 8);
                            else
                                await Task.Delay(10);

                            stopwatch.Stop();
                            int actualDelay = (int)stopwatch.ElapsedMilliseconds;

                            AppendToConsole(
                                $"Requested delay: {(delay > 0 && delay < 2000 ? delay - 5 : 10)} ms, Actual delay: {actualDelay} ms",
                                DrawingColor.Gray
                            );*/

                        }

                        PlotAccSample(sample);
                        prevSample = sample;
                    }
                    else
                    {
                        await Task.Delay(5); // nothing in buffer
                    }
                }
            }, accPlaybackCts.Token);
        }



        private void PlotAccSample(AccSample sample)
        {
            if (!accPlotInitialized)
            {
                accFirstTimestamp = sample.Timestamp;
                accPlotInitialized = true;
            }

            double relativeTimeSec = (sample.Timestamp - accFirstTimestamp) / 1000.0;

            accTimestamps.Add(relativeTimeSec);
            accXValues.Add(sample.X);
            accYValues.Add(sample.Y);
            accZValues.Add(sample.Z);

            // Keep only the last 100 samples
            if (accXValues.Count > 100)
            {
                accXValues.RemoveAt(0);
                accYValues.RemoveAt(0);
                accZValues.RemoveAt(0);
                accTimestamps.RemoveAt(0);
            }

            // Get the PlotView from your panel
            PlotView plotView = Plot_Panel_ACC.Controls.OfType<PlotView>().FirstOrDefault();
            if (plotView == null)
                return;

            var model = new PlotModel { };

            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Bottom,
            });

            model.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "Acceleration",
                Minimum = Math.Min(accXValues.Min(), Math.Min(accYValues.Min(), accZValues.Min())) - 0.2,
                Maximum = Math.Max(accXValues.Max(), Math.Max(accYValues.Max(), accZValues.Max())) + 0.2
            });

            var seriesX = new LineSeries { Title = "X", Color = OxyColors.Red };
            var seriesY = new LineSeries { Title = "Y", Color = OxyColors.Green };
            var seriesZ = new LineSeries { Title = "Z", Color = OxyColors.Blue };

            for (int i = 0; i < accTimestamps.Count; i++)
            {
                seriesX.Points.Add(new DataPoint(accTimestamps[i], accXValues[i]));
                seriesY.Points.Add(new DataPoint(accTimestamps[i], accYValues[i]));
                seriesZ.Points.Add(new DataPoint(accTimestamps[i], accZValues[i]));
            }

            model.Series.Add(seriesX);
            model.Series.Add(seriesY);
            model.Series.Add(seriesZ);

            plotView.Model = model;
            plotView.InvalidatePlot(true);
        }

        private void HandleimuNotification(byte[] data)
        {
            const int sampleSize = 18; // ACC_Data_Saving: 4 + 4 + 4 + 4 + 2 bytes
            int maxSamples = data.Length / sampleSize;
            int validSamples = 0;

            // --- 1️⃣ Detect valid samples (stop at first empty one) ---
            for (int i = 0; i < maxSamples; i++)
            {
                int offset = i * sampleSize;
                bool isEmpty = true;

                for (int b = 0; b < sampleSize; b++)
                {
                    if (data[offset + b] != 0)
                    {
                        isEmpty = false;
                        break;
                    }
                }

                if (isEmpty)
                    break;
                else
                    validSamples++;
            }

            if (validSamples == 0)
            {
                consoleForm.AppendMessage("No valid ACC data in packet.", Color.Red);
                return;
            }

            // --- 2️⃣ Sample rate calculation ---
            ACCmtuPacketCount++;
            long elapsedMs = accStopwatch.ElapsedMilliseconds;
            long intervalSinceLastUpdate = elapsedMs - lastAccSampleRateUpdate;

            if (intervalSinceLastUpdate >= sampleRateUpdateIntervalMs)
            {
                double elapsedSeconds = intervalSinceLastUpdate / 1000.0;
                double sampleRate = (ACCmtuPacketCount * validSamples) / elapsedSeconds;
                latestAccSampleRate = sampleRate;

                lastAccSampleRateUpdate = elapsedMs;
                ACCmtuPacketCount = 0;

                if (ACC_SR.InvokeRequired)
                {
                    ACC_SR.Invoke(new Action(() =>
                    {
                        ACC_SR.Text = $"ACC: {sampleRate:F0}/s";
                    }));
                }
                else
                {
                    ACC_SR.Text = $"ACC: {sampleRate:F0}/s";
                }
            }

            // --- 3️⃣ Parse and push samples into accBuffer ---
            for (int i = 0; i < validSamples; i++)
            {
                int offset = i * sampleSize;

                float ax = BitConverter.ToSingle(data, offset);
                float ay = BitConverter.ToSingle(data, offset + 4);
                float az = BitConverter.ToSingle(data, offset + 8);
                float timestamp = BitConverter.ToUInt32(data, offset + 12);
                ushort sampleCount = BitConverter.ToUInt16(data, offset + 16);

                // Add directly to the shared buffer
                accBuffer.Add((ax, ay, az, timestamp, sampleCount));

                // Optional: maintain a fixed-size rolling buffer
                if (accBuffer.Count > 200)
                {
                    accBuffer.RemoveRange(0, accBuffer.Count - 200);
                }

                // --- 4️⃣ Optional CSV logging ---
                if (isRecording && imuWriter != null)
                {
                    double utcSeconds = (DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds;
                    string row = $"{ax:F6},{ay:F6},{az:F6},{timestamp:F4}";
                    imuWriter.WriteLine(row);
                }

                // --- 5️⃣ Update UI/Plot ---
                UpdateIMUPlot(ax, ay, az, ax, ay, az);
            }
        }



        private void HandleIMUNotification(byte[] data)
        {
            // Check for valid data length (12 bytes for accelerometer and gyroscope data)
            if (data.Length < 12)
            {
                consoleForm.AppendMessage("Invalid IMU data length.", Color.Red);
                return;
            }

            // Helper function to convert two bytes to int16
            int Int16FromBytes(byte low, byte high)
            {
                return (short)((high << 8) | low); // Combine high and low bytes
            }

            // Print the received byte array (first 12 bytes for accelerometer and gyroscope)
            string receivedBytesHex = BitConverter.ToString(data.Take(12).ToArray()); // Converts first 12 bytes to hex string
            //consoleForm.AppendMessage($"Received bytes array (in hex) for ACC and GYRO: {receivedBytesHex}", Color.Gray);

            // Reconstruct accelerometer values (ax, ay, az) from 2-byte pairs
            float ax = Int16FromBytes(data[0], data[1]) / 8192.0f;  // Accelerometer X-axis
            float ay = Int16FromBytes(data[2], data[3]) / 8192.0f;  // Accelerometer Y-axis
            float az = Int16FromBytes(data[4], data[5]) / 8192.0f;  // Accelerometer Z-axis

            // Reconstruct gyroscope values (gx, gy, gz) from 2-byte pairs
            float gx = Int16FromBytes(data[6], data[7]) / 32768f;  // Gyroscope X-axis
            float gy = Int16FromBytes(data[8], data[9]) / 32768f;  // Gyroscope Y-axis
            float gz = Int16FromBytes(data[10], data[11]) / 32768f; // Gyroscope Z-axis

            
            if (isRecording && imuWriter != null)
            {
                double utcSeconds = (DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds;
                string row = $"{ax:F4},{ay:F4},{az:F4},{utcSeconds:F3},{gx:F4},{gy:F4},{gz:F4}";
                imuWriter.WriteLine(row);
            }
            
            // Print the reconstructed accelerometer and gyroscope values
            //consoleForm.AppendMessage("Reconstructed values:", Color.Green);
            //($"Accelerometer: X={ax:F4}, Y={ay:F4}, Z={az:F4}", DrawingColor.Cyan);
            //consoleForm.AppendMessage($"Gyroscope: X={gx:F4}, Y={gy:F4}, Z={gz:F4}", Color.Cyan);

            // Optionally, update the plot or UI with the reconstructed values
            UpdateIMUPlot(ax, ay, az, gx, gy, gz);
        }


        private void UpdateIMUPlot(double accX, double accY, double accZ, double gyX, double gyY, double gyZ)
        {
            // Assume 'currentTime' is being tracked
            double currentTime = (DateTime.Now - startTime).TotalSeconds;

            // Define keys for the accelerometer axes
            string[] keys = { "AccX", "AccY", "AccZ" };
            double[] values = { accX, accY, accZ };

            for (int i = 0; i < keys.Length; i++)
            {
                string key = keys[i];
                double value = values[i];

                // If this key is not already in the dictionary, initialize it
                if (!plotDataDict.ContainsKey(key))
                {
                    plotDataDict[key] = new List<double>();
                    timeDataDict[key] = new List<double>();

                    // Get the next color for the data series (using the color cycle)
                    colors[key] = colorCycle.Dequeue();
                    colorCycle.Enqueue(colors[key]); // Re-enqueue the color for future use
                }

                // Add the new accelerometer value to the plot data list
                plotDataDict[key].Add(value);
                timeDataDict[key].Add(currentTime);

                // Limit the data points to the latest 100 (for smooth scrolling)
                if (plotDataDict[key].Count > 100)
                {
                    plotDataDict[key].RemoveAt(0);
                    timeDataDict[key].RemoveAt(0);
                }

                // Optionally, update the UI with the latest accelerometer value (e.g., on a label)
                if (labels.ContainsKey(key))
                {
                    labels[key].Text = $"{key}: {value:F2}";
                }
            }


            double sampleRate = ComputeSampleRate("AccX");
            // Safely update the GSR_SR label on the UI thread
            if (ACC_SR.InvokeRequired)  // Check if we're on the UI thread
            {
                // Use Invoke to update the label on the UI thread
                ACC_SR.Invoke(new Action(() =>
                {
                    ACC_SR.Text = $"ACC: {sampleRate:F0}";  // Update GSR_SR label with the sample rate value
                }));
            }

            // After processing, update the plot with the new data
            UpdatePlot("ACC");
        }


        // Helper function to find the index of the first occurrence of a byte sequence (magic word)
        private int IndexOf(byte[] source, byte[] target)
        {
            if (source == null || target == null || source.Length < target.Length)
            {
                return -1;  // Magic word not found
            }

            for (int i = 0; i <= source.Length - target.Length; i++)
            {
                bool found = true;

                // Check if the magic word matches at the current position
                for (int j = 0; j < target.Length; j++)
                {
                    if (source[i + j] != target[j])
                    {
                        found = false;
                        break;
                    }
                }

                if (found)
                {
                    return i;  // Return the index of the first byte of the magic word
                }
            }

            return -1;  // Magic word not found
        }

        private double ComputeSampleRate(string key)
        {
            // Ensure we have at least two time values to compute sample rate
            if (timeDataDict[key].Count < 2)
            {
                return 0;  // Not enough data points to compute sample rate
            }

            // Define the range of samples to consider (last 100 samples or fewer)
            int sampleCount = Math.Min(timeDataDict[key].Count, 100);
            double totalInterval = 0;

            // Calculate the total time interval for the last 'sampleCount' samples
            for (int i = timeDataDict[key].Count - sampleCount; i < timeDataDict[key].Count - 1; i++)
            {
                double latestTime = timeDataDict[key][i + 1];
                double previousTime = timeDataDict[key][i];

                totalInterval += (latestTime - previousTime);
            }

            // Calculate the mean sample rate (average time interval)
            double meanInterval = totalInterval / (sampleCount - 1);  // sampleCount - 1 because it's the number of intervals

            // Return the mean sample rate
            return meanInterval > 0 ? 1 / meanInterval : 0;  // Return the mean sample rate (1 / time interval)
        }



        private void HandleLocationNotification(byte[] data)
        {
            if (data.Length < 8)
            {
                consoleForm.AppendMessage("Received activity data is too short to contain GPS values.", Color.Red);
                return;
            }

            float latitude = BitConverter.ToSingle(data, 0);
            float longitude = BitConverter.ToSingle(data, 4);

            consoleForm.AppendMessage($"[{DateTime.Now:HH:mm:ss}] latitude: {latitude}, longitude: {longitude}", Color.Blue);

            if (latitude != 999 && longitude != 999)
            {
                 // Use Invoke to access UI components safely
                this.Invoke((MethodInvoker)delegate
                {
                    if (mapForm == null || mapForm.IsDisposed)
                    {
                        mapForm = new Map();
                        mapForm.Show();
                    }

                    // Delay to ensure the page finishes loading before updating location
                    Task.Delay(1000).ContinueWith(_ =>
                    {
                        mapForm?.UpdateMapLocation(latitude, longitude); // Edinburgh test coordinates
                    }, TaskScheduler.FromCurrentSynchronizationContext());
                });
            }
        }




        private void HandleActivityNotification(byte[] data)
        {
            if (data.Length < 4)
            {
                consoleForm.AppendMessage("Received activity data is too short to contain step and activity values.", Color.Red);
                return;
            }

            // Read step (int16) from bytes 0 and 1 (little-endian)
            short step = BitConverter.ToInt16(data, 0);

            // Read activity (int16) from bytes 2 and 3 (little-endian)
            short activity = BitConverter.ToInt16(data, 2);

            // Check if Invoke is required (to ensure we're on the UI thread)
            if (Step_Value.InvokeRequired)
            {
                // Use Invoke to update the label text on the UI thread
                Step_Value.Invoke(new Action(() =>
                {
                    Step_Value.Text = $"{step:F1}";  // Directly set the text of the Temp_Value label
                }));
            }

            if (Activity_Value.InvokeRequired)
            {
                // Use Invoke to update the label text on the UI thread
                Activity_Value.Invoke(new Action(() =>
                {
                    Activity_Value.Text = $"{activity:F1}";  // Directly set the text of the Temp_Value label
                }));
            }
            
            // Print to console
            //consoleForm.AppendMessage($"Step: {step}, Activity: {activity}", Color.Blue);
        }

        private void HandleFlagNotification(byte[] data)
        {
            if (data.Length < 4)
            {
                consoleForm.AppendMessage("Received data is too short to contain a 32-bit value.", Color.Red);
                return;
            }


            // Print the received byte array (first 4 bytes) in hexadecimal format
            string receivedBytesHex = BitConverter.ToString(data.Take(4).ToArray()); // Converts first 4 bytes to hex string
            //consoleForm.AppendMessage($"Received bytes array (in hex) for Time: {receivedBytesHex}", Color.Gray);


            // Extract the uint32 timestamp (seconds since 01/01/2025)
            uint secondsSince2025 = BitConverter.ToUInt32(data, 0);



            // Base time: Jan 1, 2025 at 00:00:00 UTC
            DateTime baseTime = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Local);

            // Adjust to your system's local time
            DateTime actualTime = baseTime.AddSeconds(secondsSince2025).ToLocalTime();

            // Round the DateTime to the nearest second (ignoring milliseconds)
            DateTime roundedActualTime = actualTime.AddMilliseconds(-actualTime.Millisecond);


            lastReceivedTime = roundedActualTime;

            // Safely update the label on the UI thread
            if (Time.InvokeRequired)
            {
                // Use Invoke to update the label on the UI thread
                Time.Invoke(new Action(() =>
                {
                    Time.Text = roundedActualTime.ToString("dd/MM/yyyy HH:mm:ss");  // Update the label
                }));
                //consoleForm.AppendMessage($"Reconstructed values:", Color.Green);
                //consoleForm.AppendMessage($"T Value: {secondsSince2025}", Color.Cyan);
                //consoleForm.AppendMessage($"Time: {Time.Text}", Color.Cyan);
            }
            else
            {
                // If already on the UI thread, update the label directly
                Time.Text = roundedActualTime.ToString("dd/MM/yyyy HH:mm:ss");




            }
        }

        private void HandleDATANotification(byte[] data)
        {
            //consoleForm.AppendMessage($"Received data length: {data.Length}", Color.Cyan);
            dataQueue.Enqueue(data); // Add data to the queue
            if (!isProcessingQueue)
            {
                isProcessingQueue = true;
                Task.Run(ProcessQueue); // Start processing in the background
            }
        }

        private async Task ProcessQueue()
        {
            while (dataQueue.TryDequeue(out byte[] data))
            {
                //consoleForm.AppendMessage($"Dequeued data length: {data.Length}", Color.Yellow);

                dataPacketCount++;
                int magicWordIndex = IndexOf(data, endMagicWord);

                if (magicWordIndex >= 0)
                {
                    consoleForm.AppendMessage($"Total packets received: {dataPacketCount}", Color.Cyan);
                    dataPacketCount = 0;
                }


                if (awaitingData)
                {
                    //byte[] endMagicWord = { 7, 8, 5, 6, 3 };
                    //byte[] endMagicWord = { 7, 8, 5, 6};
                    //consoleForm.AppendMessage($"End magic word detected. Stopping metadata processing. Data length: {data.Length}", Color.Green);

                    magicWordIndex = IndexOf(data, endMagicWord);

                    if (magicWordIndex >= 0)
                    { 
                        if (dataStartTime.HasValue)
                        {
                            TimeSpan elapsedTime = DateTime.UtcNow - dataStartTime.Value;
                            consoleForm.AppendMessage($"Time elapsed: {elapsedTime.TotalMilliseconds} ms, Total packets: {dataPacketCount}", Color.Cyan);
                            dataStartTime = null;
                        }

                        byte[] validData = data.Take(magicWordIndex).ToArray();
                        dataBuffer.AddRange(validData);
                        consoleForm.AppendMessage("End magic word detected. Stopping data processing.", Color.Green);

                        string[] parts = dataType.Split('_');
                        string shortDataType = parts[1];

                        ProcessSerializedData(dataBuffer.ToArray(), shortDataType);


                        //Dwnld_Prgrss.Value = 0;
                        //Dwnld_Prgrss.Text = "0%";
                        data_Dwnld_PacketCount = 0;
                        this.Invoke((MethodInvoker)delegate {
                            Dwnld_Prgrss.Text = "0%";
                            Dwnld_Prgrss.Value = 0;
                            Dwnld_Prgrss.Visible = false;
                            Dwnld_Prgrss.Refresh();
                        });


                        dataBuffer.Clear();
                        awaitingData = false;


                    }
                    else
                    {
                        //byte[] truncatedData = data.Take(64).ToArray();
                        byte[] truncatedData = data.Take(448).ToArray();
                        string[] parts = dataType.Split('_');
                        string shortDataType = parts[1];

                        /*
                        data_Dwnld_PacketCount++;
                        int percent = (int)((data_Dwnld_PacketCount / (double)totalExpectedPackets) * 95);

                        this.Invoke((MethodInvoker)delegate {
                            if (percent > 100)
                            {
                                percent = 99;
                            }
                            Dwnld_Prgrss.Value = percent;
                            Dwnld_Prgrss.Visible = true;

                        });
                        */

                        dataBuffer.AddRange(truncatedData);


                        dataPacketCount++;
                    }
                    continue;
                }

                if (awaitingMetadata && data.Take(8).SequenceEqual(endMagicWord))
                {
                    consoleForm.AppendMessage("End magic word detected. Stopping metadata processing.", Color.Green);
                    awaitingMetadata = false;
                    metadataBuffer = new byte[0];
                    continue;
                }

                if (data.Take(8).SequenceEqual(new byte[] { 7, 7, 6, 6, 5, 5, 4, 4 }))
                {
                    consoleForm.AppendMessage("Global end magic word received. Processing metadata.", Color.Green);
                    PrintMetadataTable(dataType);
                    UpdateListViewWithAllMetadata();
                    First_Meta_Recived = 0;
                    continue;
                }

                if (awaitingMetadata)
                { 
                    consoleForm.AppendMessage("Metadata batch received. Decoding...", Color.Green);
                    ProcessMetadataBatch(data, dataType);
                    continue;
                }

                if (data.Length < 10)
                {
                    consoleForm.AppendMessage("Received data is too short or invalid.", Color.Red);
                    continue;
                }

                bool startsWithMagicWord = data.Take(8).SequenceEqual(startMagicWord);

                if (!startsWithMagicWord)
                {
                    consoleForm.AppendMessage("Invalid header: Start magic word not found.", Color.Red);
                    continue;
                }

                byte marker = data[8];
                byte request = data[9];
                uint Volume =  BitConverter.ToUInt32(data, 10);
                //totalExpectedPackets = (int)Math.Ceiling((double)Volume / 448);

                consoleForm.AppendMessage($"Marker: {marker}, Request: {request}, volume: {Volume}", Color.Blue);
                consoleForm.AppendMessage($"A: {data[10]}, B: {data[11]}, C: {data[12]}, D: {data[13]}", Color.Blue);

                dataType = MapMarkerToDataType(marker);


                if (request == 0x0d)
                {
                    consoleForm.AppendMessage("Request 0x0D detected. Reading manifest...", Color.Green);
                    try
                    {
                        // Extract JSON string from the remaining bytes
                        int payloadStart = 10; // after marker + request
                        int payloadLength = data.Length - payloadStart;
                        string json = Encoding.UTF8.GetString(data, payloadStart, payloadLength);

                        consoleForm.AppendMessage($"Manifest JSON received:\n{json}", Color.Blue);

                        // Deserialize into a manifest object
                        var manifest = JsonConvert.DeserializeObject<Device_FirmwareManifest>(json);
                        LastDeviceManifest = manifest;


                        // Print nicely
                        consoleForm.AppendMessage($"Device: {manifest.deviceModel}", Color.DarkCyan);
                        consoleForm.AppendMessage($"Firmware: {manifest.firmwareVersion}", Color.DarkCyan);
                        consoleForm.AppendMessage($"SemVer: {manifest.semver}", Color.DarkCyan);
                        consoleForm.AppendMessage($"Timestamp: {manifest.timestamp}", Color.DarkCyan);

                        ManifestReceived?.Invoke(json);

                    }
                    catch (Exception ex)
                    {
                        consoleForm.AppendMessage($"❌ Failed to parse manifest: {ex.Message}", Color.Red);
                    }

                    awaitingManifest = false; // Done
                    continue;
                }


                if (dataType != null)
                {
                    if (request == 0x07)
                    {
                        consoleForm.AppendMessage("Request 0x07 detected. Waiting for metadata batch...", Color.Green);
                        awaitingMetadata = true;
                    }
                    else if (request == 0x06)
                    {
                        consoleForm.AppendMessage($"{dataType} data request detected. Preparing to receive serialized data...", Color.Green);
                        dataStartTime = DateTime.UtcNow;
                        dataPacketCount = 0;
                        awaitingData = true;
                        dataBuffer.Clear();
                    }
                    else
                    {
                        consoleForm.AppendMessage($"Unhandled request type: 0x{request:X2}. Ignoring this request.", Color.Red);
                    }
                }
                else
                {
                    consoleForm.AppendMessage($"Unrecognized marker: {marker}. Ignoring this request.", Color.Red);
                }
            }
            isProcessingQueue = false;
        }


        private void UpdateProgressBar(int current, int total)
        {
            int percent = (int)((current / (double)total) * 100);
            Dwnld_Prgrss.Value = percent;
            Dwnld_Prgrss.Text = $"{percent}%";
        }

        public byte[] CleanData(byte[] data, int consecutiveZeroThreshold = 4)
        {
            List<byte> cleanedData = new List<byte>();
            int zeroCount = 0;

            foreach (byte b in data)
            {
                if (b == 0x00)
                {
                    zeroCount++;
                }
                else
                {
                    zeroCount = 0;
                }

                // Stop when we hit the threshold (e.g., 4 or more zeros)
                if (zeroCount >= consecutiveZeroThreshold)
                {
                    // Remove the trailing zeros that were added before breaking
                    cleanedData.RemoveRange(cleanedData.Count - zeroCount + 1, zeroCount - 1);
                    break;
                }

                cleanedData.Add(b);
            }

            return cleanedData.ToArray();
        }


        private void ProcessSerializedData(byte[] data, string dataType)
        {
            try
            {
                consoleForm.AppendMessage($"Processing serialized data for {dataType}...", Color.Green);

                // Create a unique file name for the CSV based on the dataType
                string baseFileName = $"{dataType}.csv";
                string fileName = baseFileName;
                int index = 1;

                // Ensure unique file name
                while (File.Exists(fileName))
                {
                    fileName = $"{Path.GetFileNameWithoutExtension(baseFileName)}_{index}{Path.GetExtension(baseFileName)}";
                    index++;
                }

                using (StreamWriter csvFile = new StreamWriter(fileName, false))
                {
                    int sampleSize = 0;
                    string header = "";

                    if (dataType.Contains("ACC"))
                    {
                        header = "X,Y,Z,Timestamp";
                        sampleSize = 16;
                    }
                    else if (dataType.Contains("PPG"))
                    {
                        header = "Green, Red, Ir, Spo2, HR, HRV, RR ,Timestamp";
                        sampleSize = 8;
                    }
                    else if (dataType.Contains("GSR"))
                    {
                        header = "GSR, GSR_Mean,Timestamp";
                        sampleSize = 8;
                    }
                    else if (dataType.Contains("TEMP"))
                    {
                        header = "TEMP_Mean,Timestamp";
                        sampleSize = 8;
                    }
                    else if (dataType.Contains("LOC"))
                    {
                        header = "Latitude,Longitude,Timestamp";
                        sampleSize = 12;
                    }
                    else if (dataType.Contains("ACT"))
                    {
                        header = "PED,ACT,Timestamp";
                        sampleSize = 8;
                    }
                    else
                    {
                        consoleForm.AppendMessage("Unsupported data type. Skipping CSV export.", Color.Red);
                        return;
                    }

                    csvFile.WriteLine(header);

                    int offset = 0;
                    int totalSamples = data.Length / sampleSize;
                    DateTime referenceDate = new DateTime(2025, 1, 1);

                    //consoleForm.AppendMessage($"Data batch received. Processing serialized data. Total samples: {totalSamples}", Color.Red);



                    ///////////////////////////////////////////////////////////////////////////////////////////////////
                    ///////////////////////////////////////////////////////////////////////////////////////////////////
                    ///////////////////////////////////////////////////////////////////////////////////////////////////
                    /*
                    // Print first 24 bytes
                    StringBuilder hexDump = new StringBuilder();
                    hexDump.Append("First 24 bytes of buffer: ");
                    for (int i = 0; i < Math.Min(24, data.Length); i++)
                    {
                        hexDump.Append($"{data[i]:X2} ");
                    }
                    consoleForm.AppendMessage(hexDump.ToString(), Color.Blue);

                    // Define epsilon for floating-point comparisons (tolerance level)
                    float epsilon = 0.0001f;

                    // Counter for printing first 2 samples
                    int sampleCounter = 0;

                    while (offset + sampleSize <= data.Length)
                    {
                        bool isZeroSample = false;

                        if (dataType.Contains("ACC"))
                        {
                            float x = BitConverter.ToSingle(data, offset);
                            float y = BitConverter.ToSingle(data, offset + 4);
                            float z = BitConverter.ToSingle(data, offset + 8);
                            uint timestamp = BitConverter.ToUInt32(data, offset + 12);
                            offset += 16;

                            DateTime Time = referenceDate.AddSeconds(timestamp);

                            isZeroSample = (Math.Abs(x) < epsilon && Math.Abs(y) < epsilon && Math.Abs(z) < epsilon && timestamp == 0);

                            if (sampleCounter < 3)
                            {
                                consoleForm.AppendMessage($"Sample {sampleCounter + 1}: x={x:F4}, y={y:F4}, z={z:F4}, timestamp={timestamp}", Color.Green);
                            }

                            if (!isZeroSample)
                                csvFile.WriteLine($"{x:F4},{y:F4},{z:F4},{timestamp}");

                            sampleCounter++;
                        }
                        else if (dataType.Contains("PPG"))
                        {
                            float green = BitConverter.ToSingle(data, offset);
                            uint timestamp = BitConverter.ToUInt32(data, offset + 4);
                            offset += 8;

                            isZeroSample = (Math.Abs(green) < epsilon && timestamp == 0);

                            if (sampleCounter < 3)
                            {
                                consoleForm.AppendMessage($"Sample {sampleCounter + 1}: green={green:F4}, timestamp={timestamp}", Color.Green);
                            }

                            if (!isZeroSample)
                                csvFile.WriteLine($"{green:F4},{timestamp}");

                            sampleCounter++;
                        }
                        else if (dataType.Contains("GSR"))
                        {
                            float gsrMean = BitConverter.ToSingle(data, offset);
                            uint timestamp = BitConverter.ToUInt32(data, offset + 4);
                            offset += 8;

                            isZeroSample = (Math.Abs(gsrMean) < epsilon && timestamp == 0);

                            if (sampleCounter < 3)
                            {
                                consoleForm.AppendMessage($"Sample {sampleCounter + 1}: gsrMean={gsrMean:F4}, timestamp={timestamp}", Color.Green);
                            }

                            if (!isZeroSample)
                                csvFile.WriteLine($"{gsrMean:F4},{timestamp}");

                            sampleCounter++;
                        }
                        else if (dataType.Contains("TEMP"))
                        {
                            float tempMean = BitConverter.ToSingle(data, offset);
                            uint timestamp = BitConverter.ToUInt32(data, offset + 4);
                            offset += 8;

                            isZeroSample = (Math.Abs(tempMean) < epsilon && timestamp == 0);

                            if (sampleCounter < 2)
                            {
                                consoleForm.AppendMessage($"Sample {sampleCounter + 1}: tempMean={tempMean:F4}, timestamp={timestamp}", Color.Green);
                            }

                            if (!isZeroSample)
                                csvFile.WriteLine($"{tempMean:F4},{timestamp}");

                            sampleCounter++;
                        }
                        else if (dataType.Contains("ACT"))
                        {
                            ushort pedo = BitConverter.ToUInt16(data, offset);
                            ushort act = BitConverter.ToUInt16(data, offset + 2);
                            uint timestamp = BitConverter.ToUInt32(data, offset + 4);
                            offset += 8;

                            isZeroSample = (Math.Abs(pedo) < epsilon && Math.Abs(act) < epsilon && timestamp == 0);

                            if (sampleCounter < 2)
                            {
                                consoleForm.AppendMessage($"Sample {sampleCounter + 1}: act={act}, pedo={pedo}, timestamp={timestamp}", Color.Green);
                            }

                            if (!isZeroSample)
                                csvFile.WriteLine($"{act},{pedo},{timestamp}");

                            sampleCounter++;
                        }
                        else if (dataType.Contains("LOC"))
                        {
                            float latitude = BitConverter.ToSingle(data, offset);
                            float longitude = BitConverter.ToSingle(data, offset + 4);
                            uint timestamp = BitConverter.ToUInt32(data, offset + 8);
                            offset += 12;

                            isZeroSample = (Math.Abs(latitude) < epsilon && Math.Abs(longitude) < epsilon && timestamp == 0);

                            if (sampleCounter < 4)
                            {
                                consoleForm.AppendMessage($"Sample {sampleCounter + 1}: latitude={latitude:F6}, longitude={longitude:F6}, timestamp={timestamp}", Color.Green);
                            }

                            if (!isZeroSample)
                                csvFile.WriteLine($"{latitude},{longitude},{timestamp}");

                            sampleCounter++;
                        }
                    }

                    */

                    ///////////////////////////////////////////////////////////////////////////////////////////////////
                    ///////////////////////////////////////////////////////////////////////////////////////////////////
                    ///////////////////////////////////////////////////////////////////////////////////////////////////


                    // Define epsilon for floating-point comparisons (tolerance level)
                    float epsilon = 0.00000001f;



                    //consoleForm.AppendMessage($"Data length: {data.Length}", Color.Green);
                    //consoleForm.AppendMessage($"Raw datasssssss {BitConverter.ToString(data, 0, 400)}", Color.Green);
                    //consoleForm.AppendMessage($"Raw datasssssss {BitConverter.ToString(data, 447, 470)}", Color.Green);

                    while (offset + sampleSize <= data.Length)
                    {
                        bool isZeroSample = false;

                        if (dataType.Contains("ACC"))
                        {
                            float x = BitConverter.ToSingle(data, offset);
                            float y = BitConverter.ToSingle(data, offset + 4);
                            float z = BitConverter.ToSingle(data, offset + 8);
                            uint timestamp = BitConverter.ToUInt32(data, offset + 12);
                            offset += 16;

                            // **Detect if all values are close to zero (within epsilon)**
                            isZeroSample = (Math.Abs(x) < epsilon && Math.Abs(y) < epsilon && Math.Abs(z) < epsilon && timestamp == 0);
                            if (!isZeroSample)
                                csvFile.WriteLine($"{x:F4},{y:F4},{z:F4},{timestamp}");
                        }
                        else if (dataType.Contains("PPG"))
                        {
                            float green = BitConverter.ToSingle(data, offset);
                            uint timestamp = BitConverter.ToUInt32(data, offset + 4);
                            offset += 8;

                            isZeroSample = (Math.Abs(green) < epsilon && timestamp == 0);
                            if (!isZeroSample)
                                csvFile.WriteLine($"{green:F4},{timestamp}");
                        }
                        else if (dataType.Contains("GSR"))
                        {
                            float gsrMean = BitConverter.ToSingle(data, offset);
                            uint timestamp = BitConverter.ToUInt32(data, offset + 4);
                            offset += 8;

                            isZeroSample = (Math.Abs(gsrMean) < epsilon && timestamp == 0);
                            if (!isZeroSample)
                                csvFile.WriteLine($"{gsrMean:F4},{timestamp}");
                        }
                        else if (dataType.Contains("TEMP"))
                        {

                            //consoleForm.AppendMessage($"Raw datasssssss TTTT {BitConverter.ToString(data, 0, 32)}", Color.Green);


                            float tempMean = BitConverter.ToSingle(data, offset);
                            uint timestamp = BitConverter.ToUInt32(data, offset + 4);
                            offset += 8;

                            isZeroSample = (Math.Abs(tempMean) < epsilon && timestamp == 0);
                            if (!isZeroSample)
                                csvFile.WriteLine($"{tempMean:F4},{timestamp}");
                        }
                        else if (dataType.Contains("ACT"))
                        {
                            ushort pedo = BitConverter.ToUInt16(data, offset);
                            ushort act = BitConverter.ToUInt16(data, offset + 2);
                            uint timestamp = BitConverter.ToUInt32(data, offset + 4);
                            offset += 8;

                            isZeroSample = (Math.Abs(pedo) < epsilon && Math.Abs(act) < epsilon && timestamp == 0);
                            if (!isZeroSample)
                                csvFile.WriteLine($"{act},{pedo},{timestamp}");
                        }
                        else if (dataType.Contains("LOC"))
                        {

                            //consoleForm.AppendMessage($"Raw datasssssss {BitConverter.ToString(data, 0, 32)}", Color.Green);

                            float latitude = BitConverter.ToSingle(data, offset);       // First 4 bytes
                            float longitude = BitConverter.ToSingle(data, offset + 4);      // Next 4 bytes
                            uint timestamp = BitConverter.ToUInt32(data, offset + 8);
                            offset += 12;

                            isZeroSample = (Math.Abs(latitude) < epsilon && Math.Abs(longitude) < epsilon && timestamp == 0);
                            if (!isZeroSample)
                                consoleForm.AppendMessage($"Parsed: Lat={latitude}, Lon={longitude}, Time={timestamp}", Color.Green);
                                csvFile.WriteLine($"{latitude},{longitude},{timestamp}");
                        }
                    }

                    // **Check if the last written row was an all-zero row and remove it**
                    long lastPosition = csvFile.BaseStream.Position;
                    csvFile.BaseStream.Seek(-1, SeekOrigin.End);
                    char lastChar = (char)csvFile.BaseStream.ReadByte();

                    if (lastChar == '\n' || lastChar == '\r')
                    {
                        csvFile.BaseStream.SetLength(lastPosition - 1);
                    }

                    if (offset < data.Length)
                    {
                        consoleForm.AppendMessage("Warning: Incomplete data batch detected.", Color.Red);
                    }
                }
            }
            catch (Exception ex)
            {
                consoleForm.AppendMessage($"Error processing serialized data: {ex.Message}", Color.Red);
            }
        }


        private void ProcessMetadataBatch(byte[] data, string dataType)
        {

            // Append the new batch to the buffer
            metadataBuffer = metadataBuffer.Concat(data).ToArray();

            int offset = 0;
            int sectionHeaderLength = 8; // Length of the section header (start magic word)
                                         // Define the reference date (1/1/2025)
            DateTime referenceDate = new DateTime(2025, 1, 1);


            while (offset + sectionHeaderLength <= metadataBuffer.Length)
            {
                // Check for section header (magic word)
                if (!metadataBuffer.Skip(offset).Take(sectionHeaderLength).SequenceEqual(startMagicWord))
                {
                    consoleForm.AppendMessage($"Invalid or missing section header at offset {offset}.", Color.Red);
                    break;
                }

                offset += sectionHeaderLength; // Move past the section header

                // Extract the index (before the start_time)
                uint index = BitConverter.ToUInt32(metadataBuffer, offset);
                offset += 4; // Move past the index

                // Check if there's enough data for a full section
                if (offset + 20 > metadataBuffer.Length)
                {
                    consoleForm.AppendMessage("Incomplete section detected. Waiting for more data...", Color.Blue);
                    break; // Wait for more data in the next batch
                }

                // Decode section fields (start_time, end_time, start_page, end_page, num_pages)
                uint startTime = BitConverter.ToUInt32(metadataBuffer, offset);
                offset += 4;
                uint endTime = BitConverter.ToUInt32(metadataBuffer, offset);
                offset += 4;
                uint startPage = BitConverter.ToUInt32(metadataBuffer, offset);
                offset += 4;
                uint endPage = BitConverter.ToUInt32(metadataBuffer, offset);
                offset += 4;
                uint numPages = BitConverter.ToUInt32(metadataBuffer, offset);
                offset += 4;

                // Initialize the dataType in the dictionary if it doesn't exist
                if (!dicMetadata.ContainsKey(dataType))
                {
                    dicMetadata[dataType] = new List<string>();
                }

                // Convert startTime and endTime (in seconds since 1/1/2025) to DateTime
                DateTime startDateTime = referenceDate.AddSeconds(startTime);
                DateTime endDateTime = referenceDate.AddSeconds(endTime);

                // Format the start and end times to the required format (Day/Month<abbrivation of the month>/Last two digits of the year - HH:MM:SS)
                string startFormatted = startDateTime.ToString("dd/MMM/yy - HH:mm:ss");
                string endFormatted = endDateTime.ToString("dd/MMM/yy - HH:mm:ss");

                // Format the metadata as a row with formatted start and end times
                string formattedRow = $"{index}|{startFormatted}|{endFormatted}|{startPage}|{endPage}|{numPages}";

                // Add the formatted data row to dicMetadata for the correct dataType
                dicMetadata[dataType].Add(formattedRow);

                // Print the decoded section to the console (for debugging)
                consoleForm.AppendMessage($"Section Index: {index} - Start Time: {startTime}, End Time: {endTime}, Start Page: {startPage}, End Page: {endPage}, Num Pages: {numPages}", Color.Green);
            }

            // Remove processed sections from the buffer
            metadataBuffer = metadataBuffer.Skip(offset).ToArray();

        }





        private string MapMarkerToDataType(byte marker)
        {
            switch (marker)
            {
                case 32: return "DIC_ACT";
                case 16: return "DIC_LOC";
                case 8: return "DIC_ACC";
                case 4: return "DIC_GSR";
                case 2: return "DIC_PPG";
                case 1: return "DIC_TEMP";
                default: return null; // Unrecognized marker
            }
        }

        private DateTime UnixTimeToDateTime(uint millis)
        {
            return new DateTime(1970, 1, 1).AddMilliseconds(millis).ToLocalTime();
        }


        private void PlotPPGSample(double greenValue, uint timestamp)
        {
            if (!plotInitialized)
            {
                firstTimestamp = timestamp;
                plotStartTime = DateTime.Now;
                plotInitialized = true;
            }

            double relativeTimeSec = (timestamp - firstTimestamp) / 1000.0;

            // Add new sample
            ppgValues.Add(greenValue);
            ppgTimestamps.Add(relativeTimeSec);

            // Limit to last 100 points
            if (ppgValues.Count > 100)
            {
                ppgValues.RemoveAt(0);
                ppgTimestamps.RemoveAt(0);
            }

            // Draw plot
            PlotView plotView = Plot_Panel_PPG.Controls.OfType<PlotView>().FirstOrDefault();
            if (plotView == null)
                return;

            var plotModel = new PlotModel {};

            plotModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Bottom,
                //Title = "Time (s)",
                IsAxisVisible = true
            });

            plotModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "PPG Value",
                Minimum = ppgValues.Min() - 5,
                Maximum = ppgValues.Max() + 5
            });

            var series = new LineSeries
            {
                Color = OxyColors.Red,
                StrokeThickness = 2,
                LineStyle = LineStyle.Solid
            };

            for (int i = 0; i < ppgValues.Count; i++)
            {
                series.Points.Add(new DataPoint(ppgTimestamps[i], ppgValues[i]));
            }

            plotModel.Series.Add(series);
            plotView.Model = plotModel;
            plotView.InvalidatePlot(true);
        }


        private void StartPpgPlayback(int intervalMs = 20)
        {
            playbackTimer = new System.Windows.Forms.Timer();
            playbackTimer.Interval = intervalMs;
            playbackTimer.Tick += PlaybackTimer_Tick;
            playbackTimer.Start();
        }

        private void PlaybackTimer_Tick(object sender, EventArgs e)
        {
            (float green, float red, float ir, float timestamp)? latest = null;


                if (ppgBuffer.Count > 0)
                {
                    latest = ppgBuffer[ppgBuffer.Count - 1]; // get the last sample
                }
            

            if (latest != null)
            {
                //UpdateHRPlot(latest.Value.green); // plot only the latest green value
            }
        }

        private void StopPlayback()
        {
            playbackCts?.Cancel();
            playbackTask?.Wait();
        }

        /*private void HandlePpgNotification(byte[] data)
        {
            const int sampleSize = 16;
            int validLength = Math.Min(data.Length, 448);

            if (validLength % sampleSize != 0)
            {
                consoleForm.AppendMessage($"Invalid packet size: {validLength}. Expected multiple of {sampleSize}.", Color.Red);
                return;
            }

            // --- Sample rate calculation (added) ---
            PPGmtuPacketCount++;
            long elapsedMs = ppgStopwatch.ElapsedMilliseconds;
            long intervalSinceLastUpdate = elapsedMs - lastSampleRateUpdate;

            if (intervalSinceLastUpdate >= sampleRateUpdateIntervalMs)
            {
                double elapsedSeconds = intervalSinceLastUpdate / 1000.0;
                double sampleRate = (PPGmtuPacketCount * PPGsamplesPerMtu) / elapsedSeconds;
                latestPpgSampleRate = sampleRate;

                lastSampleRateUpdate = elapsedMs;
                PPGmtuPacketCount = 0;

                if (PPG_SR.InvokeRequired)
                {
                    PPG_SR.Invoke(new Action(() =>
                    {
                        PPG_SR.Text = $"PPG: {sampleRate:F0}/s";
                    }));
                }
                else
                {
                    PPG_SR.Text = $"PPG: {sampleRate:F0}/s";
                }
            }
            // --- End sample rate calculation ---

            int sampleCount = validLength / sampleSize;

            for (int i = 0; i < sampleCount; i++)
            {
                int offset = i * sampleSize;

                float green = BitConverter.ToSingle(data, offset);
                float red = BitConverter.ToSingle(data, offset + 4);
                float ir = BitConverter.ToSingle(data, offset + 8);
                uint timestamp = BitConverter.ToUInt32(data, offset + 12);

                var sample = new PpgSample
                {
                    Green = green,
                    Red = red,
                    Ir = ir,
                    Timestamp = timestamp
                };

                lock (sampleBuffer)
                {
                    sampleBuffer.Add(sample);
                }

                if (isRecording && dataWriter != null)
                {
                    double utcSeconds = (DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds;
                    string row = $"{green:F2},{red:F2},{ir:F2},{timestamp},{utcSeconds:F6}";
                    dataWriter.WriteLine(row);
                }
            }
        }*/



        private int syntheticSampleIndex = 0; // for generating sine wave

        // Timing control fields
        private bool FirstSample = true;
        private double lastUtc = 0;
        private double samplingPeriod = 20.15; // Example: 20 ms period (50 Hz sampling)

        private void HandlePpgNotification(byte[] data)
        {
            const int sampleSize = 22;  // bytes per PPG_Data

            int maxSamples = data.Length / sampleSize;
            int validSamples = 0;

            // Detect valid samples by checking for non-zero sample data
            for (int i = 0; i < maxSamples; i++)
            {
                int offset = i * sampleSize;

                // Check if this sample is all zero bytes (empty)
                bool isEmpty = true;
                for (int b = 0; b < sampleSize; b++)
                {
                    if (data[offset + b] != 0)
                    {
                        isEmpty = false;
                        break;
                    }
                }

                if (isEmpty)
                {
                    // Stop counting samples once an empty sample is found
                    break;
                }
                else
                {
                    validSamples++;
                }
            }

            if (validSamples == 0)
            {
                consoleForm.AppendMessage("No valid PPG data in packet.", Color.Red);
                return;
            }

            // --- Sample rate calculation (same as before) ---
            PPGmtuPacketCount++;
            long elapsedMs = ppgStopwatch.ElapsedMilliseconds;
            long intervalSinceLastUpdate = elapsedMs - lastSampleRateUpdate;

            if (intervalSinceLastUpdate >= sampleRateUpdateIntervalMs)
            {
                double elapsedSeconds = intervalSinceLastUpdate / 1000.0;
                double sampleRate = (PPGmtuPacketCount * validSamples) / elapsedSeconds;
                latestPpgSampleRate = sampleRate;

                lastSampleRateUpdate = elapsedMs;
                PPGmtuPacketCount = 0;

                if (PPG_SR.InvokeRequired)
                {
                    PPG_SR.Invoke(new Action(() =>
                    {
                        PPG_SR.Text = $"PPG: {sampleRate:F0}/s";
                    }));
                }
                else
                {
                    PPG_SR.Text = $"PPG: {sampleRate:F0}/s";
                }
            }
            // --- End sample rate calculation ---

            // Now parse and print only the valid samples
            for (int i = 0; i < validSamples; i++)
            {
                int offset = i * sampleSize;

                float green = BitConverter.ToSingle(data, offset);
                float red = BitConverter.ToSingle(data, offset + 4);
                float ir = BitConverter.ToSingle(data, offset + 8);
                byte spo2 = data[offset + 12];
                byte hr = data[offset + 13];
                byte hrv = data[offset + 14];
                byte rr = data[offset + 15];
                float timestamp = BitConverter.ToSingle(data, offset + 16);
                ushort sampleCounter = BitConverter.ToUInt16(data, offset + 20);

                // Generate synthetic sine wave instead of reading 'green'
                double frequency = 1.0; // 1 Hz sine wave
                double amplitude = 1000; // adjust amplitude to your plot scale
                double timeStep = 0.01; // assume 100 Hz sample rate
                float green1 = (float)(amplitude * Math.Sin(2 * Math.PI * frequency * syntheticSampleIndex * timeStep));
                syntheticSampleIndex++;

                ppgBuffer.Add((green, red, ir, timestamp));

                /*// Keep only the most recent MAX_BUFFER_SIZE samples
                if (ppgBuffer.Count > 200)
                {
                    ppgBuffer.RemoveRange(0, ppgBuffer.Count - 200);
                }*/
                if (!playbackStarted)
                {
                    playbackStartTime = timestamp;
                    playbackStarted = true;
                }


                //Thread.Sleep(5); // Delay for 2000 milliseconds (2 seconds)
                UpdateHRPlot(green);

                /*consoleForm.AppendMessage(
                    $"Timestamp: {timestamp:F4}, Count: {sampleCounter}, " +
                    $"Green: {green:F2}, Red: {red:F2}, IR: {ir:F2}, " +
                    $"SpO₂: {spo2}, HR: {hr}, HRV: {hrv}, RR: {rr}",
                    Color.Blue
                );*/

                // Optional: still write to file
                bool isValid = !double.IsNaN(green) && !double.IsNaN(red) && !double.IsNaN(ir) &&
                               !double.IsNaN(spo2) && !double.IsNaN(hr) && !double.IsNaN(hrv) &&
                               !double.IsNaN(rr) && timestamp > 0;

                if (isRecording && dataWriter != null && isValid)
                {
                    double utcSeconds_PPG;

                    if (FirstSample)
                    {
                        // First sample → use actual time
                        utcSeconds_PPG = (DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds;
                        utcSeconds_PPG = utcSeconds_PPG * 1000;
                        FirstSample = false;
                    }
                    else
                    {
                        // Subsequent samples → increment by period
                        utcSeconds_PPG = lastUtc + (samplingPeriod / 1);
                    }

                    // Store for next iteration
                    lastUtc = utcSeconds_PPG;

                    // Write row using consistent timestamps
                    string row = $"{green:F2},{red:F2},{ir:F2},{spo2},{hr},{hrv},{rr},{utcSeconds_PPG:F6}";
                    dataWriter.WriteLine(row);
                }

            }
        }



        private double lastUtcSecond = 0;  // Last timestamp in seconds
        private bool isFirstSample = true;  // Flag to check first sample
        private double samplingPeriodMs = 20.15; // Example: 20ms = 50Hz sampling rate

        private void HandleHeartRateNotification(byte[] data)
        {
            //totalReceived++; // Increment the total received values counter
            //consoleForm.AppendMessage($"Total samples received: {data.Length}", Color.Gray);

            if (data.Length > 5)
            {
                totalReceived++; // Increment the total received values counter
                // Print the received byte array (first 6 bytes)
                string receivedBytes = BitConverter.ToString(data.Take(6).ToArray()); // Take the first 6 bytes and convert to a hex string
                                                                                      //consoleForm.AppendMessage($"Received bytes array: {receivedBytes}", Color.Gray);

                // Reconstruct Spo2 and HR from the first two bytes
                uint Spo2 = data[0];  // Extract Spo2 value from byte 0
                uint HR = data[1];  // Extract Spo2 value from byte 0
                uint HRV = data[6];  // Extract Spo2 value from byte 0

                
                if (Spo2 != 0)
                {
                    //consoleForm.AppendMessage($"[{DateTime.Now:HH:mm:ss.fff}] Spo2: {Spo2},  HR: {HR}", Color.Blue);
                    //consoleForm.AppendMessage($"[{DateTime.Now:HH:mm:ss.fff}] Spo2: {Spo2}", Color.Blue);
                }

                /*
                if (HR != 0)
                {
                    //consoleForm.AppendMessage($"[{DateTime.Now:HH:mm:ss.fff}] Spo2: {Spo2},  HR: {HR}", Color.Blue);
                    consoleForm.AppendMessage($"[{DateTime.Now:HH:mm:ss.fff}] HR: {HR}", Color.Blue);
                }
                
                if (HRV != 0)
                {
                    //consoleForm.AppendMessage($"[{DateTime.Now:HH:mm:ss.fff}] Spo2: {Spo2},  HR: {HR}", Color.Blue);
                    consoleForm.AppendMessage($"[{DateTime.Now:HH:mm:ss.fff}] HRV: {HRV}", Color.Blue);
                }*/


                /*
                if (!isFirstPacket) // Skip the check for the first received value
                {
                    uint expectedNextValue = (lastSpo2 + 1) % 256; // Expected next value with wrap-around

                    if (Spo2 != expectedNextValue)
                    {
                        uint missedValues = (Spo2 > lastSpo2)
                            ? (Spo2 - lastSpo2 - 1)
                            : (256 - lastSpo2 + Spo2 - 1); // Calculate missed values considering wrap-around

                        PPG_missed += missedValues;
                        consoleForm.AppendMessage($"Missed Values: {missedValues}, Total Missed: {PPG_missed}, from: {totalReceived}", Color.Red);

                    }
                }
                else
                {   
                    isFirstPacket = false; // First packet received, initialize tracking
                }
                */

                lastSpo2 = Spo2; // Update last received value
                //float HR = data[1];    // HR is in byte 1

                // Check if Invoke is required (to ensure we're on the UI thread)
                if (HR_Value.InvokeRequired)
                {
                    // Use Invoke to update the label text on the UI thread
                    HR_Value.Invoke(new Action(() =>
                    {
                        HR_Value.Text = $"{HR:F1} bps";  // Directly set the text of the Temp_Value label
                        //HRV_Value.Text = $"Heart Rate: {HRV:F1} ms";  // Directly set the text of the Temp_Value label
                    }));
                }

                // Extract the bytes for PPG (from index 2 to 5)
                uint PPG_Last = BitConverter.ToUInt32(data, 2); // Extract as uint32 starting from index 2

                //float PPG_Last = BitConverter.ToSingle(PPGBytes, 0); // Reconstruct PPG as float from the 4 bytes
                //Print the reconstructed values
                //consoleForm.AppendMessage($"Reconstructed values:", Color.Green);
                //consoleForm.AppendMessage($"Spo2 Value: {Spo2}", Color.Cyan);
                //consoleForm.AppendMessage($"HR Value: {HR}", Color.Cyan);
                //consoleForm.AppendMessage($"PPG Value: {PPG_Last}", Color.Green);

                // Optionally, plot the HR value or do something with the PPG_Last value
                if (PPG_Last != 0)
                {
                    UpdateHRPlot(PPG_Last);

                    /*if (isRecording && dataWriter != null)
                    {
                        double utcSeconds = (DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds;
                        string row = $"{PPG_Last},{utcSeconds:F6},{HR},{Spo2},{HRV}";
                        dataWriter.WriteLine(row);
                    }*/

                    if (isRecording && dataWriter != null)
                    {
                        double utcSecond;

                        if (isFirstSample)
                        {
                            // Record real time for the very first sample
                            utcSecond = (DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds;
                            utcSecond = utcSecond * 1000;
                            isFirstSample = false;
                        }
                        else
                        {
                            // Increment based on previous time and fixed sampling period
                            utcSecond = lastUtcSecond + (samplingPeriod / 1);
                        }

                        // Store for next iteration
                        lastUtcSecond = utcSecond;

                        string row = $"{PPG_Last},{PPG_Last},{PPG_Last},{HR},{Spo2},{HRV},{HRV},{utcSecond:F6}";
                        dataWriter.WriteLine(row);
                    }

                }
                //UpdatePlot(); // Ensure this gets plotted separately
            }
            else
            {
                consoleForm.AppendMessage("Invalid data length for PPG Last value.", Color.Red);
            }
        }


        private void HandleTEMPNotification(byte[] data)
        {
            if (data.Length > 4)
            {
                // Print the received byte array (first 4 bytes for temperature)
                string receivedBytesHex = BitConverter.ToString(data.Take(4).ToArray()); // Converts first 4 bytes to hex string
                //consoleForm.AppendMessage($"Received bytes array (in hex) for Temp: {receivedBytesHex}", Color.Gray);

                // Reconstruct the temperature value from the 4 bytes
                float temp = BitConverter.ToSingle(data, 0);  // Temperature is represented by the first 4 bytes

                // Print the reconstructed temperature value
                //consoleForm.AppendMessage($"TEMPERATURE Value: {data[0]},   and  {data[1]},   and  {data[2]},   and  {data[3]}", Color.Green);

                // Check if Invoke is required (to ensure we're on the UI thread)
                if (Temp_Value.InvokeRequired)
                {
                    // Use Invoke to update the label text on the UI thread
                    Temp_Value.Invoke(new Action(() =>
                    {
                        Temp_Value.Text = $"{temp:F1} °C";  // Directly set the text of the Temp_Value label
                    }));
                }

                if (isRecording && tempWriter != null)
                {
                    double utcSeconds = (DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds;
                    string row = $"{temp:F2},{utcSeconds:F3}";
                    tempWriter.WriteLine(row);
                }


                UpdateTEMPPlot(temp);
            }
            else
            {
                consoleForm.AppendMessage($"Invalid data length for TEMP Last value. Temp is  {data[0]:F1}", Color.Red);
            }
        }


        private void StartGsrPlayback()
        {
            gsrPlaybackCts = new CancellationTokenSource();
            gsrPlaybackTask = Task.Run(async () =>
            {
                GsrSample prevSample = null;

                while (!gsrPlaybackCts.IsCancellationRequested)
                {
                    GsrSample sample = null;

                    lock (gsrSampleBuffer)
                    {
                        if (gsrSampleBuffer.Count > 0)
                        {
                            sample = gsrSampleBuffer[0];
                            gsrSampleBuffer.RemoveAt(0);
                        }
                    }

                    if (sample != null)
                    {
                        /*if (prevSample != null)
                        {
                            int delay = (int)(sample.Timestamp - prevSample.Timestamp);
                            if (delay > 0 && delay < 2000)
                                await Task.Delay(Math.Max(1, delay - 5));
                            else
                                await Task.Delay(10);
                        }*/

                        int delayMs = (int)(1000.0 / latestGsrSampleRate);

                        if (delayMs < 1) delayMs = 1;
                        if (delayMs > 1000) delayMs = 1000;

                        await Task.Delay(delayMs- 6);

                        UpdateGSRPlot(sample.GsrMean);
                        //PlotGsrSample(sample.GsrMean, sample.Timestamp);
                        prevSample = sample;
                    }
                    else
                    {
                        await Task.Delay(5);
                    }
                }
            }, gsrPlaybackCts.Token);
        }


        private void PlotGsrSample(double gsrValue, uint timestamp)
        {
            if (!gsrPlotInitialized)
            {
                gsrFirstTimestamp = timestamp;
                gsrPlotStartTime = DateTime.Now;
                gsrPlotInitialized = true;
            }

            double relativeTimeSec = (timestamp - gsrFirstTimestamp) / 1000.0;

            gsrValues.Add(gsrValue);
            gsrTimestamps.Add(relativeTimeSec);

            if (gsrValues.Count > 100)
            {
                gsrValues.RemoveAt(0);
                gsrTimestamps.RemoveAt(0);
            }

            PlotView plotView = Plot_Panel_GSR.Controls.OfType<PlotView>().FirstOrDefault();
            if (plotView == null)
                return;

            var plotModel = new PlotModel();

            plotModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Bottom,
                IsAxisVisible = true
            });

            plotModel.Axes.Add(new LinearAxis
            {
                Position = AxisPosition.Left,
                Title = "GSR Mean",
                Minimum = gsrValues.Min() - 0.05,
                Maximum = gsrValues.Max() + 0.05
            });

            var series = new LineSeries
            {
                Color = OxyColors.Blue,
                StrokeThickness = 2,
                LineStyle = LineStyle.Solid
            };

            for (int i = 0; i < gsrValues.Count; i++)
            {
                series.Points.Add(new DataPoint(gsrTimestamps[i], gsrValues[i]));
            }

            plotModel.Series.Add(series);
            plotView.Model = plotModel;
            plotView.InvalidatePlot(true);
        }

        private void HandleGsrNotification(byte[] data)
        {

            const int sampleSize = 14; // GSR_Data: 4 + 4 + 4 + 4 + 2 bytes
            int maxSamples = data.Length / sampleSize;
            int validSamples = 0;

            //consoleForm.AppendMessage("GSR:.", Color.Red);

            // --- 1️⃣ Detect valid samples (stop at first empty one) ---
            for (int i = 0; i < maxSamples; i++)
            {
                int offset = i * sampleSize;
                bool isEmpty = true;

                for (int b = 0; b < sampleSize; b++)
                {
                    if (data[offset + b] != 0)
                    {
                        isEmpty = false;
                        break;
                    }
                }

                if (isEmpty)
                    break;
                else
                    validSamples++;
            }

            if (validSamples == 0)
            {
                consoleForm.AppendMessage("No valid GSR data in packet.", Color.Red);
                return;
            }

            // --- 2️⃣ Sample rate calculation (same as PPG) ---
            GSRmtuPacketCount++;
            long elapsedMs = gsrStopwatch.ElapsedMilliseconds;
            long intervalSinceLastUpdate = elapsedMs - lastGsrSampleRateUpdate;

            if (intervalSinceLastUpdate >= sampleRateUpdateIntervalMs)
            {
                double elapsedSeconds = intervalSinceLastUpdate / 1000.0;
                double sampleRate = (GSRmtuPacketCount * validSamples) / elapsedSeconds;
                latestGsrSampleRate = sampleRate;

                lastGsrSampleRateUpdate = elapsedMs;
                GSRmtuPacketCount = 0;

                if (GSR_SR.InvokeRequired)
                {
                    GSR_SR.Invoke(new Action(() =>
                    {
                        GSR_SR.Text = $"GSR: {sampleRate:F0}/s";
                    }));
                }
                else
                {
                    GSR_SR.Text = $"GSR: {sampleRate:F0}/s";
                }
            }

            // --- 3️⃣ Parse and push samples into gsrBuffer (like ppgBuffer) ---
            for (int i = 0; i < validSamples; i++)
            {
                int offset = i * sampleSize;

                float GSR = BitConverter.ToSingle(data, offset);
                float gsrMean = BitConverter.ToSingle(data, offset + 4);
                float timestamp = BitConverter.ToSingle(data, offset + 8);
                ushort sampleCount = BitConverter.ToUInt16(data, offset + 12);

                // Add directly to the shared buffer
                gsrBuffer.Add((GSR, gsrMean, timestamp));

                //consoleForm.AppendMessage($"GSR: {gsrMean}.", Color.Red);


                Thread.Sleep(1); // Delay for 2000 milliseconds (2 seconds)
                UpdateGSRPlot(gsrMean);


                /*consoleForm.AppendMessage(
                    $"Timestamp: {timestamp:F4}, Count: {sampleCount}",
                    Color.Blue
                );*/

                // Optional: maintain a fixed-size rolling buffer (like PPG)
                if (gsrBuffer.Count > 200)
                {
                    gsrBuffer.RemoveRange(0, gsrBuffer.Count - 200);
                }

                // --- 4️⃣ Optional CSV logging ---
                if (isRecording && dataWriter != null)
                {
                    double utcSeconds = (DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds;
                    string row = $"{GSR:F6},{gsrMean:F6},{timestamp:F4}";
                    gsrWriter.WriteLine(row);
                }
            }
        }


        private void HandleGSRNotification(byte[] data)
        {
            //consoleForm.AppendMessage($"Received GSR Data Length: {data.Length}", Color.Yellow);

            if (data.Length > 1)
            {

                // Print the received byte array (first 4 bytes) in hexadecimal format
                string receivedBytesHex = BitConverter.ToString(data.Take(4).ToArray()); // Converts first 4 bytes to hex string
                //consoleForm.AppendMessage($"Received bytes array (in hex) for GSR: {receivedBytesHex}", Color.Gray);

                // Reconstruct GSR_Last from the 4 bytes
                float GSR_Last = BitConverter.ToSingle(data, 0);  // Temperature is represented by the first 4 bytes

                // Print the reconstructed GSR value
                //consoleForm.AppendMessage($"GSR Value: {GSR_Last}", Color.Green);

                // Optionally, plot the GSR value
                UpdateGSRPlot(GSR_Last);


                
                if (isRecording && gsrWriter != null)
                {
                    double utcSeconds = (DateTime.UtcNow - new DateTime(1970, 1, 1)).TotalSeconds;
                    string row = $"{GSR_Last:F7},{utcSeconds:F6}";
                    gsrWriter.WriteLine(row);
                }
            }
            else
            {
                consoleForm.AppendMessage("Invalid data length for GSR Last value.", Color.Red);
            }
        }
        

        // Example handler for battery level
        private void HandleBatteryLevelNotification(byte[] data)
        {
            if (data.Length > 0)
            {
                int batteryLevel = data[0]; // Assuming first byte is battery level
                //int batteryCurrent = data[1]; // Assuming first byte is battery level
                int batteryVoltage = data[3]; // Assuming first byte is battery level

                int batteryCurrent = BitConverter.ToInt16(data, 1);  // Treat as signed 32-bit


                //consoleForm.AppendMessage($"Battery Level: {batteryLevel}%", Color.Green);

                //uint batteryCurrent = BitConverter.ToUInt32(data, 2); // Extract as uint32 starting from index 2

                //consoleForm.AppendMessage($"Battery Current: {batteryCurrent}%", Color.Green);


                if (BATT_LVL.InvokeRequired)  // Check if we're on the UI thread
                {
                    // Use Invoke to update the label on the UI thread
                    BATT_LVL.Invoke(new Action(() =>
                    {
                        BATT_LVL.Text = $"{batteryLevel:F0} %";  // Update GSR_SR label with the sample rate value
                    }));
                }

                if (BATT_CUR.InvokeRequired)  // Check if we're on the UI thread
                {
                    // Use Invoke to update the label on the UI thread
                    BATT_CUR.Invoke(new Action(() =>
                    {
                        BATT_CUR.Text = $"{batteryCurrent:F0} mA";  // Update GSR_SR label with the sample rate value
                    }));
                }

                if (BATT_VLT.InvokeRequired)  // Check if we're on the UI thread
                {
                    // Use Invoke to update the label on the UI thread
                    BATT_VLT.Invoke(new Action(() =>
                    {
                        BATT_VLT.Text = $"{batteryVoltage / 0.05 :F0} mV";  // Update GSR_SR label with the sample rate value
                    }));
                }

            }
            else
            {
                consoleForm.AppendMessage("Invalid battery level data.", Color.Red);
            }
        }





        /*private async Task Subscribe(BluetoothDevice selectedDevice)
        {
            try
            {
                // Ensure the device is connected
                if (!selectedDevice.Gatt.IsConnected)
                {
                    consoleForm.AppendMessage("Device is not connected. Unable to subscribe to services.", Color.Red);
                    return;
                }

                // Clear the ListView to avoid showing old data
                ServicesListview.Items.Clear();


                // Retrieve and print all available services
                consoleForm.AppendMessage("Retrieving services...", Color.Yellow);
                var services = await selectedDevice.Gatt.GetPrimaryServicesAsync();

                if (!services.Any())
                {
                    consoleForm.AppendMessage("No services found on the device.", Color.Gray);
                    return;
                }

                consoleForm.AppendMessage("Available services:", Color.Green);
                bool serviceFound = false;

                foreach (var service in services)
                {
                    string serviceName = service.Uuid.ToString();
                    consoleForm.AppendMessage($"Service: {serviceName}", Color.Green);
                    consoleForm.AppendMessage($"Service UUID: {service.Uuid}", Color.Cyan);

                    // Add the service name to the ServicesListview
                    ListViewItem serviceItem = new ListViewItem(serviceName); // First column: Service Name
                    serviceItem.SubItems.Add(service.Uuid.ToString());        // Second column: UUID
                    ServicesListview.Items.Add(serviceItem);

                    // Check for the PPG service (UUID: 180D) or process the desired service
                    if (!serviceName.Contains("180D")) continue;

                    serviceFound = true;
                    consoleForm.AppendMessage("Found PPG service. Subscribing...", Color.Green);

                    // Retrieve the characteristics of the PPG service
                    var characteristics = await service.GetCharacteristicsAsync();
                    if (!characteristics.Any())
                    {
                        consoleForm.AppendMessage("No characteristics found in the service.", Color.Red);
                        continue;
                    }

                    bool notificationSubscribed = false;

                    foreach (var characteristic in characteristics)
                    {
                        consoleForm.AppendMessage($"Characteristic UUID: {characteristic.Uuid} - Properties: {characteristic.Properties}", Color.Cyan);

                        // Enable CCCD (Client Characteristic Configuration Descriptor)
                        try
                        {
                            var descriptors = await characteristic.GetDescriptorsAsync();
                            foreach (var descriptor in descriptors)
                            {
                                if (descriptor.Uuid == GattDescriptorUuids.ClientCharacteristicConfiguration)
                                {
                                    await descriptor.WriteValueAsync(new byte[] { 0x01, 0x00 }); // Enable notifications
                                    consoleForm.AppendMessage("CCCD written successfully.", Color.Green);
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            consoleForm.AppendMessage($"Error writing to CCCD: {ex.Message}", Color.Red);
                            continue; // Skip to the next characteristic
                        }

                        // Check if the characteristic supports notifications
                        if (!characteristic.Properties.HasFlag(GattCharacteristicProperties.Notify)) continue;

                        consoleForm.AppendMessage("Characteristic supports notifications. Subscribing...", Color.Green);

                        try
                        {
                            // Start notifications
                            await characteristic.StartNotificationsAsync();
                            characteristic.CharacteristicValueChanged += OnValueChanged;

                            consoleForm.AppendMessage("Subscribed to PPG notifications.", Color.Green);
                            notificationSubscribed = true;
                            try
                            {
                                var value = await characteristic.ReadValueAsync();
                                // Check if the returned value is null
                                if (value == null || value.Length == 0)
                                {
                                    consoleForm.AppendMessage("Characteristic value is null or empty.", Color.Red);
                                    return;
                                }

                                var data = value.ToArray(); // Convert the buffer to a byte array

                                consoleForm.AppendMessage($"Characteristic Value: {BitConverter.ToString(data)}", Color.Green);
                            }
                            catch (Exception ex)
                            {
                                consoleForm.AppendMessage($"Error reading value: {ex.Message}", Color.Red);
                            }
                        }
                        catch (Exception subscriptionEx)
                        {
                            consoleForm.AppendMessage($"Error subscribing to notifications: {subscriptionEx.Message}", Color.Red);
                        }
                    }

                    if (!notificationSubscribed)
                    {
                        consoleForm.AppendMessage("No characteristics found that support notifications in the PPG service.", Color.Red);
                    }
                }

                if (!serviceFound)
                {
                    consoleForm.AppendMessage("PPG service not found.", Color.Gray);
                }

                // Check PPG checkbox status
                bool isPPGChecked = PPG_CHECKBOX.Checked;
                AppendToConsole(
                    isPPGChecked
                        ? "PPG checkbox is checked. Ensuring PPG subscription."
                        : "PPG checkbox is not checked. Skipping PPG service subscription.",
                    isPPGChecked ? DrawingColor.Yellow : DrawingColor.Gray
                );
            }
            catch (Exception ex)
            {
                consoleForm.AppendMessage($"Error subscribing to services: {ex.Message}", Color.Red);
            }
        }*/


        private async void ServicesListview_MouseClick(object sender, MouseEventArgs e)
        {
            if (ServicesListview.SelectedItems.Count == 0) return;

            var selectedItem = ServicesListview.SelectedItems[0];

            // Get the service UUID and name from the first row
            string serviceUuid = selectedItem.SubItems[0].Text;  // First column: Service UUID
            string serviceName = selectedItem.SubItems[1].Text;  // Second column: Service Name
            string characteristicUuid = selectedItem.SubItems[2].Text;  // Third column: Characteristic UUID
            string characteristicMode = selectedItem.SubItems[3].Text;  // Fourth column: Characteristic Mode

            // If the service UUID is empty, it means this row is for a characteristic
            if (string.IsNullOrEmpty(serviceUuid))
            {
                // Retrieve the Service UUID from the 5th column (hidden column)
                serviceUuid = selectedItem.SubItems.Count > 4 ? selectedItem.SubItems[4].Text : "";

                if (string.IsNullOrEmpty(serviceUuid))
                {
                    consoleForm.AppendMessage("Failed to retrieve the Service UUID for the selected characteristic.", Color.Red);
                    return;
                }
            }

            // Display the selected item in the console (or handle the click however you like)
            consoleForm.AppendMessage($"Clicked on characteristic {characteristicUuid} (Service: {serviceUuid}, Mode: {characteristicMode})", Color.Yellow);

            // Now you can call the method to handle the clicked characteristic, e.g., reading its value or subscribing to it.
            await HandleCharacteristicClick(serviceUuid, characteristicUuid);
        }


        private async Task HandleCharacteristicClick(string serviceUuid, string characteristicUuid)
        {
            // Ensure the device is connected
            if (selectedDevice == null || !selectedDevice.Gatt.IsConnected)
            {
                consoleForm.AppendMessage("Device is not connected or selected device is unavailable.", Color.Red);
                return;
            }

            // Retrieve all primary services from the device
            var services = await selectedDevice.Gatt.GetPrimaryServicesAsync();
            var selectedService = services.FirstOrDefault(s => s.Uuid.ToString() == serviceUuid);

            if (selectedService == null)
            {
                consoleForm.AppendMessage($"Service with UUID {serviceUuid} not found.", Color.Red);
                return;
            }

            // Retrieve the characteristics of the selected service
            var characteristics = await selectedService.GetCharacteristicsAsync();
            var selectedCharacteristic = characteristics.FirstOrDefault(c => c.Uuid.ToString() == characteristicUuid);

            if (selectedCharacteristic == null)
            {
                consoleForm.AppendMessage($"Characteristic with UUID {characteristicUuid} not found in the service.", Color.Red);
                return;
            }

            // Check if the characteristic supports notifications
            if (selectedCharacteristic.Properties.HasFlag(GattCharacteristicProperties.Notify))
            {
                // Subscribe to notifications for the characteristic
                try
                {
                    // Start notifications
                    await selectedCharacteristic.StartNotificationsAsync();
                    selectedCharacteristic.CharacteristicValueChanged += OnValueChanged;

                    consoleForm.AppendMessage("Subscribed to PPG notifications.", Color.Green);
                    notificationSubscribed = true;
                    try
                    {
                        var value = await selectedCharacteristic.ReadValueAsync();
                        // Check if the returned value is null
                        if (value == null || value.Length == 0)
                        {
                            consoleForm.AppendMessage("Characteristic value is null or empty.", Color.Red);
                            return;
                        }

                        var data = value.ToArray(); // Convert the buffer to a byte array
                        consoleForm.AppendMessage($"Characteristic Value: {BitConverter.ToString(data)}", Color.Green);
                    }
                    catch (Exception ex)
                    {
                        consoleForm.AppendMessage($"Error reading value: {ex.Message}", Color.Red);
                    }
                }
                catch (Exception subscriptionEx)
                {
                    consoleForm.AppendMessage($"Error subscribing to notifications: {subscriptionEx.Message}", Color.Red);
                }
            }
            else if (selectedCharacteristic.Properties.HasFlag(GattCharacteristicProperties.Read) ||
             selectedCharacteristic.Properties.HasFlag(GattCharacteristicProperties.WriteWithoutResponse))
            {
                // If the characteristic supports Write or WriteWithoutResponse, send a byte value
                try
                {
                    byte[] valueToWrite = new byte[]
                    {
                        0x02, 0x01, 0x04, 0x03, 0x06, 0x05, 0x08, 0x07, // Magic Word (8 bytes)
                        0x08,                                           // Marker (1 byte)
                        0x05                                            // Request (1 byte) -> Clear Flash
                    };
                    await selectedCharacteristic.WriteValueWithoutResponseAsync(valueToWrite);

                    consoleForm.AppendMessage("Value 0x01 successfully written to the characteristic.", Color.Green);
                }
                catch (Exception writeEx)
                {
                    consoleForm.AppendMessage($"Error writing value to characteristic: {writeEx.Message}", Color.Red);
                }
            }
            else
            {
                // Read the characteristic value (if notifications aren't available)
                // await ReadCharacteristicValue(selectedCharacteristic);
            }
        }


        private void HandleMetricAction(string metricName, bool enable)
        {

            switch (metricName)
            {

                case "HR": // Heart Rate
                    break;

                case "PPG": // Photoplethysmogram
                    PPG_Label.Enabled = enable;
                    HR_Label.Enabled = enable;   // Enable or disable the label

                    break;

                case "GSR": // Galvanic Skin Response
                    GSR_Label.Enabled = enable;

                    break;

                case "Temperature": // Galvanic Skin Response
                    Temp_Label.Enabled = enable;
                    break;

                case "Battery Level": // Galvanic Skin Response
                    Batt_Label.Enabled = enable;
                    break;

                case "IMU": // Galvanic Skin Response
                    IMU_Label.Enabled = enable;
                    break;

                case "Activity": // Galvanic Skin Response
                    Pedo_Label.Enabled = enable;
                    Activity_Label.Enabled = enable;

                    break;

                // Add more metrics as needed
                default:
                    consoleForm.AppendMessage($"No action defined for metric '{metricName}'.", Color.Yellow);
                    break;
            }
        }


        private async Task Subscribe(BluetoothDevice selectedDevice)
        {
            try
            {
                discoveredMetrics.Clear();
                BleDataStore.ServiceCharacteristics.Clear();


                // Ensure the device is connected
                if (!selectedDevice.Gatt.IsConnected)
                {
                    consoleForm.AppendMessage("Device is not connected. Unable to subscribe to services.", Color.Red);
                    return;
                }

                // Clear the ListView to avoid showing old data
                ServicesListview.Items.Clear();
                ServicesListview.Visible = true;

                // Define columns
                ServicesListview.Columns.Clear();
                ServicesListview.Columns.Add("Service Name", 50);
                ServicesListview.Columns.Add("Service UUID", 50);
                ServicesListview.Columns.Add("Characteristic UUID", 50);
                ServicesListview.Columns.Add("Properties", 50);


                // Retrieve and print all available services
                consoleForm.AppendMessage("Retrieving services...", Color.Yellow);
                var services = await selectedDevice.Gatt.GetPrimaryServicesAsync();

                if (!services.Any())
                {
                    consoleForm.AppendMessage("No services found on the device.", Color.Gray);
                    return;
                }

                consoleForm.AppendMessage("Available services:", Color.Green);

                foreach (var service in services)
                {
                    string serviceName = service.Uuid.ToString();
                    consoleForm.AppendMessage($"Service: {serviceName}", Color.Green);
                    consoleForm.AppendMessage($"Service UUID: {service.Uuid}", Color.Cyan);

                    // Add the service information to the ListView
                    ListViewItem serviceItem = new ListViewItem(serviceName); // First column: Service Name
                    serviceItem.SubItems.Add(service.Uuid.ToString());        // Second column: UUID
                    serviceItem.SubItems.Add("");                            // Third column: Leave blank for service
                    serviceItem.SubItems.Add("");                            // Fourth column: Leave blank for service
                    serviceItem.SubItems.Add(service.Uuid.ToString());        // Fifth column (hidden): Service UUID for reference
                    ServicesListview.Items.Add(serviceItem);


                    // Add services to the gloabl storage for access withing the BLE analyser
                    BleDataStore.ServiceCharacteristics.Add(new BleServiceCharacteristic
                    {
                        ServiceName = serviceName,
                        ServiceUuid = service.Uuid.ToString(),
                        CharacteristicUuid = "", // blank for service rows
                        Properties = ""
                    });


                    // Retrieve the characteristics of the service
                    var characteristics = await service.GetCharacteristicsAsync();

                    if (!characteristics.Any())
                    {
                        consoleForm.AppendMessage("No characteristics found in the service.", Color.Red);
                        continue;
                    }




                    foreach (var characteristic in characteristics)
                    {

                        string serviceUuid = NormalizeUuid(service.Uuid.ToString());
                        string charUuid = NormalizeUuid(characteristic.Uuid.ToString());

                        var match = characteristicHandlers.Keys
                            .FirstOrDefault(k => k.serviceUuid == serviceUuid && k.characteristicUuid == charUuid);


                        if (characteristicHandlers.TryGetValue((serviceUuid, charUuid), out var entry))
                        {
                            var (charName, handler) = entry;  // Deconstruct the tuple
                            discoveredMetrics.Add(charName);

                            consoleForm.AppendMessage(
                                $"Discovered Metric: {charName} (Service {serviceUuid}, Char {charUuid})",
                                Color.Green
                            );
                        }

                        consoleForm.AppendMessage($"Characteristic UUID: {characteristic.Uuid} - Properties: {characteristic.Properties}", Color.Cyan);

                        // Determine the mode (e.g., Notify, Write)
                        string mode = "";
                        if (characteristic.Properties.HasFlag(GattCharacteristicProperties.Notify)) mode += "Notify ";
                        if (characteristic.Properties.HasFlag(GattCharacteristicProperties.Write)) mode += "Write ";
                        if (characteristic.Properties.HasFlag(GattCharacteristicProperties.Read)) mode += "Read ";
                        if (characteristic.Properties.HasFlag(GattCharacteristicProperties.Indicate)) mode += "Indicate";

                        // Add the characteristic information to the ListView
                        ListViewItem characteristicItem = new ListViewItem("");                // Leave first column blank
                        characteristicItem.SubItems.Add("");                                   // Leave second column blank
                        characteristicItem.SubItems.Add(characteristic.Uuid.ToString());      // Third column: Characteristic UUID
                        characteristicItem.SubItems.Add(mode.Trim());                         // Fourth column: Mode
                        characteristicItem.SubItems.Add(service.Uuid.ToString());             // Fifth column (hidden): Service UUID for reference
                        ServicesListview.Items.Add(characteristicItem);

                        // Add characteristic to the global container for access witing the BLE analyser
                        BleDataStore.ServiceCharacteristics.Add(new BleServiceCharacteristic
                        {
                            ServiceName = "", // optional
                            ServiceUuid = service.Uuid.ToString(),
                            CharacteristicUuid = characteristic.Uuid.ToString(),
                            Properties = mode.Trim()
                        });


                        // Subscribe to notifications for the 0xFE41 characteristic
                        if (characteristic.Uuid.ToString() == "FE41" && characteristic.Properties.HasFlag(GattCharacteristicProperties.Notify))
                        {
                            await SubscribeToCharacteristicNotifications(characteristic);
                        }
                    }
                }

                if (discoveredMetrics.Any())
                {
                    Plotter.Enabled = true;

                    string metricsList = string.Join(", ", discoveredMetrics.Distinct());
                    ShowFloatingMessage($"Available Metrics: {metricsList}", Color.LightBlue);
                    consoleForm.AppendMessage($"Available Metrics: {metricsList}", Color.Cyan);
                    foreach (var metric in discoveredMetrics.Distinct())
                    {
                        HandleMetricAction(metric, true);  // Enable the label for each discovered metric
                    }
                }
                else
                {
                    ShowFloatingMessage("No known metrics found.", Color.Yellow);
                }


            }
            catch (Exception ex)
            {
                consoleForm.AppendMessage($"Error subscribing to services: {ex.Message}", Color.Red);
            }
        }


        private string NormalizeUuid(string uuid)
        {
            uuid = uuid.ToUpperInvariant();

            // If full 128-bit Bluetooth base UUID, extract the 16-bit part
            if (uuid.Length == 36 && uuid.StartsWith("0000") && uuid.EndsWith("-0000-1000-8000-00805F9B34FB"))
                return uuid.Substring(4, 4);

            return uuid; // short form already
        }


        private string GetCharacteristicName(string serviceUuid, string charUuid)
        {
            if (characteristicHandlers.TryGetValue((serviceUuid, charUuid), out var entry))
            {
                var (charName, handler) = entry; // Deconstruct the tuple
                return charName;
            }

            return "Unknown";
        }


        private async Task SubscribeToCharacteristicNotifications(GattCharacteristic characteristic)
        {
            try
            {
                // Start notifications for the characteristic
                await characteristic.StartNotificationsAsync();
                characteristic.CharacteristicValueChanged += OnValueChanged;

                consoleForm.AppendMessage($"Subscribed to notifications for characteristic {characteristic.Uuid}.", Color.Green);
            }
            catch (Exception ex)
            {
                consoleForm.AppendMessage($"Error subscribing to notifications for characteristic {characteristic.Uuid}: {ex.Message}", Color.Red);
            }
        }


        /*private void Sync_Click(object sender, EventArgs e)
        {
            consoleForm.AppendMessage("Syncrosiing the Wearable", Color.Red);

            if (serialPort != null && serialPort.IsOpen)
            {
                try
                {
                    // 1. Define the magic word sequence
                    byte[] magicWord = { 7, 8, 5, 6, 3, 4, 1, 2 };

                    // Send each byte in the magic word sequence
                    foreach (byte num in magicWord)
                    {
                        serialPort.Write(new byte[] { num }, 0, 1); // Send the byte
                        consoleForm.AppendMessage($"Sent magic word byte: {num}", Color.Black);
                    }

                    // 2. Get the current UTC time
                    DateTime utcNow = DateTime.UtcNow;

                    // 3. Calculate the number of seconds since the Unix epoch (1970-01-01)
                    DateTime unixEpoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
                    uint utcTime = (uint)(utcNow - unixEpoch).TotalSeconds;

                    // 4. Convert the UTC time (uint32) to a string
                    string utcTimeString = utcTime.ToString();

                    // Send the UTC time as a string (each character will be sent as a byte)
                    //serialPort.Write(System.Text.Encoding.ASCII.GetBytes(utcTimeString), 0, utcTimeString.Length);
                    serialPort.Write(utcTimeString);
                    consoleForm.AppendMessage($"Sent UTC time as string: {utcTimeString}", Color.Black);

                    // 5. Define the request (string "Tim")
                    string request = "Tim";

                    // Send the request
                    serialPort.Write("Tim");
                    consoleForm.AppendMessage($"Sent request: {request}", Color.Black);
                }
                catch (Exception ex)
                {
                    consoleForm.AppendMessage($"Error: {ex.Message}", Color.Red);
                }
            }
        }*/

        private async void Sync_Click(object sender, EventArgs e)
        {
            consoleForm.AppendMessage("Synchronizing the Wearable", Color.Red);
            consoleForm.AppendMessage("Synchronizing the Wearable", Color.White);


            if (serialPort != null && serialPort.IsOpen)
            {
                try
                {
                    // Define the magic word sequence
                    byte[] magicWord = { 7, 8, 5, 6, 3, 4, 1, 2 };

                    // Send each byte in the magic word
                    foreach (byte num in magicWord)
                    {
                        serialPort.Write(new byte[] { num }, 0, 1);
                        consoleForm.AppendMessage($"Sent magic word byte: {num}", Color.Black);
                        consoleForm.AppendMessage($"Sent magic word byte: {num}", Color.White);

                    }

                    // Send UTC time as string
                    DateTime utcNow = DateTime.UtcNow;
                    DateTime unixEpoch = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
                    uint utcTime = (uint)(utcNow - unixEpoch).TotalSeconds;
                    string utcTimeString = utcTime.ToString();

                    serialPort.Write(utcTimeString);
                    consoleForm.AppendMessage($"Sent UTC time as string: {utcTimeString}", Color.Black);
                    consoleForm.AppendMessage($"Sent UTC time as string: {utcTimeString}", Color.White);


                    // Send the request "Tim"
                    serialPort.Write("Tim");
                    consoleForm.AppendMessage("Sent request: Tim", Color.Black);
                    consoleForm.AppendMessage("Sent request: Time", Color.White);

                }
                catch (Exception ex)
                {
                    consoleForm.AppendMessage($"Error: {ex.Message}", Color.Red);
                    consoleForm.AppendMessage($"Error: {ex.Message}", Color.Red);

                }
            }
            else
            {
                consoleForm.AppendMessage("Serial port is not open. Trying BLE...", Color.Black);
                consoleForm.AppendMessage("Serial port is not open. Trying BLE...", Color.Yellow);

                if (selectedDevice != null && selectedDevice.Gatt.IsConnected)
                {
                    try
                    {
                        var services = await selectedDevice.Gatt.GetPrimaryServicesAsync();
                        var service = services.FirstOrDefault(s => s.Uuid.ToString() == "FE40");

                        if (service == null)
                        {
                            consoleForm.AppendMessage("Service 0xFE40 not found.", Color.Red);
                            consoleForm.AppendMessage("Service 0xFE40 not found.", Color.Red);

                            return;
                        }

                        var characteristics = await service.GetCharacteristicsAsync();
                        var characteristic = characteristics.FirstOrDefault(c => c.Uuid.ToString() == "FE43");

                        if (characteristic == null)
                        {
                            consoleForm.AppendMessage("Characteristic 0xFE43 not found.", Color.Red);
                            consoleForm.AppendMessage("Characteristic 0xFE43 not found.", Color.Red);

                            return;
                        }


                        // Send UTC time as string
                        DateTime utcNow = DateTime.UtcNow;
                        DateTime unixEpoch = new DateTime(2025, 1, 1, 0, 0, 0, DateTimeKind.Utc);
                        uint utcTime = (uint)(utcNow - unixEpoch).TotalSeconds;

                        //Decompose into 4 bytes (big-endian)
                        byte[] utcBytes = BitConverter.GetBytes(utcTime);

                        byte V1 = utcBytes[0];
                        byte V2 = utcBytes[1];
                        byte V3 = utcBytes[2];
                        byte V4 = utcBytes[3];


                        // Construct the value to write
                        byte[] valueToWrite = new byte[]
                        {
                            0x07, 0x08, 0x05, 0x06, 0x03, 0x04, 0x01, 0x02, // Magic Word (8 bytes) 
                            0x00,                                           // Marker (1 byte) 
                            0x15,                                            // Request (1 byte) for Print
                            V1, V2, V3, V4                                  // UTC Time bytes
                        };

                        await characteristic.WriteValueWithoutResponseAsync(valueToWrite);
                        consoleForm.AppendMessage("BLE Print request sent successfully.", Color.Green);
                        consoleForm.AppendMessage("BLE Print request sent successfully.", Color.White);

                    }
                    catch (Exception ex)
                    {
                        consoleForm.AppendMessage($"Error sending data via BLE: {ex.Message}", Color.Red);
                        consoleForm.AppendMessage($"Error sending data via BLE: {ex.Message}", Color.White);

                    }
                }
                else
                {
                    consoleForm.AppendMessage("BLE device is not connected. Please connect to a BLE device or serial port first.", Color.Red);
                    consoleForm.AppendMessage("BLE device is not connected. Please connect to a BLE device or serial port first.", Color.Red);

                    MessageBox.Show("Neither serial port nor BLE is connected. Please connect first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }



        private async Task Clear_Flash()
        {
            if (serialPort != null && serialPort.IsOpen)
            {
                try
                {
                    // Define the sequence of bytes to send
                    byte[] sequence = { 2, 1, 4, 3, 6, 5, 8, 7 };

                    // Send each byte in the sequence
                    foreach (byte num in sequence)
                    {
                        serialPort.Write(new byte[] { num }, 0, 1); // Send the byte
                    }

                    // Send "ALL" as bytes
                    serialPort.Write("ALL");
                    consoleForm.AppendMessage("Sent: ALL", Color.Black);

                    // Send "RST" as bytes
                    serialPort.Write("CLR");
                    consoleForm.AppendMessage("Sent: CLR", Color.Black);

                }
                catch (Exception ex)
                {
                    consoleForm.AppendMessage($"Error: {ex.Message}", Color.Black);
                    MessageBox.Show($"Error sending CLR command: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                consoleForm.AppendMessage("Serial port is not open. Checking BLE connection...", Color.Black);

                // Check if BLE is connected
                if (selectedDevice != null && selectedDevice.Gatt.IsConnected)
                {
                    try
                    {
                        // Retrieve the service and characteristic
                        var services = await selectedDevice.Gatt.GetPrimaryServicesAsync();
                        var service = services.FirstOrDefault(s => s.Uuid.ToString() == "FE40");

                        if (service == null)
                        {
                            consoleForm.AppendMessage("Service 0xFE40 not found.", Color.Red);
                            return;
                        }

                        var characteristics = await service.GetCharacteristicsAsync();
                        var characteristic = characteristics.FirstOrDefault(c => c.Uuid.ToString() == "FE43");

                        if (characteristic == null)
                        {
                            consoleForm.AppendMessage("Characteristic 0xFE43 not found.", Color.Red);
                            return;
                        }

                        // Construct the value to write
                        byte[] valueToWrite = new byte[]
                        {
                            0x02, 0x01, 0x04, 0x03, 0x06, 0x05, 0x08, 0x07, // Magic Word (8 bytes)
                            0x15,                                           // Marker (1 byte)
                            0x02                                          // Request (1 byte) for Falsh clear
                        };

                        // Send the value via BLE
                        await characteristic.WriteValueWithoutResponseAsync(valueToWrite);

                        consoleForm.AppendMessage("Data successfully written to BLE characteristic.", Color.Green);


                    }
                    catch (Exception ex)
                    {
                        consoleForm.AppendMessage($"Error sending data via BLE: {ex.Message}", Color.Red);
                    }
                }
                else
                {
                    consoleForm.AppendMessage("BLE device is not connected. Please connect to a BLE device or serial port first.", Color.Red);
                    MessageBox.Show("Neither serial port nor BLE is connected. Please connect first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
        private void FLASH_CLEAR_Click(object sender, EventArgs e)
        {
            Clear_Flash();
        }


        private async Task Start_Device()
        {
            if (serialPort != null && serialPort.IsOpen)
            {
                try
                {
                    // Define the sequence of bytes to send
                    byte[] sequence = { 2, 1, 4, 3, 6, 5, 8, 7 };

                    // Send each byte in the sequence
                    foreach (byte num in sequence)
                    {
                        serialPort.Write(new byte[] { num }, 0, 1); // Send the byte
                    }

                    // Send "ALL" as bytes
                    serialPort.Write("ALL");
                    consoleForm.AppendMessage("Sent: ALL", Color.Black);

                    // Send "RST" as bytes
                    serialPort.Write("STR");
                    consoleForm.AppendMessage("Sent: CLR", Color.Black);

                }
                catch (Exception ex)
                {
                    consoleForm.AppendMessage($"Error: {ex.Message}", Color.Black);
                    MessageBox.Show($"Error sending CLR command: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                consoleForm.AppendMessage("Serial port is not open. Checking BLE connection...", Color.Black);

                // Check if BLE is connected
                if (selectedDevice != null && selectedDevice.Gatt.IsConnected)
                {
                    try
                    {
                        // Retrieve the service and characteristic
                        var services = await selectedDevice.Gatt.GetPrimaryServicesAsync();
                        var service = services.FirstOrDefault(s => s.Uuid.ToString() == "FE40");

                        if (service == null)
                        {
                            consoleForm.AppendMessage("Service 0xFE40 not found.", Color.Red);
                            return;
                        }

                        var characteristics = await service.GetCharacteristicsAsync();
                        var characteristic = characteristics.FirstOrDefault(c => c.Uuid.ToString() == "FE43");

                        if (characteristic == null)
                        {
                            consoleForm.AppendMessage("Characteristic 0xFE43 not found.", Color.Red);
                            return;
                        }

                        // Construct the value to write
                        byte[] valueToWrite = new byte[]
                        {
                            0x02, 0x01, 0x04, 0x03, 0x06, 0x05, 0x08, 0x07, // Magic Word (8 bytes)
                            0x00,                                           // Marker (1 byte)
                            0x09                                          // Request (1 byte) for Start the device
                        };

                        // Send the value via BLE
                        await characteristic.WriteValueWithoutResponseAsync(valueToWrite);

                        consoleForm.AppendMessage("Data successfully written to BLE characteristic.", Color.Green);


                    }
                    catch (Exception ex)
                    {
                        consoleForm.AppendMessage($"Error sending data via BLE: {ex.Message}", Color.Red);
                    }
                }
                else
                {
                    consoleForm.AppendMessage("BLE device is not connected. Please connect to a BLE device or serial port first.", Color.Red);
                    MessageBox.Show("Neither serial port nor BLE is connected. Please connect first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }


        private async Task Off_Record()
        {
            if (serialPort != null && serialPort.IsOpen)
            {
                try
                {
                    // Define the sequence of bytes to send
                    byte[] sequence = { 2, 1, 4, 3, 6, 5, 8, 7 };

                    // Send each byte in the sequence
                    foreach (byte num in sequence)
                    {
                        serialPort.Write(new byte[] { num }, 0, 1); // Send the byte
                    }

                    // Send "ALL" as bytes
                    serialPort.Write("ALL");
                    consoleForm.AppendMessage("Sent: ALL", Color.Black);

                    // Send "RST" as bytes
                    serialPort.Write("OFR");
                    consoleForm.AppendMessage("Sent: CLR", Color.Black);

                }
                catch (Exception ex)
                {
                    consoleForm.AppendMessage($"Error: {ex.Message}", Color.Black);
                    MessageBox.Show($"Error sending CLR command: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                consoleForm.AppendMessage("Serial port is not open. Checking BLE connection...", Color.Black);

                // Check if BLE is connected
                if (selectedDevice != null && selectedDevice.Gatt.IsConnected)
                {
                    try
                    {
                        // Retrieve the service and characteristic
                        var services = await selectedDevice.Gatt.GetPrimaryServicesAsync();
                        var service = services.FirstOrDefault(s => s.Uuid.ToString() == "FE40");

                        if (service == null)
                        {
                            consoleForm.AppendMessage("Service 0xFE40 not found.", Color.Red);
                            return;
                        }

                        var characteristics = await service.GetCharacteristicsAsync();
                        var characteristic = characteristics.FirstOrDefault(c => c.Uuid.ToString() == "FE43");

                        if (characteristic == null)
                        {
                            consoleForm.AppendMessage("Characteristic 0xFE43 not found.", Color.Red);
                            return;
                        }

                        string marker = CalculateMarker();  // Example: "032"
                        byte markerByte = byte.Parse(marker);  // Converts "032" to byte 32

                        // Construct the value to write
                        byte[] valueToWrite = new byte[]
                        {
                            0x02, 0x01, 0x04, 0x03, 0x06, 0x05, 0x08, 0x07, // Magic Word (8 bytes)
                            markerByte,                                           // Marker (1 byte)
                            0x0b                                            // Request (1 byte) for Start the device
                        };

                        // Send the value via BLE
                        await characteristic.WriteValueWithoutResponseAsync(valueToWrite);
                        consoleForm.AppendMessage("Data successfully written to BLE characteristic.", Color.Green);

                    }
                    catch (Exception ex)
                    {
                        consoleForm.AppendMessage($"Error sending data via BLE: {ex.Message}", Color.Red);
                    }
                }
                else
                {
                    consoleForm.AppendMessage("BLE device is not connected. Please connect to a BLE device or serial port first.", Color.Red);
                    MessageBox.Show("Neither serial port nor BLE is connected. Please connect first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }


        public async Task Manifest_Request()
        {
            if (serialPort != null && serialPort.IsOpen)
            {
                try
                {
                    // Define the sequence of bytes to send
                    byte[] sequence = { 2, 1, 4, 3, 6, 5, 8, 7 };

                    // Send each byte in the sequence
                    foreach (byte num in sequence)
                    {
                        serialPort.Write(new byte[] { num }, 0, 1); // Send the byte
                    }

                    // Send "ALL" as bytes
                    serialPort.Write("ALL");
                    consoleForm.AppendMessage("Sent: ALL", Color.Black);

                    // Send "RST" as bytes
                    serialPort.Write("MNF");
                    consoleForm.AppendMessage("Sent: CLR", Color.Black);

                }
                catch (Exception ex)
                {
                    consoleForm.AppendMessage($"Error: {ex.Message}", Color.Black);
                    MessageBox.Show($"Error sending CLR command: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                consoleForm.AppendMessage("Serial port is not open. Checking BLE connection...", Color.Black);

                // Check if BLE is connected
                if (selectedDevice != null && selectedDevice.Gatt.IsConnected)
                {
                    try
                    {
                        // Retrieve the service and characteristic
                        var services = await selectedDevice.Gatt.GetPrimaryServicesAsync();
                        var service = services.FirstOrDefault(s => s.Uuid.ToString() == "FE40");

                        if (service == null)
                        {
                            consoleForm.AppendMessage("Service 0xFE40 not found.", Color.Red);
                            return;
                        }

                        var characteristics = await service.GetCharacteristicsAsync();
                        var characteristic = characteristics.FirstOrDefault(c => c.Uuid.ToString() == "FE43");

                        if (characteristic == null)
                        {
                            consoleForm.AppendMessage("Characteristic 0xFE43 not found.", Color.Red);
                            return;
                        }


                        // Construct the value to write
                        byte[] valueToWrite = new byte[]
                        {
                            0x02, 0x01, 0x04, 0x03, 0x06, 0x05, 0x08, 0x07, // Magic Word (8 bytes)
                            0x00,                                           // Marker (1 byte)
                            0x0d                                            // Request (1 byte) for Start the device
                        };

                        // Send the value via BLE
                        await characteristic.WriteValueWithoutResponseAsync(valueToWrite);
                        consoleForm.AppendMessage("Data successfully written to BLE characteristic.", Color.Green);

                    }
                    catch (Exception ex)
                    {
                        consoleForm.AppendMessage($"Error sending data via BLE: {ex.Message}", Color.Red);
                    }
                }
                else
                {
                    consoleForm.AppendMessage("BLE device is not connected. Please connect to a BLE device or serial port first.", Color.Red);
                    MessageBox.Show("Neither serial port nor BLE is connected. Please connect first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }


        private void Off_Rec_Click(object sender, EventArgs e)
        {
            Off_Record();
        }


        private async Task Show_Map_Form()
        {
            Map mapForm = new Map();
            mapForm.Show();
        }
        private void Map(object sender, EventArgs e)
        {
            Show_Map_Form();
        }


        private void Start_Click(object sender, EventArgs e)
        {
            Start_Device();
        }

        private void button2_Click_4(object sender, EventArgs e)
        {
            Update_Explorere();
        }




        private async Task Location_Request()
        {
            dicMetadata.Clear();

            // Check if the serial port is connected
            if (serialPort != null && serialPort.IsOpen)
            {
                try
                {
                    // Define the sequence of bytes to send
                    byte[] sequence = { 2, 1, 4, 3, 6, 5, 8, 7 };

                    // Send each byte in the sequence
                    foreach (byte num in sequence)
                    {
                        serialPort.Write(new byte[] { num }, 0, 1); // Send the byte
                    }

                    // Send "ALL" as bytes
                    serialPort.Write("ALL");
                    consoleForm.AppendMessage("Sent: ALL", Color.Black);

                    // Send "DIC" as bytes
                    serialPort.Write("LOC");
                    consoleForm.AppendMessage("Sent: DIC", Color.Black);
                }
                catch (Exception ex)
                {
                    consoleForm.AppendMessage($"Error: {ex.Message}", Color.Black);
                    MessageBox.Show($"Error sending data via serial port: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                consoleForm.AppendMessage("Serial port is not open. Checking BLE connection...", Color.Black);

                // Check if BLE is connected
                if (selectedDevice != null && selectedDevice.Gatt.IsConnected)
                {
                    try
                    {
                        // Retrieve the service and characteristic
                        var services = await selectedDevice.Gatt.GetPrimaryServicesAsync();
                        var service = services.FirstOrDefault(s => s.Uuid.ToString() == "FE40");

                        if (service == null)
                        {
                            consoleForm.AppendMessage("Service 0xFE40 not found.", Color.Red);
                            return;
                        }

                        var characteristics = await service.GetCharacteristicsAsync();
                        var characteristic = characteristics.FirstOrDefault(c => c.Uuid.ToString() == "FE43");

                        if (characteristic == null)
                        {
                            consoleForm.AppendMessage("Characteristic 0xFE43 not found.", Color.Red);
                            return;
                        }

                        // Construct the value to write
                        byte[] valueToWrite = new byte[]
                        {
                            0x02, 0x01, 0x04, 0x03, 0x06, 0x05, 0x08, 0x07, // Magic Word (8 bytes)
                            0x00,                                           // Marker (1 byte)
                            0x0c                                           // Request (1 byte)
                        };

                        // Send the value via BLE
                        await characteristic.WriteValueWithoutResponseAsync(valueToWrite);

                        consoleForm.AppendMessage("Data successfully written to BLE characteristic.", Color.Green);


                    }
                    catch (Exception ex)
                    {
                        consoleForm.AppendMessage($"Error sending data via BLE: {ex.Message}", Color.Red);
                    }
                }
                else
                {
                    consoleForm.AppendMessage("BLE device is not connected. Please connect to a BLE device or serial port first.", Color.Red);
                    MessageBox.Show("Neither serial port nor BLE is connected. Please connect first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void Loc_Req_Click(object sender, EventArgs e)
        {
            Location_Request();
        }
        
        private async Task Update_Explorere()
        {
            dicMetadata.Clear();

            // Check if the serial port is connected
            if (serialPort != null && serialPort.IsOpen)
            {
                try
                {
                    // Define the sequence of bytes to send
                    byte[] sequence = { 2, 1, 4, 3, 6, 5, 8, 7 };

                    // Send each byte in the sequence
                    foreach (byte num in sequence)
                    {
                        serialPort.Write(new byte[] { num }, 0, 1); // Send the byte
                    }

                    // Send "ALL" as bytes
                    serialPort.Write("ALL");
                    consoleForm.AppendMessage("Sent: ALL", Color.Black);

                    // Send "DIC" as bytes
                    serialPort.Write("DIC");
                    consoleForm.AppendMessage("Sent: DIC", Color.Black);
                }
                catch (Exception ex)
                {
                    consoleForm.AppendMessage($"Error: {ex.Message}", Color.Black);
                    MessageBox.Show($"Error sending data via serial port: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                consoleForm.AppendMessage("Serial port is not open. Checking BLE connection...", Color.Black);

                // Check if BLE is connected
                if (selectedDevice != null && selectedDevice.Gatt.IsConnected)
                {
                    try
                    {
                        // Retrieve the service and characteristic
                        var services = await selectedDevice.Gatt.GetPrimaryServicesAsync();
                        var service = services.FirstOrDefault(s => s.Uuid.ToString() == "FE40");

                        if (service == null)
                        {
                            consoleForm.AppendMessage("Service 0xFE40 not found.", Color.Red);
                            return;
                        }

                        var characteristics = await service.GetCharacteristicsAsync();
                        var characteristic = characteristics.FirstOrDefault(c => c.Uuid.ToString() == "FE43");

                        if (characteristic == null)
                        {
                            consoleForm.AppendMessage("Characteristic 0xFE43 not found.", Color.Red);
                            return;
                        }

                        // Construct the value to write
                        byte[] valueToWrite = new byte[]
                        {
                            0x02, 0x01, 0x04, 0x03, 0x06, 0x05, 0x08, 0x07, // Magic Word (8 bytes)
                            0x15,                                           // Marker (1 byte)
                            0x07                                           // Request (1 byte)
                        };

                        // Send the value via BLE
                        await characteristic.WriteValueWithoutResponseAsync(valueToWrite);

                        consoleForm.AppendMessage("Data successfully written to BLE characteristic.", Color.Green);


                    }
                    catch (Exception ex)
                    {
                        consoleForm.AppendMessage($"Error sending data via BLE: {ex.Message}", Color.Red);
                    }
                }
                else
                {
                    consoleForm.AppendMessage("BLE device is not connected. Please connect to a BLE device or serial port first.", Color.Red);
                    MessageBox.Show("Neither serial port nor BLE is connected. Please connect first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }


        private async Task Stop_Device()
        {


            if (serialPort != null && serialPort.IsOpen)
            {
                try
                {
                    // Define the sequence of bytes to send
                    byte[] sequence = { 2, 1, 4, 3, 6, 5, 8, 7 };

                    // Send each byte in the sequence
                    foreach (byte num in sequence)
                    {
                        serialPort.Write(new byte[] { num }, 0, 1); // Send the byte
                    }

                    // Send "ALL" as bytes
                    serialPort.Write("ALL");
                    consoleForm.AppendMessage("Sent: ALL", Color.Black);

                    // Send "RST" as bytes
                    serialPort.Write("STP");
                    consoleForm.AppendMessage("Sent: CLR", Color.Black);

                }
                catch (Exception ex)
                {
                    consoleForm.AppendMessage($"Error: {ex.Message}", Color.Black);
                    MessageBox.Show($"Error sending CLR command: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                consoleForm.AppendMessage("Serial port is not open. Checking BLE connection...", Color.Black);

                // Check if BLE is connected
                if (selectedDevice != null && selectedDevice.Gatt.IsConnected)
                {
                    try
                    {
                        // Retrieve the service and characteristic
                        var services = await selectedDevice.Gatt.GetPrimaryServicesAsync();
                        var service = services.FirstOrDefault(s => s.Uuid.ToString() == "FE40");

                        if (service == null)
                        {
                            consoleForm.AppendMessage("Service 0xFE40 not found.", Color.Red);
                            return;
                        }

                        var characteristics = await service.GetCharacteristicsAsync();
                        var characteristic = characteristics.FirstOrDefault(c => c.Uuid.ToString() == "FE43");

                        if (characteristic == null)
                        {
                            consoleForm.AppendMessage("Characteristic 0xFE43 not found.", Color.Red);
                            return;
                        }

                        // Construct the value to write
                        byte[] valueToWrite = new byte[]
                        {
                            0x02, 0x01, 0x04, 0x03, 0x06, 0x05, 0x08, 0x07, // Magic Word (8 bytes)
                            0x00,                                           // Marker (1 byte)
                            0x0a                                          // Request (1 byte) for Start the device
                        };

                        // Send the value via BLE
                        await characteristic.WriteValueWithoutResponseAsync(valueToWrite);

                        consoleForm.AppendMessage("Data successfully written to BLE characteristic.", Color.Green);


                    }
                    catch (Exception ex)
                    {
                        consoleForm.AppendMessage($"Error sending data via BLE: {ex.Message}", Color.Red);
                    }
                }
                else
                {
                    consoleForm.AppendMessage("BLE device is not connected. Please connect to a BLE device or serial port first.", Color.Red);
                    MessageBox.Show("Neither serial port nor BLE is connected. Please connect first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void Stop_Click(object sender, EventArgs e)
        {
            Stop_Device();
            ShowFloatingMessage("Received: OK", Color.Yellow);
            ShowFloatingMessage("Error: Timeout", Color.YellowGreen);
        }



        private void Plot_Dot(object sender, EventArgs e)
        {
            enableDotPlot = !enableDotPlot; // toggle

            if (enableDotPlot)
            {
                Dot_But.BackColor = Color.LightGray;   // very light green when enabled
            }
            else
            {
                Dot_But.BackColor = SystemColors.Control; // reset to default button background
            }
        }

        private void AUC_But_Click(object sender, EventArgs e)
        {
            enableAreaFill = !enableAreaFill; // toggle

            if (enableAreaFill)
            {
                AUC_But.BackColor = Color.LightGray;   // very light green when enabled
            }
            else
            {
                AUC_But.BackColor = SystemColors.Control; // reset to default button background
            }
        }

        private void Interpolation_But_Click(object sender, EventArgs e)
        {
            enableInterpolation = !enableInterpolation;

            if (enableInterpolation)
            {
                Interpolation_But.BackColor = Color.LightGray;   // very light green when enabled
            }
            else
            {
                Interpolation_But.BackColor = SystemColors.Control; // reset to default button background
            }
        }

        private void Autoscale_But_Click(object sender, EventArgs e)
        {
            enableAutoScaleY = !enableAutoScaleY;


            if (enableAutoScaleY)
            {
                Autoscale_But.BackColor = Color.LightGray;   // very light green when enabled
            }
            else
            {
                Autoscale_But.BackColor = SystemColors.Control; // reset to default button background
            }

        }

        private void Marker_But_Click(object sender, EventArgs e)
        {
            enableMarkers = !enableMarkers;

            if (enableMarkers)
            {
                Marker_But.BackColor = Color.LightGray;   // very light green when enabled
            }
            else
            {
                Marker_But.BackColor = SystemColors.Control; // reset to default button background
            }


        }

        private void Smoothing_But_Click(object sender, EventArgs e)
        {
            enableSmoothing = !enableSmoothing;

            if (enableSmoothing)
            {
                Smooting_But.BackColor = Color.LightGray;   // very light green when enabled
            }
            else
            {
                Smooting_But.BackColor = SystemColors.Control; // reset to default button background
            }

        }


        private void RefreshDeviceList()
        {
            BLEList.Items.Clear();

            foreach (var kvp in deviceDictionary)
            {
                string deviceName = kvp.Key;
                var device = kvp.Value;

                // Decide icon again
                string iconKey = deviceName.StartsWith("M", StringComparison.OrdinalIgnoreCase) ? "watch" : "phone";

                // If "MoveR_Devices_Only" is checked, skip phones
                if (MoveR_Devices_Only.Checked && iconKey != "watch")
                    continue;

                BLEList.Items.Add(new ListViewItem(deviceName, iconKey));
            }
        }

        private void Communication_Window(object sender, EventArgs e)
        {
            if (communicationForm == null || communicationForm.IsDisposed)
            {
                communicationForm = new Communication();

                // Subscribe to FormClosed event to know when it closes
                communicationForm.FormClosed += (s, args) =>
                {
                    // Optionally do something when Communication form closes
                    // e.g., update a status label
                    consoleForm.AppendMessage("Communication window closed.", Color.DarkRed);
                };

                communicationForm.Show();
            }
            else
            {
                // If the form is already open, bring it to front
                communicationForm.BringToFront();
            }
        }

        private void BLE_Analayser_Page(object sender, EventArgs e)
        {
            if (bleAnalyserForm == null || bleAnalyserForm.IsDisposed)
            {
                visualisationPaused = true;  // Pause main form visualisation

                bleAnalyserForm = new BLE_Analyser(consoleForm);

                // Subscribe to FormClosed event
                bleAnalyserForm.FormClosed += (s, args) =>
                {
                    visualisationPaused = false; // resume visualisation
                    consoleForm.AppendMessage("BLE Analyser window closed.", Color.DarkRed);
                };

                bleAnalyserForm.Show();

            }
            else
            {
                bleAnalyserForm.BringToFront();
            }
        }

        private Console consoleForm;

        private void Console_Window_Click(object sender, EventArgs e)
        {

            if (consoleForm == null || consoleForm.IsDisposed)
            {
                consoleForm.Show();
            }
            else
            {
                consoleForm.Show();
                consoleForm.BringToFront();
            }
        }


        private void Manifest_Card_Click(object sender, EventArgs e)
        {
            if (LastCloudManifest != null)
            {
                Manifest manifestWindow = new Manifest();
                manifestWindow.DisplayFirmwareManifest(LastCloudManifest);
                manifestWindow.ShowDialog();
            }
            else
            {
                MessageBox.Show("No cloud manifest data available yet. Please perform a firmware check first.",
                                "Manifest Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private void FW_Update_Window_Click(object sender, EventArgs e)
        {
            //FW_Update_Window();
            Firmware popup = new Firmware(this, selectedDevice, characteristicHandlers, null);
            popup.ShowDialog(); // this opens it as a modal popup (user must close it before going back)
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void label1_Click_2(object sender, EventArgs e)
        {

        }

        private void Plot_Panel_GSR_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Device_Model_SelectedIndexChanged(object sender, EventArgs e)
        {
            selectedDeviceModel = Device_Model.SelectedItem.ToString();
            InitializeCharacteristicHandlers();  // Reinitialize handlers based on new selection
        }

        private void LOC_CHECKBOX_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void MoveR_Devices_Only_CheckedChanged(object sender, EventArgs e)
        {
            RefreshDeviceList();
        }

        private void Plots_off_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Temp_Label_Click(object sender, EventArgs e)
        {

        }

        private void moveRToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private byte[] BuildFilterBytes(
            byte type,
            byte order,
            byte windowSize,
            float[][] biquads,   // each biquad: [b0,b1,b2,a1,a2]
            byte priority)
        {
            List<byte> bytes = new List<byte>();

            // Basic info
            bytes.Add(type);
            bytes.Add(order);
            bytes.Add(windowSize);

            // Add coefficients
            int numSections = order / 2;
            for (int i = 0; i < numSections && i < 3; i++) // up to 3 biquads
            {
                float[] sec = biquads[i];
                for (int j = 0; j < 5; j++)
                {
                    bytes.AddRange(BitConverter.GetBytes(sec[j]));
                }
            }

            // Fill unused biquad slots with zeros
            for (int i = numSections; i < 3; i++)
            {
                for (int j = 0; j < 5; j++)
                {
                    bytes.AddRange(BitConverter.GetBytes(0.0f));
                }
            }

            // Priority
            bytes.Add(priority);

            return bytes.ToArray(); // total: 3 header + 60 coeffs + 1 = 64 bytes
        }



        private async Task Send_GSR_Config()
        {
            // Define magic words
            byte[] startMagic = { 0x07, 0x01, 0x08, 0x02, 0x05, 0x03, 0x06, 0x04 };
            byte[] endMagic = { 0x04, 0x06, 0x03, 0x05, 0x02, 0x08, 0x01, 0x07 };

            // Metric ID and number of filters
            byte metricId = 0x08; // GSR
            byte filterCount = 3;    // number of possible filters (HPF, LPF, MA)

            // Build filter bytes dynamically from UI
            byte[][] filters = null;

            // --- SERIAL PORT PATH ---
            if (serialPort != null && serialPort.IsOpen)
            { 
                try
                {
                    // --- Header packet ---
                    List<byte> header = new List<byte>();
                    header.AddRange(startMagic);
                    header.Add(metricId);
                    header.Add(filterCount);
                    serialPort.Write(header.ToArray(), 0, header.Count);
                    consoleForm.AppendMessage("Sent GSR header (magic+metric+filter count)", Color.Black);

                    // --- Filter packets ---
                    foreach (var filterBytes in filters)
                    {
                        serialPort.Write(filterBytes, 0, filterBytes.Length);
                        consoleForm.AppendMessage($"Sent GSR filter bytes ({filterBytes.Length} bytes)", Color.Black);
                    }

                    // --- End magic ---
                    serialPort.Write(endMagic, 0, endMagic.Length);
                    consoleForm.AppendMessage("Sent GSR end magic word", Color.Black);
                }
                catch (Exception ex)
                {
                    consoleForm.AppendMessage($"Error sending GSR config via Serial: {ex.Message}", Color.Red);
                    MessageBox.Show($"Error sending GSR config: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            // --- BLE PATH ---
            else if (selectedDevice != null && selectedDevice.Gatt.IsConnected)
            {
                try
                {
                    var services = await selectedDevice.Gatt.GetPrimaryServicesAsync();
                    var service = services.FirstOrDefault(s => s.Uuid.ToString() == "FE40");
                    if (service == null)
                    {
                        consoleForm.AppendMessage("Service 0xFE40 not found.", Color.Red);
                        return;
                    }

                    var characteristics = await service.GetCharacteristicsAsync();
                    var characteristic = characteristics.FirstOrDefault(c => c.Uuid.ToString() == "FE43");
                    if (characteristic == null)
                    {
                        consoleForm.AppendMessage("Characteristic 0xFE43 not found.", Color.Red);
                        return;
                    }

                    // --- Send header ---s
                    List<byte> header = new List<byte>();
                    header.AddRange(startMagic);
                    header.Add(metricId);
                    header.Add(filterCount);
                    await characteristic.WriteValueWithoutResponseAsync(header.ToArray());
                    consoleForm.AppendMessage("Sent GSR header (magic+metric+filter count) via BLE", Color.Black);

                    // --- Send filter bytes ---
                    foreach (var filterBytes in filters)
                    {
                        await characteristic.WriteValueWithoutResponseAsync(filterBytes);
                        consoleForm.AppendMessage($"Sent GSR filter bytes ({filterBytes.Length} bytes) via BLE", Color.Black);
                    }

                    // --- Send end magic ---
                    await characteristic.WriteValueWithoutResponseAsync(endMagic);
                    consoleForm.AppendMessage("Sent GSR end magic word via BLE", Color.Black);
                }
                catch (Exception ex)
                {
                    consoleForm.AppendMessage($"Error sending GSR config via BLE: {ex.Message}", Color.Red);
                }
            }
            else
            {
                consoleForm.AppendMessage("No connection available. Connect serial port or BLE first.", Color.Red);
                MessageBox.Show("Neither serial port nor BLE is connected. Please connect first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private async Task Send_Register_Config(string registerType)
        {
            // --- Define magic words ---
            byte[] startMagic = { 0x01, 0x07, 0x02, 0x08, 0x03, 0x05, 0x04, 0x06 };
            byte[] endMagic = { 0x04, 0x06, 0x03, 0x05, 0x02, 0x08, 0x01, 0x07 };

            byte[] registerBytes;

            // --- Select builder based on register type ---
            switch (registerType.ToLower())
            {
                case "power":
                    registerBytes = BuildPowerConfigFromRegisters();
                    break;

                case "control":
                    registerBytes = BuildControlConfigFromRegisters();
                    break;

                case "ppg":
                    registerBytes = BuildPPGConfigFromRegisters();
                    break;

                case "leddriver":
                    registerBytes = BuildLEDDriverConfigFromRegisters();
                    break;

                // add more cases as you define additional register maps
                default:
                    consoleForm.AppendMessage($"❌ Unknown register type: {registerType}", Color.Red);
                    return;
            }

            consoleForm.AppendMessage($"[DEBUG] Register Data ({registerType.ToUpper()}): {BitConverter.ToString(registerBytes).Replace("-", " ")}", Color.Blue);

            // --- SERIAL TRANSMISSION ---
            if (serialPort != null && serialPort.IsOpen)
            {
                try
                {
                    serialPort.Write(startMagic, 0, startMagic.Length);
                    consoleForm.AppendMessage("Sent start magic via Serial", Color.Black);

                    serialPort.Write(registerBytes, 0, registerBytes.Length);
                    consoleForm.AppendMessage($"Sent {registerBytes.Length} register bytes via Serial", Color.Black);

                    serialPort.Write(endMagic, 0, endMagic.Length);
                    consoleForm.AppendMessage("Sent end magic via Serial", Color.Black);
                }
                catch (Exception ex)
                {
                    consoleForm.AppendMessage($"Error sending {registerType} config via Serial: {ex.Message}", Color.Red);
                }
            }

            // --- BLE TRANSMISSION ---
            else if (selectedDevice != null && selectedDevice.Gatt.IsConnected)
            {
                try
                {
                    var services = await selectedDevice.Gatt.GetPrimaryServicesAsync();
                    var service = services.FirstOrDefault(s => s.Uuid.ToString() == "FE40");
                    if (service == null) { consoleForm.AppendMessage("Service 0xFE40 not found.", Color.Red); return; }

                    var characteristics = await service.GetCharacteristicsAsync();
                    var characteristic = characteristics.FirstOrDefault(c => c.Uuid.ToString() == "FE43");
                    if (characteristic == null) { consoleForm.AppendMessage("Characteristic 0xFE43 not found.", Color.Red); return; }

                    await characteristic.WriteValueWithoutResponseAsync(startMagic);
                    consoleForm.AppendMessage("Sent start magic via BLE", Color.Black);

                    await characteristic.WriteValueWithoutResponseAsync(registerBytes);
                    consoleForm.AppendMessage($"Sent {registerBytes.Length} register bytes via BLE", Color.Black);

                    await characteristic.WriteValueWithoutResponseAsync(endMagic);
                    consoleForm.AppendMessage("Sent end magic via BLE", Color.Black);
                }
                catch (Exception ex)
                {
                    consoleForm.AppendMessage($"Error sending {registerType} config via BLE: {ex.Message}", Color.Red);
                }
            }

            // --- NO CONNECTION ---
            else
            {
                consoleForm.AppendMessage("No connection available.", Color.Red);
                MessageBox.Show("Neither serial port nor BLE is connected. Please connect first.",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }



        private async Task Send_PPG_Config()
        {
            byte[] startMagic = { 0x07, 0x01, 0x08, 0x02, 0x05, 0x03, 0x06, 0x04 };
            byte[] endMagic = { 0x04, 0x06, 0x03, 0x05, 0x02, 0x08, 0x01, 0x07 };

            byte metricId = 0x01; // PPG

            // --- Build filters dynamically from blocks ---
            byte[][] filters = BuildPPGFiltersFromFilterBlocks();
            byte filterCount = (byte)filters.Length;


            // 🔍 Print filter data for debugging
            consoleForm.AppendMessage($"[DEBUG] Total filters built: {filterCount}", Color.Blue);

            for (int i = 0; i < filters.Length; i++)
            {
                string hexData = BitConverter.ToString(filters[i]).Replace("-", " ");
                consoleForm.AppendMessage($"Filter {i + 1} ({filters[i].Length} bytes): {hexData}", Color.DarkGray);
            }


            if (serialPort != null && serialPort.IsOpen)
            {
                try
                {
                    // Header
                    List<byte> header = new List<byte>();
                    header.AddRange(startMagic);
                    header.Add(metricId);
                    header.Add(filterCount);
                    serialPort.Write(header.ToArray(), 0, header.Count);
                    consoleForm.AppendMessage("Sent header (magic+metric+filter count)", Color.Black);

                    // Filter packets
                    foreach (var filterBytes in filters)
                    {
                        serialPort.Write(filterBytes, 0, filterBytes.Length);
                        consoleForm.AppendMessage($"Sent filter bytes ({filterBytes.Length} bytes)", Color.Black);
                    }

                    // End magic
                    serialPort.Write(endMagic, 0, endMagic.Length);
                    consoleForm.AppendMessage("Sent end magic word", Color.Black);
                }
                catch (Exception ex)
                {
                    consoleForm.AppendMessage($"Error sending data: {ex.Message}", Color.Red);
                }
            }
            else if (selectedDevice != null && selectedDevice.Gatt.IsConnected)
            {
                try
                {
                    var services = await selectedDevice.Gatt.GetPrimaryServicesAsync();
                    var service = services.FirstOrDefault(s => s.Uuid.ToString() == "FE40");
                    if (service == null) { consoleForm.AppendMessage("Service 0xFE40 not found.", Color.Red); return; }

                    var characteristics = await service.GetCharacteristicsAsync();
                    var characteristic = characteristics.FirstOrDefault(c => c.Uuid.ToString() == "FE43");
                    if (characteristic == null) { consoleForm.AppendMessage("Characteristic 0xFE43 not found.", Color.Red); return; }

                    // Header
                    List<byte> header = new List<byte>();
                    header.AddRange(startMagic);
                    header.Add(metricId);
                    header.Add(filterCount);
                    await characteristic.WriteValueWithoutResponseAsync(header.ToArray());
                    consoleForm.AppendMessage("Sent header via BLE", Color.Black);

                    // Filters
                    foreach (var filterBytes in filters)
                    {
                        await characteristic.WriteValueWithoutResponseAsync(filterBytes);
                        consoleForm.AppendMessage($"Sent filter bytes ({filterBytes.Length}) via BLE", Color.Black);
                    }

                    // End magic
                    await characteristic.WriteValueWithoutResponseAsync(endMagic);
                    consoleForm.AppendMessage("Sent end magic word via BLE", Color.Black);
                }
                catch (Exception ex)
                {
                    consoleForm.AppendMessage($"Error sending PPG config via BLE: {ex.Message}", Color.Red);
                }
            }
            else
            {
                consoleForm.AppendMessage("No connection available.", Color.Red);
                MessageBox.Show("Neither serial port nor BLE is connected. Please connect first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private byte[] BuildFilterBytesFromBlock(Block block)
        {
            byte[] data = new byte[64]; // 64-byte payload

            // --- Filter header ---
            // --- Filter header ---
            byte type;
            switch (block.Mode)
            {
                case "High Pass":
                    type = 0;
                    break;
                case "Low Pass":
                    type = 1;
                    break;
                case "Moving Average":
                    type = 2;
                    break;
                default:
                    type = 0;
                    break;
            }

            data[0] = type;
            data[1] = (byte)block.Order;
            data[2] = (byte)(block.Mode == "Moving Average" ? block.WindowSize : 0); // window size for MA


            // --- Flatten coefficients section-wise ---
            float[,] coeffs = new float[3, 5];

            for (int sec = 0; sec < 3; sec++)
            {
                coeffs[sec, 0] = (block.B0 != null && block.B0.Length > sec) ? (float)block.B0[sec] : 0f;
                coeffs[sec, 1] = (block.B1 != null && block.B1.Length > sec) ? (float)block.B1[sec] : 0f;
                coeffs[sec, 2] = (block.B2 != null && block.B2.Length > sec) ? (float)block.B2[sec] : 0f;
                coeffs[sec, 3] = (block.A1 != null && block.A1.Length > sec) ? (float)block.A1[sec] : 0f;
                coeffs[sec, 4] = (block.A2 != null && block.A2.Length > sec) ? (float)block.A2[sec] : 0f;
            }

            int offset = 3;
            for (int sec = 0; sec < 3; sec++)
            {
                for (int c = 0; c < 5; c++)
                {
                    byte[] bytes = BitConverter.GetBytes(coeffs[sec, c]);
                    Buffer.BlockCopy(bytes, 0, data, offset, 4);
                    offset += 4;
                }
            }

            // --- Priority byte ---
            data[63] = (byte)block.Priority;

            return data;
        }



        private byte[][] BuildPPGFiltersFromFilterBlocks()
        {
            var ppgBlocks = blocks
                .Where(b => b.Signal == "PPG")
                .OrderBy(b => b.Priority)
                .ToList();

            int filterCount = 5;
            byte[][] filters = new byte[filterCount][];

            consoleForm.AppendMessage($"[DEBUG] Found {ppgBlocks.Count} PPG blocks.", Color.Blue);

            for (int i = 0; i < filterCount; i++)
            {
                if (i < ppgBlocks.Count)
                {
                    filters[i] = BuildFilterBytesFromBlock(ppgBlocks[i]);
                    byte[] data = filters[i];

                    //[Filter implemntation(IIR, Moving average, FIR), Order(for IIR only),    Window size(For MA only),   Cofficents for Filter(3 * 5 * 4 ; 4 byte cuz it is float),  Periority] 
                    byte type = data[0];
                    byte order = data[1];
                    byte window = data[2];
                    byte priority = data[63];

                    consoleForm.AppendMessage($"[DEBUG] Filter {i + 1} ({data.Length} bytes):", Color.Blue);
                    consoleForm.AppendMessage($"   Type: {type}, Order: {order}, Window: {window}, Priority: {priority}", Color.DarkCyan);

                    // --- Decode column-packed format ---
                    int offset = 3;
                    float[,] coeffs = new float[3, 5]; // [section, coeff] = (3 sections × 5 coeffs)

                    // There are 15 floats (5 coeff types × 3 sections)
                    float[] allFloats = new float[15];
                    for (int j = 0; j < 15; j++)
                    {
                        allFloats[j] = BitConverter.ToSingle(data, offset + j * 4);
                    }

                    // Transpose mapping: first all b0s, then b1s, then b2s, etc.
                    for (int coeffType = 0; coeffType < 5; coeffType++)
                    {
                        for (int section = 0; section < 3; section++)
                        {
                            int index = coeffType * 3 + section;
                            coeffs[section, coeffType] = allFloats[index];
                        }
                    }

                    // --- Print in correct order (section-wise) ---
                    for (int section = 0; section < 3; section++)
                    {
                        consoleForm.AppendMessage($"   Section {section + 1}:", Color.DarkCyan);
                        consoleForm.AppendMessage($"      B0: {coeffs[section, 0]:F6}", Color.Gray);
                        consoleForm.AppendMessage($"      B1: {coeffs[section, 1]:F6}", Color.Gray);
                        consoleForm.AppendMessage($"      B2: {coeffs[section, 2]:F6}", Color.Gray);
                        consoleForm.AppendMessage($"      A1: {coeffs[section, 3]:F6}", Color.Gray);
                        consoleForm.AppendMessage($"      A2: {coeffs[section, 4]:F6}", Color.Gray);
                    }

                    consoleForm.AppendMessage("", Color.Black);
                }
                else
                {
                    filters[i] = new byte[64];
                    consoleForm.AppendMessage($"[DEBUG] Filter {i + 1}: Empty (filled with zeros)", Color.DarkGray);
                }
            }

            consoleForm.AppendMessage($"[DEBUG] Total filters built: {filterCount}", Color.Blue);
            return filters;
        }


        /*private async Task Send_PPG_Config()    
        {
            // Define magic words
            byte[] startMagic = { 0x07, 0x01, 0x08, 0x02, 0x05, 0x03, 0x06, 0x04 };
            byte[] endMagic = { 0x04, 0x06, 0x03, 0x05, 0x02, 0x08, 0x01, 0x07 };

            // Metric ID and number of filters
            byte metricId = 0x01;     // PPG
            byte filterCount = 5;      // Number of filters to send

            // Example toy filter settings
            byte[][] filters = BuildPPGFiltersFromUI();

            // --- SERIAL PORT PATH ---
            if (serialPort != null && serialPort.IsOpen)
            {
                try
                {
                    // --- Header packet ---
                    List<byte> header = new List<byte>();
                    header.AddRange(startMagic);
                    header.Add(metricId);
                    header.Add(filterCount);
                    serialPort.Write(header.ToArray(), 0, header.Count);
                    consoleForm.AppendMessage("Sent header (magic+metric+filter count)", Color.Black);

                    // --- Filter packets ---
                    foreach (var filterBytes in filters)
                    {
                        serialPort.Write(filterBytes, 0, filterBytes.Length);
                        consoleForm.AppendMessage($"Sent filter bytes ({filterBytes.Length} bytes)", Color.Black);
                    }

                    // --- End magic ---
                    serialPort.Write(endMagic, 0, endMagic.Length);
                    consoleForm.AppendMessage("Sent end magic word", Color.Black);
                }
                catch (Exception ex)
                {
                    consoleForm.AppendMessage($"Error sending data: {ex.Message}", Color.Red);
                    MessageBox.Show($"Error sending PPG config: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            // --- BLE PATH ---
            else if (selectedDevice != null && selectedDevice.Gatt.IsConnected)
            {
                try
                {
                    var services = await selectedDevice.Gatt.GetPrimaryServicesAsync();
                    var service = services.FirstOrDefault(s => s.Uuid.ToString() == "FE40");
                    if (service == null)
                    {
                        consoleForm.AppendMessage("Service 0xFE40 not found.", Color.Red);
                        return;
                    }

                    var characteristics = await service.GetCharacteristicsAsync();
                    var characteristic = characteristics.FirstOrDefault(c => c.Uuid.ToString() == "FE43");
                    if (characteristic == null)
                    {
                        consoleForm.AppendMessage("Characteristic 0xFE43 not found.", Color.Red);
                        return;
                    }

                    // --- Send header ---
                    List<byte> header = new List<byte>();
                    header.AddRange(startMagic);
                    header.Add(metricId);
                    header.Add(filterCount);
                    await characteristic.WriteValueWithoutResponseAsync(header.ToArray());
                    consoleForm.AppendMessage("Sent header (magic+metric+filter count) via BLE", Color.Black);

                    // --- Send filter bytes ---
                    foreach (var filterBytes in filters)
                    {
                        await characteristic.WriteValueWithoutResponseAsync(filterBytes);
                        consoleForm.AppendMessage($"Sent filter bytes ({filterBytes.Length} bytes) via BLE", Color.Black);
                    }

                    // --- Send end magic ---
                    await characteristic.WriteValueWithoutResponseAsync(endMagic);
                    consoleForm.AppendMessage("Sent end magic word via BLE", Color.Black);
                }
                catch (Exception ex)
                {
                    consoleForm.AppendMessage($"Error sending PPG config via BLE: {ex.Message}", Color.Red);
                }
            }
            else
            {
                consoleForm.AppendMessage("No connection available. Connect serial port or BLE first.", Color.Red);
                MessageBox.Show("Neither serial port nor BLE is connected. Please connect first.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }*/


        private void Upload_Settings_Click(object sender, EventArgs e)
        {
            Send_PPG_Config();
            //Send_GSR_Config();
        }


        private Add_Filter ADDFILTER;

        private void Add_Filter_Click(object sender, EventArgs e)
        {
            if (ADDFILTER == null || ADDFILTER.IsDisposed)
            {
                ADDFILTER = new Add_Filter(blocks, this);  // <-- instantiate the form here
                ADDFILTER.Show();
            }
            else
            {
                ADDFILTER.BringToFront();      // no need to call Show() again
            }
        }



        private async Task Send_Selected_Register_Configs()
        {
            consoleForm.AppendMessage("=== Sending Selected Register Configurations ===", Color.DarkCyan);

            bool anySent = false;

            try
            {
                // --- POWER REGISTER ---
                if (Power_Reg_Send.Checked)
                {
                    consoleForm.AppendMessage("[POWER] Sending register configuration...", Color.Black);
                    await Send_Register_Config("power");
                    anySent = true;
                }

                /*// --- CONTROL REGISTER ---
                if (Control_Reg_Send.Checked)
                {
                    consoleForm.AppendMessage("[CONTROL] Sending register configuration...", Color.Black);
                    await Send_Register_Config("control");
                    anySent = true;
                }

                // --- LED DRIVER REGISTER ---
                if (LEDDriver_Reg_Send.Checked)
                {
                    consoleForm.AppendMessage("[LED DRIVER] Sending register configuration...", Color.Black);
                    await Send_Register_Config("leddriver");
                    anySent = true;
                }*/

                // --- PPG REGISTER ---
                if (PPG_Reg_Send.Checked)
                {
                    consoleForm.AppendMessage("[PPG] Sending register configuration...", Color.Black);
                    await Send_Register_Config("ppg");
                    anySent = true;
                }



                // --- Add more register groups as needed ---
            }
            catch (Exception ex)
            {
                consoleForm.AppendMessage($"❌ Error while sending register configs: {ex.Message}", Color.Red);
            }

            if (!anySent)
            {
                consoleForm.AppendMessage("⚠️ No register groups selected for transmission.", Color.OrangeRed);
                MessageBox.Show("Please select at least one register group to send.", "No Selection",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                consoleForm.AppendMessage("✅ Finished sending selected register configurations.", Color.DarkGreen);
            }
        }



        private void REG_APPLY_Click(object sender, EventArgs e)
        {
            Send_Selected_Register_Configs();
        }
    }
}
