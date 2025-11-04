using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static MoveR_Wearable.Form1;
using System;
using System.Windows.Forms;


namespace MoveR_Wearable
{




    public partial class BLE_Analyser : Form
    {
        private Dictionary<string, DateTime> lastReceivedTimestamps = new Dictionary<string, DateTime>();

        // Dictionary to store interval history (last 100 samples) for each characteristic
        private Dictionary<string, List<(DateTime time, double value)>> characteristicIntervalsWithTime
            = new Dictionary<string, List<(DateTime, double)>>();

        private Dictionary<string, List<double>> characteristicIntervals = new Dictionary<string, List<double>>();
        private Dictionary<string, Bitmap> characteristicPlotBitmaps = new Dictionary<string, Bitmap>();

        private Console consoleForm;
        private string currentCharacteristicForPlot = null;
        private Dictionary<string, Panel> intervalPlotPanels = new Dictionary<string, Panel>();


        private Dictionary<string, List<double>> rawIntervals = new Dictionary<string, List<double>>();


        public class ScrollableListView : ListView
        {
            private const int WM_VSCROLL = 0x0115;
            private const int WM_HSCROLL = 0x0114;

            public event ScrollEventHandler Scroll;

            protected override void WndProc(ref Message m)
            {
                base.WndProc(ref m);

                if (m.Msg == WM_VSCROLL || m.Msg == WM_HSCROLL)
                {
                    Scroll?.Invoke(this, new ScrollEventArgs(ScrollEventType.EndScroll, 0));
                }
            }
        }

        public BLE_Analyser(Console mainConsole)
        {
            InitializeComponent();
            consoleForm = mainConsole;

            BLE_Anlayser_View.OwnerDraw = true;
            BLE_Anlayser_View.DrawItem += BLE_Anlayser_View_DrawItem;
            BLE_Anlayser_View.DrawSubItem += BLE_Anlayser_View_DrawSubItem;
            BLE_Anlayser_View.DrawColumnHeader += (s, e) => e.DrawDefault = true;

            //Stats_Plot.Paint += Stats_Plot_Paint;
            SetupListViewAppearance();

            this.Load += BLE_Analyser_Load; // attach the Load event
        }

        // --- Normalize UUIDs so they always match ---
        private static string NormalizeUuid(string uuid)
        {
            return string.IsNullOrWhiteSpace(uuid) ? "" : uuid.Replace("-", "").ToUpperInvariant();
        }


        public void HighlightCharacteristicInListView(string characteristicUuid)
        {
            if (BLE_Anlayser_View.InvokeRequired)
            {
                BLE_Anlayser_View.Invoke(new Action(() => HighlightCharacteristicInListView(characteristicUuid)));
                return;
            }

            bool found = false;
            DateTime now = DateTime.Now;

            foreach (ListViewItem item in BLE_Anlayser_View.Items)
            {
                if (item.SubItems.Count > 1 &&
                    item.SubItems[1].Text.Equals(characteristicUuid, StringComparison.OrdinalIgnoreCase))
                {
                    item.BackColor = Color.LightGreen;

                    double intervalSec = 0;
                    if (lastReceivedTimestamps.TryGetValue(characteristicUuid, out DateTime lastTime))
                    {
                        intervalSec = (now - lastTime).TotalSeconds;
                    }
                    lastReceivedTimestamps[characteristicUuid] = now;

                    // --- NEW LOGIC START ---
                    if (!rawIntervals.ContainsKey(characteristicUuid))
                        rawIntervals[characteristicUuid] = new List<double>();
                    rawIntervals[characteristicUuid].Add(intervalSec);

                    int groupSize = (int)Samples_number.Value;
                    if (rawIntervals[characteristicUuid].Count >= groupSize)
                    {
                        // Compute grouped mean
                        double groupedMean = rawIntervals[characteristicUuid].Take(groupSize).Average();
                        rawIntervals[characteristicUuid].Clear();

                        if (!characteristicIntervalsWithTime.ContainsKey(characteristicUuid))
                            characteristicIntervalsWithTime[characteristicUuid] = new List<(DateTime, double)>();

                        characteristicIntervalsWithTime[characteristicUuid].Add((now, groupedMean));

                        // Keep only last 100
                        var history = characteristicIntervalsWithTime[characteristicUuid];
                        if (history.Count > 20) history.RemoveAt(0);

                        double mean = history.Select(x => x.value).Average();
                        double sd = Math.Sqrt(history.Sum(x => Math.Pow(x.value - mean, 2)) / history.Count);

                        if (item.SubItems.Count < 4) item.SubItems.Add("");
                        item.SubItems[3].Text = $"Last: {groupedMean:F2}s | Mean: {mean:F2}s | SD: {sd:F2}s";

                        consoleForm.AppendMessage(
                            $"[{characteristicUuid}] Group mean interval {groupedMean:F2}s (N={groupSize}), Mean {mean:F2}s, SD {sd:F2}s",
                            Color.Green
                        );

                        UpdateStatsPlot(characteristicUuid);
                    }
                    // --- NEW LOGIC END ---

                    found = true;
                    break;
                }
            }

            if (!found)
            {
                consoleForm.AppendMessage(
                    $"Characteristic {characteristicUuid} not found in BLE Analyser ListView.",
                    Color.Red);
            }
        }



