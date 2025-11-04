using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Linq;
using System.Numerics;
using System.Windows.Forms.DataVisualization.Charting;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Windows.Forms;
using WinFormsTextBox = System.Windows.Forms.TextBox;
using MoveR_Wearable.Filters;

namespace MoveR_Wearable
{
    public partial class Add_Filter : Form
    {


        public string SignalName_received { get; set; }
        public string FilterId_received { get; set; }
        public int Priority_received { get; set; }
        public string FilterType_received { get; set; }
        public string Method_received { get; set; }
        private bool isInitializing = false;
        private Block currentBlock; // holds the block being edited
        private Form1 _mainForm;



        private List<Block> _blocks;

        public Add_Filter(List<Block> blocks, Form1 mainForm)
        {
            InitializeComponent();

            this.Load += Add_Filter_Load;
            _blocks = blocks;
            _mainForm = mainForm; // store reference to main form

        }

        private Block GetSelectedBlock()
        {
            if (_blocks == null) return null;
            
            return _blocks.FirstOrDefault(b =>
                b.Signal == SignalName_received &&
                b.Priority == Priority_received);
        }


        private void Add_Filter_Load(object sender, EventArgs e)
        {

            isInitializing = true;  // 🚫 prevent events from firing


            // 1️⃣ Set the signal (ComboBox)
            if (!string.IsNullOrEmpty(SignalName_received) && Filter_Signal.Items.Contains(SignalName_received))
            {
                Filter_Signal.SelectedItem = SignalName_received;
            }

            // 2️⃣ Set filter type (implementation, ComboBox)
            if (!string.IsNullOrEmpty(FilterType_received) && Filter_Type.Items.Contains(FilterType_received))
            {
                Filter_Type.SelectedItem = FilterType_received;
            }

            // 3️⃣ Set method (ComboBox)
            if (!string.IsNullOrEmpty(Method_received) && Method_Value.Items.Contains(Method_received))
            {
                Method_Value.SelectedItem = Method_received;
            }

            // 4️⃣ Set priority (NumericUpDown)
            if (Priority_received > 0) // assuming int
            {
                Periority_Value.Value = Math.Max(Periority_Value.Minimum, Math.Min(Periority_Value.Maximum, Priority_received));
            }

            // 🔹 Get the corresponding block for the selected signal and priority
            var block = GetSelectedBlock();
            currentBlock = block;
            if (block == null) return;

            // --- Populate form controls from the selected block ---

            // Signal
            if (Filter_Signal.Items.Contains(block.Signal))
                Filter_Signal.SelectedItem = block.Signal;

            // Filter implementation type
            if (Filter_Type.Items.Contains(block.FilterImplementation))
                Filter_Type.SelectedItem = block.FilterImplementation;

            // Method
            if (Method_Value.Items.Contains(block.Method))
                Method_Value.SelectedItem = block.Method;

            // Order
            if (Order_Value.Items.Contains(block.Order))
                Order_Value.SelectedItem = block.Order;

            // Filter mode (HP / LP / BP / BS / MA)
            if (Mode_Value.Items.Contains(block.Mode))
                Mode_Value.SelectedItem = block.Mode;

            if (block.Priority > 0)
            {
                Periority_Value.Value = Math.Max(
                    Periority_Value.Minimum,
                    Math.Min(Periority_Value.Maximum, block.Priority)
                );
            }
            else
            {
                Periority_Value.Value = Periority_Value.Minimum; // fallback
            }

            if (block.Mode.Equals("Moving Average", StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    MA_Window_Value.Value = Math.Max(
                        MA_Window_Value.Minimum,
                        Math.Min(MA_Window_Value.Maximum, block.WindowSize)
                    );
                }
                catch
                {
                    // Safety fallback in case of invalid range
                    MA_Window_Value.Value = MA_Window_Value.Minimum;
                }
            }
            else
            {
                // Optional: clear or disable window size if not MA
                MA_Window_Value.Value = MA_Window_Value.Minimum;
                // or MA_Window_Value.Enabled = false;
            }

            // 🟢 Set filter order
            if (block.Order > 0)
            {
                string orderStr = block.Order.ToString();

                if (Order_Value.Items.Contains(orderStr))
                {
                    Order_Value.SelectedItem = orderStr;
                }
                else
                {
                    // If it's not in the list, set it as text or add dynamically
                    Order_Value.Text = orderStr;

                }
            }


            // 🟢 Set cutoff frequencies depending on filter type
            switch (block.Mode)
            {
                case "High Pass":
                    if (block.F1 != null && block.F1.Length > 0)
                        F1_Value.Text = block.F1[0].ToString("0.###");
                    else
                        F1_Value.Text = "";

                    F2_Value.Text = ""; // not used for HP
                    break;

                case "Low Pass":
                    if (block.F2 != null && block.F2.Length > 0)
                        F1_Value.Text = block.F2[0].ToString("0.###");
                    else
                        F1_Value.Text = "";

                    F2_Value.Text = ""; // not used for LP
                    break;

                case "Band Pass":
                case "Band Stop":
                    if (block.F1 != null && block.F1.Length > 0)
                        F1_Value.Text = block.F1[0].ToString("0.###");
                    else
                        F1_Value.Text = "";

                    if (block.F2 != null && block.F2.Length > 0)
                        F2_Value.Text = block.F2[0].ToString("0.###");
                    else
                        F2_Value.Text = "";
                    break;

                case "Moving Average":
                    // No cutoff frequency for MA
                    F1_Value.Text = "";
                    F2_Value.Text = "";
                    break;

                default:
                    F1_Value.Text = "";
                    F2_Value.Text = "";
                    break;
            }



            // 🟢 Set sampling frequency
            if (block.SampleRate > 0)
            {
                SampleRate_Value.Text = block.SampleRate.ToString();
            }
            else
            {
                SampleRate_Value.Text = "";
            }

            // --- Biquad Coefficients ---

            // Section 1
            Biquad_Section1_B0.Text = block.B0.Length > 0 ? block.B0[0].ToString() : "";
            Biquad_Section1_B1.Text = block.B1.Length > 0 ? block.B1[0].ToString() : "";
            Biquad_Section1_B2.Text = block.B2.Length > 0 ? block.B2[0].ToString() : "";
            Biquad_Section1_A1.Text = block.A1.Length > 0 ? block.A1[0].ToString() : "";
            Biquad_Section1_A2.Text = block.A2.Length > 0 ? block.A2[0].ToString() : "";

            // Section 2
            Biquad_Section2_B0.Text = block.B0.Length > 1 ? block.B0[1].ToString() : "";
            Biquad_Section2_B1.Text = block.B1.Length > 1 ? block.B1[1].ToString() : "";
            Biquad_Section2_B2.Text = block.B2.Length > 1 ? block.B2[1].ToString() : "";
            Biquad_Section2_A1.Text = block.A1.Length > 1 ? block.A1[1].ToString() : "";
            Biquad_Section2_A2.Text = block.A2.Length > 1 ? block.A2[1].ToString() : "";

            // Section 3
            Biquad_Section3_B0.Text = block.B0.Length > 2 ? block.B0[2].ToString() : "";
            Biquad_Section3_B1.Text = block.B1.Length > 2 ? block.B1[2].ToString() : "";
            Biquad_Section3_B2.Text = block.B2.Length > 2 ? block.B2[2].ToString() : "";
            Biquad_Section3_A1.Text = block.A1.Length > 2 ? block.A1[2].ToString() : "";
            Biquad_Section3_A2.Text = block.A2.Length > 2 ? block.A2[2].ToString() : "";


            isInitializing = false; // ✅ allow events to fire again

            ComputeBiquadFilter();

        }

