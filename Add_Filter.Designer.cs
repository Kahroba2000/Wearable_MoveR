namespace MoveR_Wearable
{
    partial class Add_Filter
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
            this.Apply_Add_Filter = new System.Windows.Forms.Button();
            this.Cancel_Add_Filter = new System.Windows.Forms.Button();
            this.Filter_Signal = new System.Windows.Forms.ComboBox();
            this.Metric_Label = new System.Windows.Forms.Label();
            this.Filter_Type_Label = new System.Windows.Forms.Label();
            this.Filter_Type = new System.Windows.Forms.ComboBox();
            this.Periority_Label = new System.Windows.Forms.Label();
            this.Periority_Value = new System.Windows.Forms.NumericUpDown();
            this.Order_Value = new System.Windows.Forms.ComboBox();
            this.Filter_Order_Label = new System.Windows.Forms.Label();
            this.IIR_GroupBox = new System.Windows.Forms.GroupBox();
            this.Filter_Panel = new System.Windows.Forms.Panel();
            this.Zeropoles_Value = new System.Windows.Forms.Label();
            this.Z_plot = new System.Windows.Forms.Panel();
            this.Response_plot = new System.Windows.Forms.Panel();
            this.Filter_Analyse = new System.Windows.Forms.Button();
            this.FilterType = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.Biquad_Section3_A2 = new System.Windows.Forms.TextBox();
            this.Biquad_Section3_A1 = new System.Windows.Forms.TextBox();
            this.Biquad_Section3_B2 = new System.Windows.Forms.TextBox();
            this.Biquad_Section3_B1 = new System.Windows.Forms.TextBox();
            this.Biquad_Section3_B0 = new System.Windows.Forms.TextBox();
            this.Biquad_Section2_A2 = new System.Windows.Forms.TextBox();
            this.Biquad_Section2_A1 = new System.Windows.Forms.TextBox();
            this.Biquad_Section2_B2 = new System.Windows.Forms.TextBox();
            this.Biquad_Section2_B1 = new System.Windows.Forms.TextBox();
            this.Biquad_Section2_B0 = new System.Windows.Forms.TextBox();
            this.Biquad_Section1_A2 = new System.Windows.Forms.TextBox();
            this.Biquad_Section1_A1 = new System.Windows.Forms.TextBox();
            this.Biquad_Section1_B2 = new System.Windows.Forms.TextBox();
            this.Biquad_Section1_B1 = new System.Windows.Forms.TextBox();
            this.Biquad_Section1_B0 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.MA_Window_Value = new System.Windows.Forms.NumericUpDown();
            this.SR_Label = new System.Windows.Forms.Label();
            this.SampleRate_Value = new System.Windows.Forms.TextBox();
            this.Method_Value = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.Mode_Label = new System.Windows.Forms.Label();
            this.Mode_Value = new System.Windows.Forms.ComboBox();
            this.F1_Label = new System.Windows.Forms.Label();
            this.F2_Label = new System.Windows.Forms.Label();
            this.F1_Value = new System.Windows.Forms.TextBox();
            this.F2_Value = new System.Windows.Forms.TextBox();
            this.HZ1 = new System.Windows.Forms.Label();
            this.HZ2 = new System.Windows.Forms.Label();
            this.Filter_Remove_Button = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.Periority_Value)).BeginInit();
            this.IIR_GroupBox.SuspendLayout();
            this.Filter_Panel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MA_Window_Value)).BeginInit();
            this.SuspendLayout();
            // 
            // Apply_Add_Filter
            // 
            this.Apply_Add_Filter.Location = new System.Drawing.Point(461, 453);
            this.Apply_Add_Filter.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Apply_Add_Filter.Name = "Apply_Add_Filter";
            this.Apply_Add_Filter.Size = new System.Drawing.Size(75, 38);
            this.Apply_Add_Filter.TabIndex = 0;
            this.Apply_Add_Filter.Text = "Apply";
            this.Apply_Add_Filter.UseVisualStyleBackColor = true;
            this.Apply_Add_Filter.Click += new System.EventHandler(this.Apply_Filter);
            // 
            // Cancel_Add_Filter
            // 
            this.Cancel_Add_Filter.Location = new System.Drawing.Point(381, 453);
            this.Cancel_Add_Filter.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Cancel_Add_Filter.Name = "Cancel_Add_Filter";
            this.Cancel_Add_Filter.Size = new System.Drawing.Size(75, 38);
            this.Cancel_Add_Filter.TabIndex = 1;
            this.Cancel_Add_Filter.Text = "Cancel";
            this.Cancel_Add_Filter.UseVisualStyleBackColor = true;
            this.Cancel_Add_Filter.Click += new System.EventHandler(this.Cancel_Add_Filter_Click);
            // 
            // Filter_Signal
            // 
            this.Filter_Signal.FormattingEnabled = true;
            this.Filter_Signal.Items.AddRange(new object[] {
            "PPG",
            "GSR",
            "TEMPERTAURE",
            "ACCELEROMETRY",
            "ECG",
            "BIOZ"});
            this.Filter_Signal.Location = new System.Drawing.Point(67, 17);
            this.Filter_Signal.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Filter_Signal.Name = "Filter_Signal";
            this.Filter_Signal.Size = new System.Drawing.Size(97, 24);
            this.Filter_Signal.TabIndex = 2;
            // 
            // Metric_Label
            // 
            this.Metric_Label.AutoSize = true;
            this.Metric_Label.Location = new System.Drawing.Point(12, 20);
            this.Metric_Label.Name = "Metric_Label";
            this.Metric_Label.Size = new System.Drawing.Size(48, 16);
            this.Metric_Label.TabIndex = 3;
            this.Metric_Label.Text = "Signal:";
            // 
            // Filter_Type_Label
            // 
            this.Filter_Type_Label.AutoSize = true;
            this.Filter_Type_Label.Location = new System.Drawing.Point(205, 20);
            this.Filter_Type_Label.Name = "Filter_Type_Label";
            this.Filter_Type_Label.Size = new System.Drawing.Size(39, 16);
            this.Filter_Type_Label.TabIndex = 4;
            this.Filter_Type_Label.Text = "Filter:";
            // 
            // Filter_Type
            // 
            this.Filter_Type.FormattingEnabled = true;
            this.Filter_Type.Items.AddRange(new object[] {
            "IIR",
            "Moving Average",
            "FIR"});
            this.Filter_Type.Location = new System.Drawing.Point(251, 17);
            this.Filter_Type.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Filter_Type.Name = "Filter_Type";
            this.Filter_Type.Size = new System.Drawing.Size(97, 24);
            this.Filter_Type.TabIndex = 5;
            // 
            // Periority_Label
            // 
            this.Periority_Label.AutoSize = true;
            this.Periority_Label.Location = new System.Drawing.Point(12, 80);
            this.Periority_Label.Name = "Periority_Label";
            this.Periority_Label.Size = new System.Drawing.Size(59, 16);
            this.Periority_Label.TabIndex = 6;
            this.Periority_Label.Text = "Periority:";
            // 
            // Periority_Value
            // 
            this.Periority_Value.Location = new System.Drawing.Point(67, 78);
            this.Periority_Value.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Periority_Value.Name = "Periority_Value";
            this.Periority_Value.Size = new System.Drawing.Size(99, 22);
            this.Periority_Value.TabIndex = 7;
            this.Periority_Value.ValueChanged += new System.EventHandler(this.Periority_ValueChanged);
            // 
            // Order_Value
            // 
            this.Order_Value.FormattingEnabled = true;
            this.Order_Value.Items.AddRange(new object[] {
            "2",
            "4",
            "6"});
            this.Order_Value.Location = new System.Drawing.Point(107, 110);
            this.Order_Value.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Order_Value.Name = "Order_Value";
            this.Order_Value.Size = new System.Drawing.Size(49, 24);
            this.Order_Value.TabIndex = 9;
            this.Order_Value.SelectedIndexChanged += new System.EventHandler(this.Order_Value_SelectedIndexChanged);
            // 
            // Filter_Order_Label
            // 
            this.Filter_Order_Label.AutoSize = true;
            this.Filter_Order_Label.Location = new System.Drawing.Point(61, 112);
            this.Filter_Order_Label.Name = "Filter_Order_Label";
            this.Filter_Order_Label.Size = new System.Drawing.Size(44, 16);
            this.Filter_Order_Label.TabIndex = 8;
            this.Filter_Order_Label.Text = "Order:";
            // 
            // IIR_GroupBox
            // 
            this.IIR_GroupBox.Controls.Add(this.Filter_Panel);
            this.IIR_GroupBox.Controls.Add(this.label9);
            this.IIR_GroupBox.Controls.Add(this.label8);
            this.IIR_GroupBox.Controls.Add(this.label7);
            this.IIR_GroupBox.Controls.Add(this.label6);
            this.IIR_GroupBox.Controls.Add(this.label5);
            this.IIR_GroupBox.Controls.Add(this.label4);
            this.IIR_GroupBox.Controls.Add(this.label3);
            this.IIR_GroupBox.Controls.Add(this.label2);
            this.IIR_GroupBox.Controls.Add(this.Biquad_Section3_A2);
            this.IIR_GroupBox.Controls.Add(this.Biquad_Section3_A1);
            this.IIR_GroupBox.Controls.Add(this.Biquad_Section3_B2);
            this.IIR_GroupBox.Controls.Add(this.Biquad_Section3_B1);
            this.IIR_GroupBox.Controls.Add(this.Biquad_Section3_B0);
            this.IIR_GroupBox.Controls.Add(this.Biquad_Section2_A2);
            this.IIR_GroupBox.Controls.Add(this.Biquad_Section2_A1);
            this.IIR_GroupBox.Controls.Add(this.Biquad_Section2_B2);
            this.IIR_GroupBox.Controls.Add(this.Biquad_Section2_B1);
            this.IIR_GroupBox.Controls.Add(this.Biquad_Section2_B0);
            this.IIR_GroupBox.Controls.Add(this.Biquad_Section1_A2);
            this.IIR_GroupBox.Controls.Add(this.Biquad_Section1_A1);
            this.IIR_GroupBox.Controls.Add(this.Biquad_Section1_B2);
            this.IIR_GroupBox.Controls.Add(this.Biquad_Section1_B1);
            this.IIR_GroupBox.Controls.Add(this.Biquad_Section1_B0);
            this.IIR_GroupBox.Location = new System.Drawing.Point(15, 139);
            this.IIR_GroupBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.IIR_GroupBox.Name = "IIR_GroupBox";
            this.IIR_GroupBox.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.IIR_GroupBox.Size = new System.Drawing.Size(527, 319);
            this.IIR_GroupBox.TabIndex = 10;
            this.IIR_GroupBox.TabStop = false;
            this.IIR_GroupBox.Text = "IIR";
            // 
            // Filter_Panel
            // 
            this.Filter_Panel.Controls.Add(this.Zeropoles_Value);
            this.Filter_Panel.Controls.Add(this.Z_plot);
            this.Filter_Panel.Controls.Add(this.Response_plot);
            this.Filter_Panel.Controls.Add(this.Filter_Analyse);
            this.Filter_Panel.Controls.Add(this.FilterType);
            this.Filter_Panel.Location = new System.Drawing.Point(9, 110);
            this.Filter_Panel.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Filter_Panel.Name = "Filter_Panel";
            this.Filter_Panel.Size = new System.Drawing.Size(512, 199);
            this.Filter_Panel.TabIndex = 21;
            // 
            // Zeropoles_Value
            // 
            this.Zeropoles_Value.AutoSize = true;
            this.Zeropoles_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Zeropoles_Value.Location = new System.Drawing.Point(371, 22);
            this.Zeropoles_Value.Name = "Zeropoles_Value";
            this.Zeropoles_Value.Size = new System.Drawing.Size(11, 15);
            this.Zeropoles_Value.TabIndex = 5;
            this.Zeropoles_Value.Text = "-";
            // 
            // Z_plot
            // 
            this.Z_plot.Location = new System.Drawing.Point(185, 12);
            this.Z_plot.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Z_plot.Name = "Z_plot";
            this.Z_plot.Size = new System.Drawing.Size(168, 132);
            this.Z_plot.TabIndex = 4;
            // 
            // Response_plot
            // 
            this.Response_plot.Location = new System.Drawing.Point(9, 12);
            this.Response_plot.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Response_plot.Name = "Response_plot";
            this.Response_plot.Size = new System.Drawing.Size(171, 132);
            this.Response_plot.TabIndex = 3;
            // 
            // Filter_Analyse
            // 
            this.Filter_Analyse.FlatAppearance.BorderSize = 0;
            this.Filter_Analyse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Filter_Analyse.Image = global::MoveR_Wearable.Properties.Resources.Ref;
            this.Filter_Analyse.Location = new System.Drawing.Point(477, 166);
            this.Filter_Analyse.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Filter_Analyse.Name = "Filter_Analyse";
            this.Filter_Analyse.Size = new System.Drawing.Size(31, 30);
            this.Filter_Analyse.TabIndex = 0;
            this.Filter_Analyse.UseVisualStyleBackColor = true;
            this.Filter_Analyse.Click += new System.EventHandler(this.Filter_Analyse_Click);
            // 
            // FilterType
            // 
            this.FilterType.AutoSize = true;
            this.FilterType.Location = new System.Drawing.Point(9, 146);
            this.FilterType.Name = "FilterType";
            this.FilterType.Size = new System.Drawing.Size(51, 16);
            this.FilterType.TabIndex = 1;
            this.FilterType.Text = "label12";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(447, 11);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(22, 16);
            this.label9.TabIndex = 20;
            this.label9.Text = "a2";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(369, 11);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(22, 16);
            this.label8.TabIndex = 19;
            this.label8.Text = "a1";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(295, 11);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(22, 16);
            this.label7.TabIndex = 18;
            this.label7.Text = "b2";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(215, 10);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(22, 16);
            this.label6.TabIndex = 17;
            this.label6.Text = "b1";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(135, 10);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(22, 16);
            this.label5.TabIndex = 16;
            this.label5.Text = "b0";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(5, 87);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(63, 16);
            this.label4.TabIndex = 15;
            this.label4.Text = "Biquad 3:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(5, 60);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(63, 16);
            this.label3.TabIndex = 14;
            this.label3.Text = "Biquad 2:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(5, 34);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(63, 16);
            this.label2.TabIndex = 13;
            this.label2.Text = "Biquad 1:";
            // 
            // Biquad_Section3_A2
            // 
            this.Biquad_Section3_A2.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Biquad_Section3_A2.Location = new System.Drawing.Point(428, 82);
            this.Biquad_Section3_A2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Biquad_Section3_A2.Name = "Biquad_Section3_A2";
            this.Biquad_Section3_A2.Size = new System.Drawing.Size(72, 20);
            this.Biquad_Section3_A2.TabIndex = 14;
            this.Biquad_Section3_A2.Text = "0.0";
            // 
            // Biquad_Section3_A1
            // 
            this.Biquad_Section3_A1.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Biquad_Section3_A1.Location = new System.Drawing.Point(349, 82);
            this.Biquad_Section3_A1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Biquad_Section3_A1.Name = "Biquad_Section3_A1";
            this.Biquad_Section3_A1.Size = new System.Drawing.Size(72, 20);
            this.Biquad_Section3_A1.TabIndex = 13;
            this.Biquad_Section3_A1.Text = "0.0";
            // 
            // Biquad_Section3_B2
            // 
            this.Biquad_Section3_B2.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Biquad_Section3_B2.Location = new System.Drawing.Point(272, 82);
            this.Biquad_Section3_B2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Biquad_Section3_B2.Name = "Biquad_Section3_B2";
            this.Biquad_Section3_B2.Size = new System.Drawing.Size(72, 20);
            this.Biquad_Section3_B2.TabIndex = 12;
            this.Biquad_Section3_B2.Text = "0.0";
            // 
            // Biquad_Section3_B1
            // 
            this.Biquad_Section3_B1.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Biquad_Section3_B1.Location = new System.Drawing.Point(195, 82);
            this.Biquad_Section3_B1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Biquad_Section3_B1.Name = "Biquad_Section3_B1";
            this.Biquad_Section3_B1.Size = new System.Drawing.Size(72, 20);
            this.Biquad_Section3_B1.TabIndex = 11;
            this.Biquad_Section3_B1.Text = "0.0";
            // 
            // Biquad_Section3_B0
            // 
            this.Biquad_Section3_B0.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Biquad_Section3_B0.Location = new System.Drawing.Point(116, 82);
            this.Biquad_Section3_B0.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Biquad_Section3_B0.Name = "Biquad_Section3_B0";
            this.Biquad_Section3_B0.Size = new System.Drawing.Size(72, 20);
            this.Biquad_Section3_B0.TabIndex = 10;
            this.Biquad_Section3_B0.Text = "1.0";
            // 
            // Biquad_Section2_A2
            // 
            this.Biquad_Section2_A2.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Biquad_Section2_A2.Location = new System.Drawing.Point(428, 57);
            this.Biquad_Section2_A2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Biquad_Section2_A2.Name = "Biquad_Section2_A2";
            this.Biquad_Section2_A2.Size = new System.Drawing.Size(72, 20);
            this.Biquad_Section2_A2.TabIndex = 9;
            this.Biquad_Section2_A2.Text = "0.0";
            // 
            // Biquad_Section2_A1
            // 
            this.Biquad_Section2_A1.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Biquad_Section2_A1.Location = new System.Drawing.Point(349, 57);
            this.Biquad_Section2_A1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Biquad_Section2_A1.Name = "Biquad_Section2_A1";
            this.Biquad_Section2_A1.Size = new System.Drawing.Size(72, 20);
            this.Biquad_Section2_A1.TabIndex = 8;
            this.Biquad_Section2_A1.Text = "0.0";
            // 
            // Biquad_Section2_B2
            // 
            this.Biquad_Section2_B2.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Biquad_Section2_B2.Location = new System.Drawing.Point(272, 57);
            this.Biquad_Section2_B2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Biquad_Section2_B2.Name = "Biquad_Section2_B2";
            this.Biquad_Section2_B2.Size = new System.Drawing.Size(72, 20);
            this.Biquad_Section2_B2.TabIndex = 7;
            this.Biquad_Section2_B2.Text = "0.0";
            // 
            // Biquad_Section2_B1
            // 
            this.Biquad_Section2_B1.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Biquad_Section2_B1.Location = new System.Drawing.Point(195, 57);
            this.Biquad_Section2_B1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Biquad_Section2_B1.Name = "Biquad_Section2_B1";
            this.Biquad_Section2_B1.Size = new System.Drawing.Size(72, 20);
            this.Biquad_Section2_B1.TabIndex = 6;
            this.Biquad_Section2_B1.Text = "0.0";
            // 
            // Biquad_Section2_B0
            // 
            this.Biquad_Section2_B0.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Biquad_Section2_B0.Location = new System.Drawing.Point(116, 57);
            this.Biquad_Section2_B0.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Biquad_Section2_B0.Name = "Biquad_Section2_B0";
            this.Biquad_Section2_B0.Size = new System.Drawing.Size(72, 20);
            this.Biquad_Section2_B0.TabIndex = 5;
            this.Biquad_Section2_B0.Text = "1.0";
            // 
            // Biquad_Section1_A2
            // 
            this.Biquad_Section1_A2.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Biquad_Section1_A2.Location = new System.Drawing.Point(428, 30);
            this.Biquad_Section1_A2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Biquad_Section1_A2.Name = "Biquad_Section1_A2";
            this.Biquad_Section1_A2.Size = new System.Drawing.Size(72, 20);
            this.Biquad_Section1_A2.TabIndex = 4;
            this.Biquad_Section1_A2.Text = "0.0";
            // 
            // Biquad_Section1_A1
            // 
            this.Biquad_Section1_A1.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Biquad_Section1_A1.Location = new System.Drawing.Point(349, 30);
            this.Biquad_Section1_A1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Biquad_Section1_A1.Name = "Biquad_Section1_A1";
            this.Biquad_Section1_A1.Size = new System.Drawing.Size(72, 20);
            this.Biquad_Section1_A1.TabIndex = 3;
            this.Biquad_Section1_A1.Text = "0.0";
            // 
            // Biquad_Section1_B2
            // 
            this.Biquad_Section1_B2.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Biquad_Section1_B2.Location = new System.Drawing.Point(272, 30);
            this.Biquad_Section1_B2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Biquad_Section1_B2.Name = "Biquad_Section1_B2";
            this.Biquad_Section1_B2.Size = new System.Drawing.Size(72, 20);
            this.Biquad_Section1_B2.TabIndex = 2;
            this.Biquad_Section1_B2.Text = "0.0";
            // 
            // Biquad_Section1_B1
            // 
            this.Biquad_Section1_B1.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Biquad_Section1_B1.Location = new System.Drawing.Point(195, 30);
            this.Biquad_Section1_B1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Biquad_Section1_B1.Name = "Biquad_Section1_B1";
            this.Biquad_Section1_B1.Size = new System.Drawing.Size(72, 20);
            this.Biquad_Section1_B1.TabIndex = 1;
            this.Biquad_Section1_B1.Text = "0.0";
            // 
            // Biquad_Section1_B0
            // 
            this.Biquad_Section1_B0.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Biquad_Section1_B0.Location = new System.Drawing.Point(116, 30);
            this.Biquad_Section1_B0.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Biquad_Section1_B0.Name = "Biquad_Section1_B0";
            this.Biquad_Section1_B0.Size = new System.Drawing.Size(72, 20);
            this.Biquad_Section1_B0.TabIndex = 0;
            this.Biquad_Section1_B0.Text = "1.0";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(173, 112);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(87, 16);
            this.label1.TabIndex = 11;
            this.label1.Text = "Window Size:";
            // 
            // MA_Window_Value
            // 
            this.MA_Window_Value.Location = new System.Drawing.Point(267, 112);
            this.MA_Window_Value.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MA_Window_Value.Name = "MA_Window_Value";
            this.MA_Window_Value.Size = new System.Drawing.Size(57, 22);
            this.MA_Window_Value.TabIndex = 12;
            // 
            // SR_Label
            // 
            this.SR_Label.AutoSize = true;
            this.SR_Label.Location = new System.Drawing.Point(331, 114);
            this.SR_Label.Name = "SR_Label";
            this.SR_Label.Size = new System.Drawing.Size(86, 16);
            this.SR_Label.TabIndex = 13;
            this.SR_Label.Text = "Sample Rate";
            // 
            // SampleRate_Value
            // 
            this.SampleRate_Value.Location = new System.Drawing.Point(417, 111);
            this.SampleRate_Value.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.SampleRate_Value.Name = "SampleRate_Value";
            this.SampleRate_Value.Size = new System.Drawing.Size(57, 22);
            this.SampleRate_Value.TabIndex = 14;
            this.SampleRate_Value.Text = "50";
            this.SampleRate_Value.TextChanged += new System.EventHandler(this.SampleRate_Value_TextChanged);
            // 
            // Method_Value
            // 
            this.Method_Value.FormattingEnabled = true;
            this.Method_Value.Items.AddRange(new object[] {
            "Elliptic",
            "Butterworth",
            "Chebyshev Type I",
            "Chebyshev Type II"});
            this.Method_Value.Location = new System.Drawing.Point(435, 17);
            this.Method_Value.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Method_Value.Name = "Method_Value";
            this.Method_Value.Size = new System.Drawing.Size(97, 24);
            this.Method_Value.TabIndex = 16;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(360, 21);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(55, 16);
            this.label10.TabIndex = 15;
            this.label10.Text = "Method:";
            // 
            // Mode_Label
            // 
            this.Mode_Label.AutoSize = true;
            this.Mode_Label.Location = new System.Drawing.Point(12, 51);
            this.Mode_Label.Name = "Mode_Label";
            this.Mode_Label.Size = new System.Drawing.Size(45, 16);
            this.Mode_Label.TabIndex = 17;
            this.Mode_Label.Text = "Mode:";
            this.Mode_Label.Click += new System.EventHandler(this.Mode_Label_Click);
            // 
            // Mode_Value
            // 
            this.Mode_Value.FormattingEnabled = true;
            this.Mode_Value.Items.AddRange(new object[] {
            "High Pass",
            "Low Pass",
            "Notch",
            "Band Pass"});
            this.Mode_Value.Location = new System.Drawing.Point(67, 48);
            this.Mode_Value.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Mode_Value.Name = "Mode_Value";
            this.Mode_Value.Size = new System.Drawing.Size(97, 24);
            this.Mode_Value.TabIndex = 18;
            this.Mode_Value.SelectedIndexChanged += new System.EventHandler(this.comboBox2_SelectedIndexChanged);
            // 
            // F1_Label
            // 
            this.F1_Label.AutoSize = true;
            this.F1_Label.Location = new System.Drawing.Point(205, 58);
            this.F1_Label.Name = "F1_Label";
            this.F1_Label.Size = new System.Drawing.Size(25, 16);
            this.F1_Label.TabIndex = 19;
            this.F1_Label.Text = "F1:";
            this.F1_Label.Visible = false;
            // 
            // F2_Label
            // 
            this.F2_Label.AutoSize = true;
            this.F2_Label.Location = new System.Drawing.Point(384, 58);
            this.F2_Label.Name = "F2_Label";
            this.F2_Label.Size = new System.Drawing.Size(25, 16);
            this.F2_Label.TabIndex = 20;
            this.F2_Label.Text = "F2:";
            this.F2_Label.Visible = false;
            // 
            // F1_Value
            // 
            this.F1_Value.Location = new System.Drawing.Point(251, 54);
            this.F1_Value.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.F1_Value.Name = "F1_Value";
            this.F1_Value.Size = new System.Drawing.Size(73, 22);
            this.F1_Value.TabIndex = 21;
            this.F1_Value.Text = "50";
            this.F1_Value.Visible = false;
            this.F1_Value.WordWrap = false;
            this.F1_Value.TextChanged += new System.EventHandler(this.F1_Value_TextChanged);
            // 
            // F2_Value
            // 
            this.F2_Value.Location = new System.Drawing.Point(435, 54);
            this.F2_Value.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.F2_Value.Name = "F2_Value";
            this.F2_Value.Size = new System.Drawing.Size(73, 22);
            this.F2_Value.TabIndex = 22;
            this.F2_Value.Text = "50";
            this.F2_Value.Visible = false;
            this.F2_Value.TextChanged += new System.EventHandler(this.F2_Value_TextChanged);
            // 
            // HZ1
            // 
            this.HZ1.AutoSize = true;
            this.HZ1.Location = new System.Drawing.Point(331, 54);
            this.HZ1.Name = "HZ1";
            this.HZ1.Size = new System.Drawing.Size(23, 16);
            this.HZ1.TabIndex = 23;
            this.HZ1.Text = "Hz";
            this.HZ1.Visible = false;
            // 
            // HZ2
            // 
            this.HZ2.AutoSize = true;
            this.HZ2.Location = new System.Drawing.Point(513, 54);
            this.HZ2.Name = "HZ2";
            this.HZ2.Size = new System.Drawing.Size(23, 16);
            this.HZ2.TabIndex = 24;
            this.HZ2.Text = "Hz";
            this.HZ2.Visible = false;
            // 
            // Filter_Remove_Button
            // 
            this.Filter_Remove_Button.ForeColor = System.Drawing.Color.IndianRed;
            this.Filter_Remove_Button.Location = new System.Drawing.Point(15, 463);
            this.Filter_Remove_Button.Name = "Filter_Remove_Button";
            this.Filter_Remove_Button.Size = new System.Drawing.Size(75, 31);
            this.Filter_Remove_Button.TabIndex = 25;
            this.Filter_Remove_Button.Text = "Remove";
            this.Filter_Remove_Button.UseVisualStyleBackColor = true;
            this.Filter_Remove_Button.Click += new System.EventHandler(this.Filter_Remove_Button_Click);
            // 
            // Add_Filter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(555, 496);
            this.Controls.Add(this.Filter_Remove_Button);
            this.Controls.Add(this.HZ2);
            this.Controls.Add(this.HZ1);
            this.Controls.Add(this.F2_Value);
            this.Controls.Add(this.F1_Value);
            this.Controls.Add(this.F2_Label);
            this.Controls.Add(this.F1_Label);
            this.Controls.Add(this.Mode_Value);
            this.Controls.Add(this.Mode_Label);
            this.Controls.Add(this.Method_Value);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.SampleRate_Value);
            this.Controls.Add(this.SR_Label);
            this.Controls.Add(this.MA_Window_Value);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.IIR_GroupBox);
            this.Controls.Add(this.Order_Value);
            this.Controls.Add(this.Filter_Order_Label);
            this.Controls.Add(this.Periority_Value);
            this.Controls.Add(this.Periority_Label);
            this.Controls.Add(this.Filter_Type);
            this.Controls.Add(this.Filter_Type_Label);
            this.Controls.Add(this.Metric_Label);
            this.Controls.Add(this.Filter_Signal);
            this.Controls.Add(this.Cancel_Add_Filter);
            this.Controls.Add(this.Apply_Add_Filter);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.Name = "Add_Filter";
            this.Text = "Add_Filter";
            ((System.ComponentModel.ISupportInitialize)(this.Periority_Value)).EndInit();
            this.IIR_GroupBox.ResumeLayout(false);
            this.IIR_GroupBox.PerformLayout();
            this.Filter_Panel.ResumeLayout(false);
            this.Filter_Panel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MA_Window_Value)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Apply_Add_Filter;
        private System.Windows.Forms.Button Cancel_Add_Filter;
        private System.Windows.Forms.ComboBox Filter_Signal;
        private System.Windows.Forms.Label Metric_Label;
        private System.Windows.Forms.Label Filter_Type_Label;
        private System.Windows.Forms.ComboBox Filter_Type;
        private System.Windows.Forms.Label Periority_Label;
        private System.Windows.Forms.NumericUpDown Periority_Value;
        private System.Windows.Forms.ComboBox Order_Value;
        private System.Windows.Forms.Label Filter_Order_Label;
        private System.Windows.Forms.GroupBox IIR_GroupBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown MA_Window_Value;
        private System.Windows.Forms.TextBox Biquad_Section1_A2;
        private System.Windows.Forms.TextBox Biquad_Section1_A1;
        private System.Windows.Forms.TextBox Biquad_Section1_B2;
        private System.Windows.Forms.TextBox Biquad_Section1_B1;
        private System.Windows.Forms.TextBox Biquad_Section1_B0;
        private System.Windows.Forms.TextBox Biquad_Section3_A2;
        private System.Windows.Forms.TextBox Biquad_Section3_A1;
        private System.Windows.Forms.TextBox Biquad_Section3_B2;
        private System.Windows.Forms.TextBox Biquad_Section3_B1;
        private System.Windows.Forms.TextBox Biquad_Section3_B0;
        private System.Windows.Forms.TextBox Biquad_Section2_A2;
        private System.Windows.Forms.TextBox Biquad_Section2_A1;
        private System.Windows.Forms.TextBox Biquad_Section2_B2;
        private System.Windows.Forms.TextBox Biquad_Section2_B1;
        private System.Windows.Forms.TextBox Biquad_Section2_B0;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label SR_Label;
        private System.Windows.Forms.TextBox SampleRate_Value;
        private System.Windows.Forms.ComboBox Method_Value;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label Mode_Label;
        private System.Windows.Forms.ComboBox Mode_Value;
        private System.Windows.Forms.Panel Filter_Panel;
        private System.Windows.Forms.Button Filter_Analyse;
        private System.Windows.Forms.Label FilterType;
        private System.Windows.Forms.Panel Z_plot;
        private System.Windows.Forms.Panel Response_plot;
        private System.Windows.Forms.Label Zeropoles_Value;
        private System.Windows.Forms.Label F1_Label;
        private System.Windows.Forms.Label F2_Label;
        private System.Windows.Forms.TextBox F1_Value;
        private System.Windows.Forms.TextBox F2_Value;
        private System.Windows.Forms.Label HZ1;
        private System.Windows.Forms.Label HZ2;
        private System.Windows.Forms.Button Filter_Remove_Button;
    }
}