        private void SetupListViewAppearance()
        {
            BLE_Anlayser_View.View = View.Details;
            BLE_Anlayser_View.FullRowSelect = false;
            BLE_Anlayser_View.HeaderStyle = ColumnHeaderStyle.Nonclickable;
            BLE_Anlayser_View.OwnerDraw = true;

            // Draw rows with background colors
            BLE_Anlayser_View.DrawItem += (s, e) =>
            {
                bool isServiceRow = !string.IsNullOrWhiteSpace(e.Item.SubItems[0].Text) &&
                                    string.IsNullOrWhiteSpace(e.Item.SubItems[1].Text);

                Color backColor = isServiceRow ? Color.LightGray : Color.Gainsboro;

                using (Brush b = new SolidBrush(backColor))
                    e.Graphics.FillRectangle(b, e.Bounds);
            };

            BLE_Anlayser_View.DrawSubItem += (s, e) =>
            {
                // Draw text on top of colored background
                e.Graphics.DrawString(
                    e.SubItem.Text,
                    BLE_Anlayser_View.Font,
                    Brushes.Black,
                    e.Bounds.Left + 4,
                    e.Bounds.Top + 3
                );
            };

            BLE_Anlayser_View.DrawColumnHeader += (s, e) => e.DrawDefault = true;

            // Make ListView non-selectable
            BLE_Anlayser_View.SelectedIndexChanged += (s, e) =>
            {
                BLE_Anlayser_View.SelectedIndices.Clear();
            };

            // Set row height manually using a dummy image list
            ImageList imgList = new ImageList();
            imgList.ImageSize = new Size(1, 22); // smaller row height
            BLE_Anlayser_View.SmallImageList = imgList;

            // Set columns to evenly split width
            int colWidth = BLE_Anlayser_View.Width / 3;
            foreach (ColumnHeader col in BLE_Anlayser_View.Columns)
                col.Width = colWidth;
        }