        private void Apply_Filter(object sender, EventArgs e)
        {
            try
            {
                // --- 1️⃣ Determine if this is a new block or editing existing ---
                bool isNewBlock = currentBlock == null;

                Block targetBlock = isNewBlock ? new Block() : currentBlock;

                // --- 2️⃣ Assign unique ID if new ---
                if (isNewBlock)
                {
                    // Generate ID like "B1", "B2", "B3" ...
                    int nextIdNum = 1;
                    if (_blocks.Count > 0)
                    {
                        var existingNums = _blocks
                            .Select(b => {
                                if (b.Id.StartsWith("B") && int.TryParse(b.Id.Substring(1), out int n)) return n;
                                return 0;
                            })
                            .ToList();
                        nextIdNum = existingNums.Max() + 1;
                    }
                    targetBlock.Id = "B" + nextIdNum;
                }

                // --- 3️⃣ Read new priority and signal ---
                int newPriority = (int)Periority_Value.Value;
                string signal = Filter_Signal.SelectedItem?.ToString() ?? targetBlock.Signal;

                // --- 4️⃣ Get all other blocks for this signal ---
                var signalBlocks = _blocks
                    .Where(b => b.Signal == signal && b.Id != targetBlock.Id)
                    .OrderBy(b => b.Priority)
                    .ToList();

                bool conflictExists = signalBlocks.Any(b => b.Priority == newPriority);

                if (conflictExists)
                {
                    var result = MessageBox.Show(
                        $"Priority {newPriority} already exists for {signal}.\n" +
                        $"Would you like to insert this filter there and shift others accordingly?",
                        "Confirm Priority Shift",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );
                    if (result != DialogResult.Yes)
                        return;
                }

                // --- 5️⃣ Insert target block at the right spot ---
                int insertIndex = Math.Max(0, Math.Min(newPriority - 1, signalBlocks.Count));
                signalBlocks.Insert(insertIndex, targetBlock);

                // --- 6️⃣ Re-assign normalized priorities (1..N) ---
                int p = 1;
                foreach (var b in signalBlocks)
                    b.Priority = p++;

                // --- 7️⃣ Update target block settings ---
                targetBlock.Signal = signal;
                targetBlock.Priority = newPriority;
                targetBlock.FilterImplementation = Filter_Type.SelectedItem?.ToString() ?? targetBlock.FilterImplementation;
                targetBlock.Order = int.TryParse(Order_Value.SelectedItem?.ToString(), out int order) ? order : targetBlock.Order;
                targetBlock.SampleRate = double.TryParse(SampleRate_Value?.Text, out double fs) ? fs : targetBlock.SampleRate;

                if (Filter_Type.SelectedItem != null &&
                   Filter_Type.SelectedItem.ToString() == "Moving Average")
                {
                    // Filter_Type exists AND is "Moving Average"
                    targetBlock.Mode = "Moving Average"; // or whatever you want to assign
                    targetBlock.Method = "—";
                }
                else
                {
                    targetBlock.Method = Method_Value.SelectedItem?.ToString() ?? targetBlock.Method;
                    // Filter_Type is either null or not "Moving Average"
                    targetBlock.Mode = Mode_Value.SelectedItem?.ToString() ?? targetBlock.Mode;
                }

                // --- 8️⃣ Frequencies / window ---
                switch (targetBlock.Mode)
                {
                    case "High Pass":
                        targetBlock.F1 = new double[] { double.TryParse(F1_Value.Text, out double f1hp) ? f1hp : 0 };
                        targetBlock.F2 = Array.Empty<double>();
                        targetBlock.WindowSize = 0;
                        break;

                    case "Low Pass":
                        targetBlock.F1 = Array.Empty<double>();
                        targetBlock.F2 = new double[] { double.TryParse(F1_Value.Text, out double f1lp) ? f1lp : 0 };
                        targetBlock.WindowSize = 0;
                        break;

                    case "Band Pass":
                    case "Band Stop":
                        targetBlock.F1 = new double[] { double.TryParse(F1_Value.Text, out double f1bp) ? f1bp : 0 };
                        targetBlock.F2 = new double[] { double.TryParse(F2_Value.Text, out double f2bp) ? f2bp : 0 };
                        targetBlock.WindowSize = 0;
                        break;

                    case "Moving Average":
                        targetBlock.WindowSize = (int)MA_Window_Value.Value;
                        targetBlock.F1 = Array.Empty<double>();
                        targetBlock.F2 = Array.Empty<double>();
                        break;

                    default:
                        targetBlock.F1 = Array.Empty<double>();
                        targetBlock.F2 = Array.Empty<double>();
                        targetBlock.WindowSize = 0;
                        break;
                }

                // --- 9️⃣ Biquad coefficients ---
                targetBlock.B0 = new double[]
                {
            double.TryParse(Biquad_Section1_B0.Text, out double b01) ? b01 : 0,
            double.TryParse(Biquad_Section2_B0.Text, out double b02) ? b02 : 0,
            double.TryParse(Biquad_Section3_B0.Text, out double b03) ? b03 : 0
                };

                targetBlock.B1 = new double[]
                {
            double.TryParse(Biquad_Section1_B1.Text, out double b11) ? b11 : 0,
            double.TryParse(Biquad_Section2_B1.Text, out double b12) ? b12 : 0,
            double.TryParse(Biquad_Section3_B1.Text, out double b13) ? b13 : 0
                };

                targetBlock.B2 = new double[]
                {
            double.TryParse(Biquad_Section1_B2.Text, out double b21) ? b21 : 0,
            double.TryParse(Biquad_Section2_B2.Text, out double b22) ? b22 : 0,
            double.TryParse(Biquad_Section3_B2.Text, out double b23) ? b23 : 0
                };

                targetBlock.A1 = new double[]
                {
            double.TryParse(Biquad_Section1_A1.Text, out double a11) ? a11 : 0,
            double.TryParse(Biquad_Section2_A1.Text, out double a12) ? a12 : 0,
            double.TryParse(Biquad_Section3_A1.Text, out double a13) ? a13 : 0
                };

                targetBlock.A2 = new double[]
                {
            double.TryParse(Biquad_Section1_A2.Text, out double a21) ? a21 : 0,
            double.TryParse(Biquad_Section2_A2.Text, out double a22) ? a22 : 0,
            double.TryParse(Biquad_Section3_A2.Text, out double a23) ? a23 : 0
                };

                // --- 🔟 Add to global list if new ---
                if (isNewBlock)
                    _blocks.Add(targetBlock);

                // --- 1️⃣1️⃣ Refresh panel and close ---
                ComputeBiquadFilter();
                _mainForm?.RefreshBlocksPanel();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving filter: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void Order_Value_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isInitializing) return;
            DesignFilter();

        }