        private void UpdateStatsPlot(string characteristicUuid)
        {
            int plotHeight = 80;           // Fixed plot height
            int statsWidth = 80;           // Width reserved for stats labels
            int marginLeft = statsWidth + 10;
            int width = Stats_Plot.Width - marginLeft - 10;

            var values = characteristicIntervalsWithTime[characteristicUuid];
            var plotValues = values.Skip(Math.Max(0, values.Count - 100)).ToList();

            if (plotValues.Count < 2) return;

            // --- Decide whether to use ms or s ---
            bool useMs = plotValues.Max(v => v.value) < 1.0;
            double scale = useMs ? 1000.0 : 1.0;
            string unit = useMs ? "ms" : "s";
            string fmt = useMs ? "F1" : "F2";   // 1 decimal in ms, 2 decimals in sec

            Bitmap bmp;
            if (!characteristicPlotBitmaps.TryGetValue(characteristicUuid, out bmp))
            {
                bmp = new Bitmap(width, plotHeight);
                characteristicPlotBitmaps[characteristicUuid] = bmp;
            }

            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.WhiteSmoke);

                // --- Draw grid ---
                using (Pen gridPen = new Pen(Color.LightGray, 1) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dot })
                {
                    for (int i = 0; i <= 4; i++)
                    {
                        int y = i * plotHeight / 4;
                        g.DrawLine(gridPen, 0, y, width, y);
                    }
                    for (int i = 0; i <= 5; i++)
                    {
                        int x = i * width / 5;
                        g.DrawLine(gridPen, x, 0, x, plotHeight);
                    }
                }

                // --- Draw interval line ---
                double max = plotValues.Max(v => v.value) * scale;
                double min = plotValues.Min(v => v.value) * scale;
                if (Math.Abs(max - min) < 1e-6) max += 1;

                using (Pen linePen = new Pen(Color.Blue, 2))
                {
                    for (int i = 1; i < plotValues.Count; i++)
                    {
                        int x1 = (i - 1) * width / (plotValues.Count - 1);
                        int y1 = plotHeight - (int)(((plotValues[i - 1].value * scale - min) / (max - min)) * plotHeight);

                        int x2 = i * width / (plotValues.Count - 1);
                        int y2 = plotHeight - (int)(((plotValues[i].value * scale - min) / (max - min)) * plotHeight);

                        g.DrawLine(linePen, x1, y1, x2, y2);
                    }
                }

                // --- Draw Y-axis min/max ---
                using (Font axisFont = new Font("Arial", 8, FontStyle.Bold))
                {
                    g.DrawString($"{max.ToString(fmt)} {unit}", axisFont, Brushes.Black, 0, 0);
                    g.DrawString($"{min.ToString(fmt)} {unit}", axisFont, Brushes.Black, 0, plotHeight - 12);
                }

                // --- Draw X-axis time labels ---
                if (plotValues.Count > 1)
                {
                    DateTime startTime = plotValues.First().time;
                    DateTime endTime = plotValues.Last().time;
                    int numTicks = 5;

                    using (Font axisFont = new Font("Arial", 7, FontStyle.Bold))
                    {
                        for (int i = 0; i <= numTicks; i++)
                        {
                            float frac = i / (float)numTicks;
                            int x = (int)(frac * width);
                            DateTime tickTime = startTime + TimeSpan.FromTicks((long)((endTime - startTime).Ticks * frac));
                            g.DrawString(tickTime.ToString("HH:mm:ss"), axisFont, Brushes.Black, x, plotHeight + 2);
                        }
                    }
                }

                // --- Draw characteristic name bottom-right ---
                using (Font font = new Font("Arial", 9, FontStyle.Bold))
                using (Brush brush = new SolidBrush(Color.FromArgb(128, Color.Black)))
                {
                    SizeF nameSize = g.MeasureString(characteristicUuid, font);
                    g.DrawString(characteristicUuid, font, brush, width - nameSize.Width - 5, plotHeight - nameSize.Height - 2);
                }
            }

            // --- Draw stats + plot onto the panel ---
            int index = characteristicIntervalsWithTime.Keys.ToList().IndexOf(characteristicUuid);
            int topY = 20 + index * (plotHeight + 15);

            using (Graphics gPanel = Stats_Plot.CreateGraphics())
            {
                gPanel.FillRectangle(Brushes.WhiteSmoke, 0, topY, Stats_Plot.Width, plotHeight);

                double lastVal = plotValues.Last().value * scale;
                double meanVal = plotValues.Average(v => v.value) * scale;
                double sdVal = Math.Sqrt(plotValues.Sum(v => Math.Pow(v.value * scale - meanVal, 2)) / plotValues.Count);

                using (Font statsFont = new Font("Segoe UI", 9, FontStyle.Bold))
                using (Brush lastBrush = new SolidBrush(Color.DarkBlue))
                using (Brush meanBrush = new SolidBrush(Color.DarkGreen))
                using (Brush sdBrush = new SolidBrush(Color.Maroon))
                {
                    gPanel.DrawString($"Last: {lastVal.ToString(fmt)} {unit}", statsFont, lastBrush, 5, topY + 5);
                    gPanel.DrawString($"Mean: {meanVal.ToString(fmt)} {unit}", statsFont, meanBrush, 5, topY + 25);
                    gPanel.DrawString($"SD: {sdVal.ToString(fmt)} {unit}", statsFont, sdBrush, 5, topY + 45);
                }

                gPanel.DrawImage(characteristicPlotBitmaps[characteristicUuid], marginLeft, topY);
            }
        }


        // Paint event for Stats_Plot panel
        private void Stats_Plot_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.Clear(Color.WhiteSmoke);

            int rowHeight = BLE_Anlayser_View.Items.Count > 0 ? BLE_Anlayser_View.Items[0].Bounds.Height : 20;
            int plotHeight = rowHeight * 2;
            int marginLeft = 50;
            int marginTop = 20;
            int plotSpacing = 15; // vertical space between plots

            int currentY = marginTop;

            foreach (var kvp in characteristicIntervalsWithTime)
            {
                string charUuid = kvp.Key;
                var values = kvp.Value;
                if (values.Count < 2) continue;

                // Only last 100 samples
                var plotValues = values.Skip(Math.Max(0, values.Count - 20)).ToList();

                int width = Stats_Plot.Width - marginLeft - 10;
                int height = plotHeight;

                // --- Draw grid (both X and Y) ---
                using (Pen gridPen = new Pen(Color.LightGray, 1) { DashStyle = System.Drawing.Drawing2D.DashStyle.Dot })
                {
                    for (int i = 0; i <= 4; i++)
                    {
                        int y = currentY + i * height / 4;
                        g.DrawLine(gridPen, marginLeft, y, marginLeft + width, y);
                    }
                    for (int i = 0; i <= 5; i++)
                    {
                        int x = marginLeft + i * width / 5;
                        g.DrawLine(gridPen, x, currentY, x, currentY + height);
                    }
                }

                // --- Draw axes ---
                using (Pen axisPen = new Pen(Color.Gray, 1))
                {
                    g.DrawLine(axisPen, marginLeft, currentY, marginLeft, currentY + height); // Y-axis
                    g.DrawLine(axisPen, marginLeft, currentY + height, marginLeft + width, currentY + height); // X-axis
                }

                // --- Draw interval line ---
                double max = plotValues.Max(v => v.value);
                double min = plotValues.Min(v => v.value);
                if (Math.Abs(max - min) < 1e-6) max += 1;

                using (Pen linePen = new Pen(Color.Blue, 2))
                {
                    int plotCount = plotValues.Count;
                    for (int i = 1; i < plotCount; i++)
                    {
                        int x1 = marginLeft + (i - 1) * width / (plotCount - 1);
                        int y1 = currentY + height - (int)((plotValues[i - 1].value - min) / (max - min) * height);

                        int x2 = marginLeft + i * width / (plotCount - 1);
                        int y2 = currentY + height - (int)((plotValues[i].value - min) / (max - min) * height);

                        g.DrawLine(linePen, x1, y1, x2, y2);
                    }
                }

                // --- Draw min/max labels ---
                using (Font font = new Font("Arial", 7, FontStyle.Bold))
                {
                    g.DrawString($"{max:F2}", font, Brushes.Black, 0, currentY);
                    g.DrawString($"{min:F2}", font, Brushes.Black, 0, currentY + height - 10);
                }

                // --- Draw X-axis time labels at start and end ---
                using (Font font = new Font("Arial", 7, FontStyle.Bold))
                {
                    g.DrawString(plotValues.First().time.ToString("HH:mm:ss"), font, Brushes.Black, marginLeft, currentY + height + 2);
                    g.DrawString(plotValues.Last().time.ToString("HH:mm:ss"), font, Brushes.Black, marginLeft + width - 50, currentY + height + 2);
                }

                // --- Draw stats (Last, Mean, SD) stacked on left side ---
                double lastVal = plotValues.Last().value;
                double meanVal = plotValues.Average(v => v.value);
                double sdVal = Math.Sqrt(plotValues.Sum(v => Math.Pow(v.value - meanVal, 2)) / plotValues.Count);

                using (Font statsFont = new Font("Segoe UI", 8, FontStyle.Bold))
                {
                    int statsX = 5;
                    int statsY = currentY + 5;

                    using (Brush lastBrush = new SolidBrush(Color.DarkBlue))
                    using (Brush meanBrush = new SolidBrush(Color.DarkGreen))
                    using (Brush sdBrush = new SolidBrush(Color.Maroon))
                    {
                        g.DrawString($"Last: {lastVal:F2}s", statsFont, lastBrush, statsX, statsY);
                        g.DrawString($"Mean: {meanVal:F2}s", statsFont, meanBrush, statsX, statsY + 15);
                        g.DrawString($"SD: {sdVal:F2}s", statsFont, sdBrush, statsX, statsY + 30);
                    }
                }

                // --- Draw characteristic name bottom-right, semi-transparent ---
                using (Font font = new Font("Arial", 9, FontStyle.Bold))
                using (Brush brush = new SolidBrush(Color.FromArgb(128, Color.Black)))
                {
                    SizeF nameSize = g.MeasureString(charUuid, font);
                    g.DrawString(charUuid, font, brush, marginLeft + width - nameSize.Width, currentY + height - nameSize.Height);
                }

                currentY += height + plotSpacing;
            }
        }



        private void BLE_Anlayser_View_DrawSubItem(object sender, DrawListViewSubItemEventArgs e)
        {
            if (e.ColumnIndex == 4) // Plot column
            {
                e.Graphics.FillRectangle(Brushes.White, e.Bounds);

                string characteristicUuid = e.Item.SubItems[1].Text;
                if (characteristicIntervals.TryGetValue(characteristicUuid, out List<double> values) && values.Count > 1)
                {
                    int width = e.Bounds.Width - 4;
                    int height = e.Bounds.Height - 6;
                    double max = values.Max();
                    double min = values.Min();

                    PointF[] points = new PointF[values.Count];
                    for (int i = 0; i < values.Count; i++)
                    {
                        float x = e.Bounds.Left + (i * width / Math.Max(values.Count - 1, 1));
                        float y = e.Bounds.Bottom - 3 - (float)((values[i] - min) / (max - min + 1e-6) * height);
                        points[i] = new PointF(x, y);
                    }

                    if (points.Length > 1)
                        e.Graphics.DrawLines(Pens.Blue, points);
                }
            }
            else
            {
                e.DrawDefault = true;
            }
        }

        private void BLE_Anlayser_View_DrawItem(object sender, DrawListViewItemEventArgs e)
        {
            e.DrawDefault = true; // keep normal look
        }


        private void BLE_Anlayser_View_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            e.DrawDefault = true;
        }


        private void SetupListViewRowColors()
        {
            BLE_Anlayser_View.OwnerDraw = true;

            BLE_Anlayser_View.DrawItem += (s, e) =>
            {
                bool isServiceRow = !string.IsNullOrWhiteSpace(e.Item.SubItems[0].Text);
                Color backColor = isServiceRow ? Color.LightGray : Color.Gainsboro;

                using (Brush b = new SolidBrush(backColor))
                    e.Graphics.FillRectangle(b, e.Bounds);

                e.DrawDefault = true; // Draw text over background
            };

            BLE_Anlayser_View.DrawSubItem += (s, e) => e.DrawDefault = true;
            BLE_Anlayser_View.DrawColumnHeader += (s, e) => e.DrawDefault = true;
        }



        private void BLE_Analyser_Load(object sender, EventArgs e)
        {
            // ListView setup
            BLE_Anlayser_View.View = View.Details;
            BLE_Anlayser_View.FullRowSelect = true;
            BLE_Anlayser_View.GridLines = true;

            // Clear columns and add new ones
            BLE_Anlayser_View.Columns.Clear();
            BLE_Anlayser_View.Columns.Add("Service UUID");
            BLE_Anlayser_View.Columns.Add("Characteristic UUID");
            BLE_Anlayser_View.Columns.Add("Properties");

            // Clear columns and add new ones
            BLE_Anlayser_View.Columns.Clear();
            BLE_Anlayser_View.Columns.Add("Service UUID", 150);
            BLE_Anlayser_View.Columns.Add("Characteristic UUID", 150);
            BLE_Anlayser_View.Columns.Add("Properties", 120);
            BLE_Anlayser_View.Columns.Add("Stats", 250);   // Last, Mean, SD
            BLE_Anlayser_View.Columns.Add("Plot", 200);    // Sparkline column

            ImageList imgList = new ImageList();
            imgList.ImageSize = new Size(1, 22); // force row height = 40px
            BLE_Anlayser_View.SmallImageList = imgList;


            BLE_Anlayser_View.Items.Clear();

            // Add an extra empty column at the end
            BLE_Anlayser_View.Columns.Add("");

            // ✅ Debug: print total count
            consoleForm.AppendMessage(
                $"Found {BleDataStore.ServiceCharacteristics.Count} service-characteristic entries.",
                Color.Cyan);

            // Group entries by ServiceUuid
            var groupedServices = BleDataStore.ServiceCharacteristics
                .GroupBy(sc => sc.ServiceUuid);

            foreach (var serviceGroup in groupedServices)
            {
                consoleForm.AppendMessage(
                    $"Service UUID: {serviceGroup.Key}",
                    Color.LightGreen);

                bool isFirstChar = true;

                // Add all characteristics under this service
                foreach (var entry in serviceGroup)
                {
                    ListViewItem item;

                    if (isFirstChar)
                    {
                        item = new ListViewItem(serviceGroup.Key); // First characteristic: show service UUID
                        item.BackColor = Color.LightGray;
                        isFirstChar = false;
                    }
                    else
                    {
                        item = new ListViewItem(""); // Subsequent: empty first column
                    }

                    item.SubItems.Add(entry.CharacteristicUuid);
                    item.SubItems.Add(entry.Properties);
                    item.SubItems.Add(""); // Extra empty column
                    BLE_Anlayser_View.Items.Add(item);

                    consoleForm.AppendMessage(
                        $"   └── Char UUID: {entry.CharacteristicUuid}, Properties: {entry.Properties}",
                        Color.Yellow);
                }
            }

            // --- Auto-size columns based on header text plus some margin ---
            foreach (ColumnHeader col in BLE_Anlayser_View.Columns)
            {
                using (Graphics g = BLE_Anlayser_View.CreateGraphics())
                {
                    SizeF textSize = g.MeasureString(col.Text, BLE_Anlayser_View.Font);
                    col.Width = (int)textSize.Width + 20; // Add margin of 20 pixels
                }
            }


            // Make last column fill remaining space
            BLE_Anlayser_View.Columns[BLE_Anlayser_View.Columns.Count - 1].Width = -2; // -2 = fill remaining
        }
    }
}