        private void Filter_Analyse_Click(object sender, EventArgs e)
        {
            ComputeBiquadFilter();
        }


        public void ComputeBiquadFilter()
        {
            try
            {
                // ---- 1️⃣ Read values ----
                double fs = double.Parse(SampleRate_Value.Text);

                double b0 = double.Parse(Biquad_Section1_B0.Text);
                double b1 = double.Parse(Biquad_Section1_B1.Text);
                double b2 = double.Parse(Biquad_Section1_B2.Text);
                double a1 = double.Parse(Biquad_Section1_A1.Text);
                double a2 = double.Parse(Biquad_Section1_A2.Text);

                // ---- 2️⃣ Compute poles and zeros ----
                Complex[] zeros = SolveQuadratic(b0, b1, b2);
                Complex[] poles = SolveQuadratic(1.0, a1, a2);

                // ---- 3️⃣ Improved filter-type detection ----
                string filterType = "Unknown";
                double avgZero = (zeros[0].Real + zeros[1].Real) / 2.0;

                if (avgZero > 0.7 && avgZero < 1.3)
                    filterType = "High-Pass / DC Blocker";
                else if (avgZero < -0.7 && avgZero > -1.3)
                    filterType = "Low-Pass";
                else
                    filterType = "Band / Peaking / Unknown";

                // ---- 4️⃣ Estimate cutoff frequency ----
                double poleAngle = Math.Acos(poles[0].Real / poles[0].Magnitude);
                double cutoffHz = (poleAngle / (2 * Math.PI)) * fs;

                // ---- 5️⃣ Display filter type and cutoff ----
                FilterType.Text = $"Filter Type: {filterType}\nCutoff ≈ {cutoffHz:F1} Hz";
                FilterType.Font = new Font("Consolas", 9, FontStyle.Regular);

                // ---- 5️⃣ Display zeros and poles vertically with symbols ----
                string zPoleReport = "";

                // Zeros as circles (○)
                foreach (var z in zeros)
                {
                    zPoleReport += $"○ {z.Real:F2} + {z.Imaginary:F2}j\n";
                }

                // Poles as crosses (×)
                foreach (var p in poles)
                {
                    zPoleReport += $"× {p.Real:F2} + {p.Imaginary:F2}j\n";
                }

                // Pole magnitude and angle
                zPoleReport += $"|Pole| = {poles[0].Magnitude:F2}\n";
                zPoleReport += $"Angle = {poleAngle:F2} rad\n";

                // Assign to label
                Zeropoles_Value.Text = zPoleReport;
                Zeropoles_Value.Font = new Font("Consolas", 8, FontStyle.Regular);
                //Zeropoles_Value.Multiline = true;
                //Zeropoles_Value.ScrollBars = ScrollBars.Vertical;

                // ---- 6️⃣ Draw the plots ----
                DrawResponsePlot(Response_plot, fs, b0, b1, b2, a1, a2);
                DrawPoleZeroPlot(Z_plot, zeros, poles);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }


        private Complex[] SolveQuadratic(double a, double b, double c)
        {
            double disc = b * b - 4 * a * c;
            Complex sqrtDisc = Complex.Sqrt(new Complex(disc, 0));
            return new Complex[]
            {
            (-b + sqrtDisc) / (2 * a),
            (-b - sqrtDisc) / (2 * a)
            };
        }

        private void DesignFilter()
        {
            try
            {
                // --- 1️⃣ Read user input ---
                string type = Mode_Value.SelectedItem?.ToString() ?? "";
                double fs = double.Parse(SampleRate_Value.Text);

                double f1 = double.Parse(F1_Value.Text);
                double f2 = 0;
                if (!string.IsNullOrWhiteSpace(F2_Value.Text))
                    f2 = double.Parse(F2_Value.Text);

                int order = int.Parse(Order_Value.SelectedItem?.ToString() ?? "2");
                if (order < 2 || order > 6)
                {
                    MessageBox.Show("Order must be between 2 and 6.");
                    return;
                }

                // --- 2️⃣ Normalize frequencies ---
                double wp1 = 2 * Math.PI * f1 / fs;
                double wp2 = 2 * Math.PI * f2 / fs;

                // --- 3️⃣ Calculate number of biquad sections ---
                int nSections = (order + 1) / 2;

                // --- 4️⃣ Loop through sections ---
                for (int section = 0; section < nSections; section++)
                {
                    double theta = Math.PI * (2.0 * section + 1 + order) / (2.0 * order);
                    Complex pole = Complex.Exp(Complex.ImaginaryOne * theta);
                    double sigma = -pole.Real;
                    double omega = pole.Imaginary;

                    // --- Bilinear transform prewarp ---
                    double k1 = Math.Tan(wp1 / 2);
                    double k2 = wp2 > 0 ? Math.Tan(wp2 / 2) : 0;

                    double b0 = 0, b1 = 0, b2 = 0, a0 = 1, a1 = 0, a2 = 0;

                    if (type == "Low Pass")
                    {
                        double k = k1;
                        double norm = 1.0 / (1 + sigma * k + k * k);
                        b0 = k * k * norm;
                        b1 = 2 * b0;
                        b2 = b0;
                        a1 = 2 * (k * k - 1) * norm;
                        a2 = (1 - sigma * k + k * k) * norm;
                    }
                    else if (type == "High Pass")
                    {
                        double k = k1;
                        double norm = 1.0 / (1 + sigma * k + k * k);
                        b0 = 1 * norm;
                        b1 = -2 * b0;
                        b2 = b0;
                        a1 = 2 * (k * k - 1) * norm;
                        a2 = (1 - sigma * k + k * k) * norm;
                    }
                    else if (type == "Band Pass" || type == "Notch")
                    {
                        if (f2 <= 0)
                        {
                            MessageBox.Show("Please enter both F1 and F2 for Band filters.");
                            return;
                        }

                        double bw = k2 - k1;
                        double w0 = Math.Sqrt(k1 * k2);
                        double k = Math.Sin(w0) / Math.Cosh(bw / 2);
                        double norm = 1.0 / (1 + k / w0 + k * k);

                        if (type == "Band Pass")
                        {
                            b0 = k / w0 * norm;
                            b1 = 0;
                            b2 = -b0;
                        }
                        else // Notch (Band Reject)
                        {
                            b0 = 1;
                            b1 = -2 * Math.Cos(w0);
                            b2 = 1;
                        }

                        a1 = 2 * (k * k - 1) * norm;
                        a2 = (1 - k / w0 + k * k) * norm;
                    }
                    else
                    {
                        MessageBox.Show("Unsupported filter type selected.");
                        return;
                    }

                    // --- Normalize ---
                    b0 /= a0;
                    b1 /= a0;
                    b2 /= a0;
                    a1 /= a0;
                    a2 /= a0;

                    // --- Fill active sections ---
                    SetBiquadSection(section + 1, b0, b1, b2, a1, a2, true);
                }

                // --- 5️⃣ Clear and disable unused sections ---
                for (int section = nSections + 1; section <= 3; section++)
                    SetBiquadSection(section, 0, 0, 0, 0, 0, false);

                ComputeBiquadFilter();
            }
            catch (Exception ex)
            {
                //MessageBox.Show($"Error in filter design: {ex.Message}");
            }
        }

        private void SetBiquadSection(int section, double b0, double b1, double b2, double a1, double a2, bool enable)
        {
            WinFormsTextBox[] b = null;
            WinFormsTextBox[] a = null;

            switch (section)
            {
                case 1:
                    b = new WinFormsTextBox[] {
                (WinFormsTextBox)Biquad_Section1_B0,
                (WinFormsTextBox)Biquad_Section1_B1,
                (WinFormsTextBox)Biquad_Section1_B2
            };
                    a = new WinFormsTextBox[] {
                (WinFormsTextBox)Biquad_Section1_A1,
                (WinFormsTextBox)Biquad_Section1_A2
            };
                    break;

                case 2:
                    b = new WinFormsTextBox[] {
                (WinFormsTextBox)Biquad_Section2_B0,
                (WinFormsTextBox)Biquad_Section2_B1,
                (WinFormsTextBox)Biquad_Section2_B2
            };
                    a = new WinFormsTextBox[] {
                (WinFormsTextBox)Biquad_Section2_A1,
                (WinFormsTextBox)Biquad_Section2_A2
            };
                    break;

                case 3:
                    b = new WinFormsTextBox[] {
                (WinFormsTextBox)Biquad_Section3_B0,
                (WinFormsTextBox)Biquad_Section3_B1,
                (WinFormsTextBox)Biquad_Section3_B2
            };
                    a = new WinFormsTextBox[] {
                (WinFormsTextBox)Biquad_Section3_A1,
                (WinFormsTextBox)Biquad_Section3_A2
            };
                    break;

                default:
                    return;
            }

            if (enable)
            {
                b[0].Text = b0.ToString("F6");
                b[1].Text = b1.ToString("F6");
                b[2].Text = b2.ToString("F6");
                a[0].Text = a1.ToString("F6");
                a[1].Text = a2.ToString("F6");
            }
            else
            {
                foreach (var tb in b.Concat(a))
                {
                    //tb.Clear();
                    tb.Enabled = false;
                }
                return;
            }

            foreach (var tb in b.Concat(a))
                tb.Enabled = true;
        }



        private void DrawResponsePlot(Panel targetPanel, double fs, double b0, double b1, double b2, double a1, double a2)
        {
            targetPanel.Controls.Clear();

            Chart chart = new Chart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                BorderlineWidth = 0
            };

            ChartArea area = new ChartArea("Response")
            {
                BackColor = Color.Transparent
            };

            // Grid style
            area.AxisX.MajorGrid.LineColor = Color.FromArgb(220, 220, 220);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(220, 220, 220);

            // Font for both axes
            var axisFont = new Font("Arial", 6);
            area.AxisX.LabelStyle.Font = axisFont;
            area.AxisY.LabelStyle.Font = axisFont;

            area.AxisX.LabelStyle.Enabled = true;
            area.AxisX.LabelStyle.Format = "0";       // integers only
            area.AxisX.Title = "";

            area.AxisY.LabelStyle.Enabled = true;
            area.AxisY.LabelStyle.Format = "0";       // integers only
            area.AxisY.Title = "";

            chart.ChartAreas.Add(area);

            Series s = new Series("Magnitude")
            {
                ChartType = SeriesChartType.Line,
                Color = Color.FromArgb(40, 120, 220),
                BorderWidth = 2
            };
            chart.Series.Add(s);

            int nPoints = 400;
            for (int i = 0; i < nPoints; i++)
            {
                double freq = (fs / 2.0) * i / nPoints;
                double w = 2 * Math.PI * freq / fs;
                Complex ejw = Complex.Exp(-Complex.ImaginaryOne * w);
                Complex num = b0 + b1 * ejw + b2 * Complex.Pow(ejw, 2);
                Complex den = 1 + a1 * ejw + a2 * Complex.Pow(ejw, 2);
                double mag = 20 * Math.Log10(Math.Max((num / den).Magnitude, 1e-12));
                s.Points.AddXY(freq, mag);
            }

            // --- Dynamically set Y-axis min/max and interval (max 4 labels) ---
            double minY = s.Points.Select(p => p.YValues[0]).Min();
            double maxY = s.Points.Select(p => p.YValues[0]).Max();

            if (Math.Abs(maxY - minY) < 1e-6) maxY = minY + 1; // prevent zero range

            area.AxisY.Minimum = minY;
            area.AxisY.Maximum = maxY;

            double range = maxY - minY;
            area.AxisY.Interval = range / 3; // 3 intervals → 4 labels

            // X-axis interval
            area.AxisX.Interval = fs / 5; // reduce number of labels

            targetPanel.Controls.Add(chart);
        }



        // === 🎯 Pole-Zero Plot ===
        private void DrawPoleZeroPlot(Panel targetPanel, Complex[] zeros, Complex[] poles)
        {
            targetPanel.Controls.Clear();

            Chart chart = new Chart
            {
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent
            };

            ChartArea area = new ChartArea("PZ")
            {
                BackColor = Color.Transparent
            };
            area.AxisX.Minimum = -1.2;
            area.AxisX.Maximum = 1.2;
            area.AxisY.Minimum = -1.2;
            area.AxisY.Maximum = 1.2;
            area.AxisX.MajorGrid.LineColor = Color.FromArgb(220, 220, 220);
            area.AxisY.MajorGrid.LineColor = Color.FromArgb(220, 220, 220);

            // Small uniform font
            var axisFont = new Font("Arial", 6);

            // Reduce number of labels to roughly half
            area.AxisX.LabelStyle.Enabled = true;
            area.AxisX.LabelStyle.Font = axisFont;
            area.AxisX.LabelStyle.Format = "0.##";
            area.AxisX.Interval = 1.0;   // fewer labels
            area.AxisX.Title = "";

            area.AxisY.LabelStyle.Enabled = true;
            area.AxisY.LabelStyle.Font = axisFont;
            area.AxisY.LabelStyle.Format = "0.##";
            area.AxisY.Interval = 1.0;   // fewer labels
            area.AxisY.Title = "";

            chart.ChartAreas.Add(area);

            // Unit circle
            Series circle = new Series("Unit Circle")
            {
                ChartType = SeriesChartType.Line,
                Color = Color.Gray,
                BorderDashStyle = ChartDashStyle.Dash,
                BorderWidth = 1
            };
            for (int i = 0; i <= 360; i++)
            {
                double ang = i * Math.PI / 180;
                circle.Points.AddXY(Math.Cos(ang), Math.Sin(ang));
            }
            chart.Series.Add(circle);

            // Zeros
            Series zSeries = new Series("Zeros")
            {
                ChartType = SeriesChartType.Point,
                MarkerStyle = MarkerStyle.Circle,
                MarkerSize = 8,
                Color = Color.FromArgb(0, 120, 255)
            };
            foreach (var z in zeros)
                zSeries.Points.AddXY(z.Real, z.Imaginary);
            chart.Series.Add(zSeries);

            // Poles
            Series pSeries = new Series("Poles")
            {
                ChartType = SeriesChartType.Point,
                MarkerStyle = MarkerStyle.Cross,
                MarkerSize = 10,
                Color = Color.FromArgb(220, 50, 50)
            };
            foreach (var p in poles)
                pSeries.Points.AddXY(p.Real, p.Imaginary);
            chart.Series.Add(pSeries);

            // Remove legend
            chart.Legends.Clear();

            targetPanel.Controls.Add(chart);
        }

        private void Cancel_Add_Filter_Click(object sender, EventArgs e)
        {
            this.Close();  // closes the current Add_Filter window
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selected = Mode_Value.SelectedItem?.ToString() ?? "";

            // Hide everything first (safe default)
            F1_Label.Visible = false;
            F1_Value.Visible = false;
            HZ1.Visible = false;
            F2_Label.Visible = false;
            F2_Value.Visible = false;
            HZ2.Visible = false;

            // Then show depending on the selected type
            switch (selected)
            {
                case "High Pass":
                case "Low Pass":
                    F1_Label.Visible = true;
                    F1_Value.Visible = true;
                    HZ1.Visible = true;
                    break;

                case "Notch":
                case "Band Pass":
                    F1_Label.Visible = true;
                    F1_Value.Visible = true;
                    HZ1.Visible = true;
                    F2_Label.Visible = true;
                    F2_Value.Visible = true;
                    HZ2.Visible = true;
                    break;
            }

            DesignFilter();
        }

        private void F1_Value_TextChanged(object sender, EventArgs e)
        {
            if (isInitializing) return;
            DesignFilter();
        }

        private void SampleRate_Value_TextChanged(object sender, EventArgs e)
        {
            if (isInitializing) return;
            DesignFilter();
        }

        private void F2_Value_TextChanged(object sender, EventArgs e)
        {
            if (isInitializing) return;
            DesignFilter();
        }

        private void Periority_ValueChanged(object sender, EventArgs e)
        {

        }

        private void Mode_Label_Click(object sender, EventArgs e)
        {

        }

        private void Filter_Remove_Button_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentBlock == null)
                {
                    MessageBox.Show("No filter is currently selected to remove.", "Remove Filter",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // 1️⃣ Ask for confirmation
                var confirm = MessageBox.Show(
                    $"Are you sure you want to this filter from signal '{currentBlock.Signal}'?",
                    "Confirm Removal",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning
                );

                if (confirm != DialogResult.Yes)
                    return;

                // 2️⃣ Remove the block from the global list
                _blocks.Remove(currentBlock);

                // 3️⃣ Re-sort remaining blocks for this signal
                var signalBlocks = _blocks
                    .Where(b => b.Signal == currentBlock.Signal)
                    .OrderBy(b => b.Priority)
                    .ToList();

                int p = 1;
                foreach (var b in signalBlocks)
                    b.Priority = p++;

                // 4️⃣ Refresh UI on main page
                _mainForm?.RefreshBlocksPanel();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error removing filter: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
