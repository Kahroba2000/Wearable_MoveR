using System.Drawing;
using System.Windows.Forms;

namespace MoveR_Wearable
{
    partial class Form1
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.Wired = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.Offline_Plots = new System.Windows.Forms.GroupBox();
            this.Explorer = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.Dwnld_Prgrss = new System.Windows.Forms.ProgressBar();
            this.Explorer_View = new System.Windows.Forms.ListView();
            this.button2 = new System.Windows.Forms.Button();
            this.FLASH_CLEAR = new System.Windows.Forms.Button();
            this.Plots_off = new System.Windows.Forms.Panel();
            this.Offline_Plot_But = new System.Windows.Forms.Button();
            this.dateTimePicker2 = new System.Windows.Forms.DateTimePicker();
            this.Toolbox = new System.Windows.Forms.GroupBox();
            this.LOC_CHECKBOX = new System.Windows.Forms.CheckBox();
            this.Device_Model = new System.Windows.Forms.ComboBox();
            this.Off_Rec = new System.Windows.Forms.Button();
            this.Start_Rec = new System.Windows.Forms.Button();
            this.Start = new System.Windows.Forms.Button();
            this.Stop = new System.Windows.Forms.Button();
            this.Location_Req = new System.Windows.Forms.Button();
            this.ACT_CHECKBOX = new System.Windows.Forms.CheckBox();
            this.Sync = new System.Windows.Forms.Button();
            this.Ports = new System.Windows.Forms.ComboBox();
            this.BioZ_CHECKBOX = new System.Windows.Forms.CheckBox();
            this.Connect = new System.Windows.Forms.Button();
            this.ECG_CHECKBOX = new System.Windows.Forms.CheckBox();
            this.Stop_Rec = new System.Windows.Forms.Button();
            this.Temp_CHECKBOX = new System.Windows.Forms.CheckBox();
            this.ACC_CHECKBOX = new System.Windows.Forms.CheckBox();
            this.PPG_CHECKBOX = new System.Windows.Forms.CheckBox();
            this.GSR_CHECKBOX = new System.Windows.Forms.CheckBox();
            this.ALL_CHECKBOX = new System.Windows.Forms.CheckBox();
            this.Reset_But = new System.Windows.Forms.Button();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.panel2 = new System.Windows.Forms.Panel();
            this.Add_Filter = new System.Windows.Forms.Button();
            this.Upload_Settings = new System.Windows.Forms.Button();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.panel1 = new System.Windows.Forms.Panel();
            this.REG_APPLY = new System.Windows.Forms.Button();
            this.PPG_REgisters = new System.Windows.Forms.GroupBox();
            this.LED_SUB3_Label = new System.Windows.Forms.Label();
            this.LED_SUB3_Value = new System.Windows.Forms.NumericUpDown();
            this.LED_SUB2_Label = new System.Windows.Forms.Label();
            this.LED_SUB1_Label = new System.Windows.Forms.Label();
            this.PPG_CFG_Label = new System.Windows.Forms.Label();
            this.LED_SUB2_Value = new System.Windows.Forms.NumericUpDown();
            this.LED_SUB1_Value = new System.Windows.Forms.NumericUpDown();
            this.PPG_CFG_Value = new System.Windows.Forms.NumericUpDown();
            this.PPG_SINC_CFGB = new System.Windows.Forms.Label();
            this.PPG_SINC_CFGA = new System.Windows.Forms.Label();
            this.PPG_SINC_CFGB_Label = new System.Windows.Forms.Label();
            this.PPG_SINC_CFGA_Label = new System.Windows.Forms.Label();
            this.PPG_SINC_CFGB_Value = new System.Windows.Forms.NumericUpDown();
            this.PPG_SINC_CFGA_Value = new System.Windows.Forms.NumericUpDown();
            this.PPGMOD1_CFG3_Label = new System.Windows.Forms.Label();
            this.PPGMOD1_CFG2_Label = new System.Windows.Forms.Label();
            this.PPGMOD1_CFG1_Label = new System.Windows.Forms.Label();
            this.PPGMOD1_CFG3_Value = new System.Windows.Forms.NumericUpDown();
            this.PPGMOD1_CFG2_Value = new System.Windows.Forms.NumericUpDown();
            this.PPGMOD1_CFG1_Value = new System.Windows.Forms.NumericUpDown();
            this.PPG_Reg_Send = new System.Windows.Forms.CheckBox();
            this.PPG_FREQ_H_Label = new System.Windows.Forms.Label();
            this.PPG_FREQ_L_Label = new System.Windows.Forms.Label();
            this.LED1_ICTRL_Label = new System.Windows.Forms.Label();
            this.PPG_FREQ_H = new System.Windows.Forms.Label();
            this.PPG_FREQ_L = new System.Windows.Forms.Label();
            this.LED1_ICTRL = new System.Windows.Forms.Label();
            this.PPG_FREQ_H_Value = new System.Windows.Forms.NumericUpDown();
            this.PPG_FREQ_L_Value = new System.Windows.Forms.NumericUpDown();
            this.LED1_ICTRL_Value = new System.Windows.Forms.NumericUpDown();
            this.label3 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.ECG2_FREQ_L = new System.Windows.Forms.Label();
            this.ECG_FREQ_H = new System.Windows.Forms.Label();
            this.numericUpDown6 = new System.Windows.Forms.NumericUpDown();
            this.ECG_FREQ_L = new System.Windows.Forms.Label();
            this.numericUpDown5 = new System.Windows.Forms.NumericUpDown();
            this.ECG1_FREQ_L = new System.Windows.Forms.Label();
            this.numericUpDown4 = new System.Windows.Forms.NumericUpDown();
            this.ECG1_FREQ_H = new System.Windows.Forms.Label();
            this.numericUpDown3 = new System.Windows.Forms.NumericUpDown();
            this.ECG2_FREQ_H = new System.Windows.Forms.Label();
            this.numericUpDown2 = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.Power = new System.Windows.Forms.GroupBox();
            this.IF_CFG = new System.Windows.Forms.Label();
            this.IF_CFG_Label = new System.Windows.Forms.Label();
            this.IF_CFG_Value = new System.Windows.Forms.NumericUpDown();
            this.ISO_Label = new System.Windows.Forms.Label();
            this.CLK_ISO_Value = new System.Windows.Forms.NumericUpDown();
            this.Power_Reg_Send = new System.Windows.Forms.CheckBox();
            this.PWR_CFG_Value = new System.Windows.Forms.NumericUpDown();
            this.Pwr_label = new System.Windows.Forms.Label();
            this.CLK_CFG_Value = new System.Windows.Forms.NumericUpDown();
            this.CLK_LBL = new System.Windows.Forms.Label();
            this.serialPort1 = new System.IO.Ports.SerialPort(this.components);
            this.Plotter = new System.Windows.Forms.GroupBox();
            this.MA_Value = new System.Windows.Forms.NumericUpDown();
            this.Smooting_But = new System.Windows.Forms.Button();
            this.Dot_But = new System.Windows.Forms.Button();
            this.Marker_But = new System.Windows.Forms.Button();
            this.AUC_But = new System.Windows.Forms.Button();
            this.PPG_Label = new System.Windows.Forms.Label();
            this.IMU_Label = new System.Windows.Forms.Label();
            this.GSR_Label = new System.Windows.Forms.Label();
            this.Record_But = new System.Windows.Forms.Button();
            this.Plot_Reset = new System.Windows.Forms.Button();
            this.Interpolation_But = new System.Windows.Forms.Button();
            this.Autoscale_But = new System.Windows.Forms.Button();
            this.Plot_Panel_ACC = new System.Windows.Forms.Panel();
            this.Print_EN = new System.Windows.Forms.Button();
            this.Plot_Panel_GSR = new System.Windows.Forms.Panel();
            this.Plot_Panel_PPG = new System.Windows.Forms.Panel();
            this.Wearable_Values = new System.Windows.Forms.GroupBox();
            this.BATT_LVL = new System.Windows.Forms.Label();
            this.Batt_Label = new System.Windows.Forms.Label();
            this.HR_Label = new System.Windows.Forms.Label();
            this.Pedo_Label = new System.Windows.Forms.Label();
            this.Activity_Label = new System.Windows.Forms.Label();
            this.Temp_Label = new System.Windows.Forms.Label();
            this.pictureBox6 = new System.Windows.Forms.PictureBox();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.Reset_Pedometer = new System.Windows.Forms.Button();
            this.HR_Value = new System.Windows.Forms.Label();
            this.BATT_VLT = new System.Windows.Forms.Label();
            this.BATT_CUR = new System.Windows.Forms.Label();
            this.Step_Value = new System.Windows.Forms.Label();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.Activity_Value = new System.Windows.Forms.Label();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.Temp_Value = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.settingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.communicationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.BLE_Analayser_Button = new System.Windows.Forms.ToolStripMenuItem();
            this.consoleToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.devicesManagerToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.moveRLiteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.moveRToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.moveRProToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.firmwareToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.updateToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.manifestToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.analyserToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.bLEConnectivityToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.helpToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.Message = new System.Windows.Forms.Label();
            this.ACC_SR = new System.Windows.Forms.Label();
            this.GSR_SR = new System.Windows.Forms.Label();
            this.PPG_SR = new System.Windows.Forms.Label();
            this.TEMP_SR = new System.Windows.Forms.Label();
            this.Time = new System.Windows.Forms.Label();
            this.toolStripDropDown1 = new System.Windows.Forms.ToolStripDropDown();
            this.MoveR_Devices_Only = new System.Windows.Forms.CheckBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.ServicesListview = new System.Windows.Forms.ListView();
            this.BLEList = new System.Windows.Forms.ListView();
            this.BLEConnect = new System.Windows.Forms.Button();
            this.BLEScan = new System.Windows.Forms.Button();
            this.BLE_Waiting_box = new System.Windows.Forms.PictureBox();
            this.bindingSource1 = new System.Windows.Forms.BindingSource(this.components);
            this.label4 = new System.Windows.Forms.Label();
            this.LED2_ICTRL = new System.Windows.Forms.Label();
            this.LED2_ICTRL_Value = new System.Windows.Forms.NumericUpDown();
            this.label6 = new System.Windows.Forms.Label();
            this.LED3_ICTRL = new System.Windows.Forms.Label();
            this.LED3_ICTRL_Value = new System.Windows.Forms.NumericUpDown();
            this.PPG1_SUB_EN_Label = new System.Windows.Forms.Label();
            this.PPG1_SUB_EN_Value = new System.Windows.Forms.NumericUpDown();
            this.PPG2_SUB_EN_Label = new System.Windows.Forms.Label();
            this.PPG2_SUB_EN_Value = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.LED4_ICTRL = new System.Windows.Forms.Label();
            this.LED4_ICTRL_Value = new System.Windows.Forms.NumericUpDown();
            this.label8 = new System.Windows.Forms.Label();
            this.LED5_ICTRL = new System.Windows.Forms.Label();
            this.LED5_ICTRL_Value = new System.Windows.Forms.NumericUpDown();
            this.label10 = new System.Windows.Forms.Label();
            this.LED6_ICTRL = new System.Windows.Forms.Label();
            this.LED6_ICTRL_Value = new System.Windows.Forms.NumericUpDown();
            this.label12 = new System.Windows.Forms.Label();
            this.LED7_ICTRL = new System.Windows.Forms.Label();
            this.LED7_ICTRL_Value = new System.Windows.Forms.NumericUpDown();
            this.label14 = new System.Windows.Forms.Label();
            this.LED8_ICTRL = new System.Windows.Forms.Label();
            this.LED8_ICTRL_Value = new System.Windows.Forms.NumericUpDown();
            this.LED_SUB4_Label = new System.Windows.Forms.Label();
            this.LED_SUB4_Value = new System.Windows.Forms.NumericUpDown();
            this.LED_SUB5_Label = new System.Windows.Forms.Label();
            this.LED_SUB5_Value = new System.Windows.Forms.NumericUpDown();
            this.LED_SUB6_Label = new System.Windows.Forms.Label();
            this.LED_SUB6_Value = new System.Windows.Forms.NumericUpDown();
            this.LED_SUB7_Label = new System.Windows.Forms.Label();
            this.LED_SUB7_Value = new System.Windows.Forms.NumericUpDown();
            this.LED_SUB8_Label = new System.Windows.Forms.Label();
            this.LED_SUB8_Value = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.PPG1_PDSEL1 = new System.Windows.Forms.Label();
            this.PPG1_PDSEL1_Lablel = new System.Windows.Forms.Label();
            this.PPG1_PDSEL1_Value = new System.Windows.Forms.NumericUpDown();
            this.PPG1_PDSEL2 = new System.Windows.Forms.Label();
            this.PPG1_PDSEL2_Lablel = new System.Windows.Forms.Label();
            this.PPG1_PDSEL2_Value = new System.Windows.Forms.NumericUpDown();
            this.PPG1_PDSEL3 = new System.Windows.Forms.Label();
            this.PPG1_PDSEL3_Lablel = new System.Windows.Forms.Label();
            this.PPG1_PDSEL3_Value = new System.Windows.Forms.NumericUpDown();
            this.PPG1_PDSEL4 = new System.Windows.Forms.Label();
            this.PPG1_PDSEL4_Lablel = new System.Windows.Forms.Label();
            this.PPG1_PDSEL4_Value = new System.Windows.Forms.NumericUpDown();
            this.PPG1_PDSEL5 = new System.Windows.Forms.Label();
            this.PPG1_PDSEL5_Lablel = new System.Windows.Forms.Label();
            this.PPG1_PDSEL5_Value = new System.Windows.Forms.NumericUpDown();
            this.PPG1_PDSEL6 = new System.Windows.Forms.Label();
            this.PPG1_PDSEL6_Lablel = new System.Windows.Forms.Label();
            this.PPG1_PDSEL6_Value = new System.Windows.Forms.NumericUpDown();
            this.PPG1_PDSEL7 = new System.Windows.Forms.Label();
            this.PPG1_PDSEL7_Lablel = new System.Windows.Forms.Label();
            this.PPG1_PDSEL7_Value = new System.Windows.Forms.NumericUpDown();
            this.PPG1_PDSEL8 = new System.Windows.Forms.Label();
            this.PPG1_PDSEL8_Lablel = new System.Windows.Forms.Label();
            this.PPG1_PDSEL8_Value = new System.Windows.Forms.NumericUpDown();
            this.PPG2_PDSEL8 = new System.Windows.Forms.Label();
            this.PPG2_PDSEL8_Lablel = new System.Windows.Forms.Label();
            this.PPG2_PDSEL8_Value = new System.Windows.Forms.NumericUpDown();
            this.PPG2_PDSEL7 = new System.Windows.Forms.Label();
            this.PPG2_PDSEL7_Lablel = new System.Windows.Forms.Label();
            this.PPG2_PDSEL7_Value = new System.Windows.Forms.NumericUpDown();
            this.PPG2_PDSEL6 = new System.Windows.Forms.Label();
            this.PPG2_PDSEL6_Lablel = new System.Windows.Forms.Label();
            this.PPG2_PDSEL6_Value = new System.Windows.Forms.NumericUpDown();
            this.PPG2_PDSEL5 = new System.Windows.Forms.Label();
            this.PPG2_PDSEL4 = new System.Windows.Forms.Label();
            this.PPG2_PDSEL5_Lablel = new System.Windows.Forms.Label();
            this.PPG2_PDSEL4_Lablel = new System.Windows.Forms.Label();
            this.PPG2_PDSEL5_Value = new System.Windows.Forms.NumericUpDown();
            this.PPG2_PDSEL4_Value = new System.Windows.Forms.NumericUpDown();
            this.PPG2_PDSEL3 = new System.Windows.Forms.Label();
            this.PPG2_PDSEL2 = new System.Windows.Forms.Label();
            this.PPG2_PDSEL3_Lablel = new System.Windows.Forms.Label();
            this.PPG2_PDSEL2_Lablel = new System.Windows.Forms.Label();
            this.PPG2_PDSEL3_Value = new System.Windows.Forms.NumericUpDown();
            this.PPG2_PDSEL2_Value = new System.Windows.Forms.NumericUpDown();
            this.PPG2_PDSEL1 = new System.Windows.Forms.Label();
            this.PPG2_PDSEL1_Lablel = new System.Windows.Forms.Label();
            this.PPG2_PDSEL1_Value = new System.Windows.Forms.NumericUpDown();
            this.label9 = new System.Windows.Forms.Label();
            this.PDSEL_CFG_Label = new System.Windows.Forms.Label();
            this.PDSEL_CFG_Value = new System.Windows.Forms.NumericUpDown();
            this.Wired.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.Offline_Plots.SuspendLayout();
            this.Explorer.SuspendLayout();
            this.Toolbox.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.panel2.SuspendLayout();
            this.tabPage3.SuspendLayout();
            this.panel1.SuspendLayout();
            this.PPG_REgisters.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.LED_SUB3_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.LED_SUB2_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.LED_SUB1_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG_CFG_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG_SINC_CFGB_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG_SINC_CFGA_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPGMOD1_CFG3_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPGMOD1_CFG2_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPGMOD1_CFG1_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG_FREQ_H_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG_FREQ_L_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.LED1_ICTRL_Value)).BeginInit();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.Power.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.IF_CFG_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CLK_ISO_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PWR_CFG_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.CLK_CFG_Value)).BeginInit();
            this.Plotter.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MA_Value)).BeginInit();
            this.Wearable_Values.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BLE_Waiting_box)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.LED2_ICTRL_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.LED3_ICTRL_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG1_SUB_EN_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG2_SUB_EN_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.LED4_ICTRL_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.LED5_ICTRL_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.LED6_ICTRL_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.LED7_ICTRL_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.LED8_ICTRL_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.LED_SUB4_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.LED_SUB5_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.LED_SUB6_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.LED_SUB7_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.LED_SUB8_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG1_PDSEL1_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG1_PDSEL2_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG1_PDSEL3_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG1_PDSEL4_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG1_PDSEL5_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG1_PDSEL6_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG1_PDSEL7_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG1_PDSEL8_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG2_PDSEL8_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG2_PDSEL7_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG2_PDSEL6_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG2_PDSEL5_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG2_PDSEL4_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG2_PDSEL3_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG2_PDSEL2_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG2_PDSEL1_Value)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.PDSEL_CFG_Value)).BeginInit();
            this.SuspendLayout();
            // 
            // Wired
            // 
            this.Wired.Controls.Add(this.tabPage1);
            this.Wired.Controls.Add(this.tabPage2);
            this.Wired.Controls.Add(this.tabPage3);
            this.Wired.Location = new System.Drawing.Point(0, 24);
            this.Wired.Margin = new System.Windows.Forms.Padding(2);
            this.Wired.Name = "Wired";
            this.Wired.SelectedIndex = 0;
            this.Wired.Size = new System.Drawing.Size(1192, 349);
            this.Wired.TabIndex = 4;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.Offline_Plots);
            this.tabPage1.Controls.Add(this.Toolbox);
            this.tabPage1.Location = new System.Drawing.Point(4, 22);
            this.tabPage1.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(2);
            this.tabPage1.Size = new System.Drawing.Size(1184, 323);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "General";
            this.tabPage1.UseVisualStyleBackColor = true;
            // 
            // Offline_Plots
            // 
            this.Offline_Plots.Controls.Add(this.Explorer);
            this.Offline_Plots.Controls.Add(this.Plots_off);
            this.Offline_Plots.Controls.Add(this.Offline_Plot_But);
            this.Offline_Plots.Controls.Add(this.dateTimePicker2);
            this.Offline_Plots.Location = new System.Drawing.Point(176, 4);
            this.Offline_Plots.Margin = new System.Windows.Forms.Padding(2);
            this.Offline_Plots.Name = "Offline_Plots";
            this.Offline_Plots.Padding = new System.Windows.Forms.Padding(2);
            this.Offline_Plots.Size = new System.Drawing.Size(1004, 314);
            this.Offline_Plots.TabIndex = 15;
            this.Offline_Plots.TabStop = false;
            this.Offline_Plots.Text = "Offline_Plots";
            // 
            // Explorer
            // 
            this.Explorer.Controls.Add(this.button1);
            this.Explorer.Controls.Add(this.Dwnld_Prgrss);
            this.Explorer.Controls.Add(this.Explorer_View);
            this.Explorer.Controls.Add(this.button2);
            this.Explorer.Controls.Add(this.FLASH_CLEAR);
            this.Explorer.Font = new System.Drawing.Font("Arial Narrow", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Explorer.Location = new System.Drawing.Point(724, 14);
            this.Explorer.Margin = new System.Windows.Forms.Padding(2);
            this.Explorer.Name = "Explorer";
            this.Explorer.Padding = new System.Windows.Forms.Padding(2);
            this.Explorer.Size = new System.Drawing.Size(277, 290);
            this.Explorer.TabIndex = 31;
            this.Explorer.TabStop = false;
            this.Explorer.Text = "File Explorer";
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Transparent;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.SystemColors.Highlight;
            this.button1.Image = global::MoveR_Wearable.Properties.Resources.download;
            this.button1.Location = new System.Drawing.Point(220, 260);
            this.button1.Margin = new System.Windows.Forms.Padding(2);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(25, 23);
            this.button1.TabIndex = 13;
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // Dwnld_Prgrss
            // 
            this.Dwnld_Prgrss.Location = new System.Drawing.Point(129, 0);
            this.Dwnld_Prgrss.Margin = new System.Windows.Forms.Padding(2);
            this.Dwnld_Prgrss.Name = "Dwnld_Prgrss";
            this.Dwnld_Prgrss.Size = new System.Drawing.Size(116, 8);
            this.Dwnld_Prgrss.TabIndex = 1;
            this.Dwnld_Prgrss.Visible = false;
            // 
            // Explorer_View
            // 
            this.Explorer_View.HideSelection = false;
            this.Explorer_View.Location = new System.Drawing.Point(5, 23);
            this.Explorer_View.Margin = new System.Windows.Forms.Padding(2);
            this.Explorer_View.Name = "Explorer_View";
            this.Explorer_View.Size = new System.Drawing.Size(268, 235);
            this.Explorer_View.TabIndex = 0;
            this.Explorer_View.UseCompatibleStateImageBehavior = false;
            // 
            // button2
            // 
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.ForeColor = System.Drawing.SystemColors.Highlight;
            this.button2.Image = global::MoveR_Wearable.Properties.Resources.Refresh;
            this.button2.Location = new System.Drawing.Point(4, 260);
            this.button2.Margin = new System.Windows.Forms.Padding(2);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(22, 23);
            this.button2.TabIndex = 28;
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click_4);
            // 
            // FLASH_CLEAR
            // 
            this.FLASH_CLEAR.FlatAppearance.BorderSize = 0;
            this.FLASH_CLEAR.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.FLASH_CLEAR.ForeColor = System.Drawing.Color.IndianRed;
            this.FLASH_CLEAR.Image = global::MoveR_Wearable.Properties.Resources.Clear;
            this.FLASH_CLEAR.Location = new System.Drawing.Point(243, 258);
            this.FLASH_CLEAR.Margin = new System.Windows.Forms.Padding(2);
            this.FLASH_CLEAR.Name = "FLASH_CLEAR";
            this.FLASH_CLEAR.Size = new System.Drawing.Size(30, 25);
            this.FLASH_CLEAR.TabIndex = 27;
            this.FLASH_CLEAR.UseVisualStyleBackColor = true;
            this.FLASH_CLEAR.Click += new System.EventHandler(this.FLASH_CLEAR_Click);
            // 
            // Plots_off
            // 
            this.Plots_off.Location = new System.Drawing.Point(4, 57);
            this.Plots_off.Margin = new System.Windows.Forms.Padding(2);
            this.Plots_off.Name = "Plots_off";
            this.Plots_off.Size = new System.Drawing.Size(716, 247);
            this.Plots_off.TabIndex = 30;
            this.Plots_off.Paint += new System.Windows.Forms.PaintEventHandler(this.Plots_off_Paint);
            // 
            // Offline_Plot_But
            // 
            this.Offline_Plot_But.FlatAppearance.BorderSize = 2;
            this.Offline_Plot_But.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Offline_Plot_But.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Offline_Plot_But.ForeColor = System.Drawing.SystemColors.Highlight;
            this.Offline_Plot_But.Location = new System.Drawing.Point(627, 15);
            this.Offline_Plot_But.Margin = new System.Windows.Forms.Padding(2);
            this.Offline_Plot_But.Name = "Offline_Plot_But";
            this.Offline_Plot_But.Size = new System.Drawing.Size(92, 32);
            this.Offline_Plot_But.TabIndex = 29;
            this.Offline_Plot_But.Text = "Plot";
            this.Offline_Plot_But.UseVisualStyleBackColor = true;
            this.Offline_Plot_But.Click += new System.EventHandler(this.Offline_Plot_But_Click);
            // 
            // dateTimePicker2
            // 
            this.dateTimePicker2.CalendarForeColor = System.Drawing.Color.Black;
            this.dateTimePicker2.CalendarMonthBackground = System.Drawing.Color.White;
            this.dateTimePicker2.CalendarTitleBackColor = System.Drawing.Color.WhiteSmoke;
            this.dateTimePicker2.CalendarTitleForeColor = System.Drawing.Color.Black;
            this.dateTimePicker2.CalendarTrailingForeColor = System.Drawing.Color.Gray;
            this.dateTimePicker2.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dateTimePicker2.Location = new System.Drawing.Point(472, 20);
            this.dateTimePicker2.Margin = new System.Windows.Forms.Padding(2);
            this.dateTimePicker2.Name = "dateTimePicker2";
            this.dateTimePicker2.Size = new System.Drawing.Size(151, 25);
            this.dateTimePicker2.TabIndex = 32;
            // 
            // Toolbox
            // 
            this.Toolbox.Controls.Add(this.LOC_CHECKBOX);
            this.Toolbox.Controls.Add(this.Device_Model);
            this.Toolbox.Controls.Add(this.Off_Rec);
            this.Toolbox.Controls.Add(this.Start_Rec);
            this.Toolbox.Controls.Add(this.Start);
            this.Toolbox.Controls.Add(this.Stop);
            this.Toolbox.Controls.Add(this.Location_Req);
            this.Toolbox.Controls.Add(this.ACT_CHECKBOX);
            this.Toolbox.Controls.Add(this.Sync);
            this.Toolbox.Controls.Add(this.Ports);
            this.Toolbox.Controls.Add(this.BioZ_CHECKBOX);
            this.Toolbox.Controls.Add(this.Connect);
            this.Toolbox.Controls.Add(this.ECG_CHECKBOX);
            this.Toolbox.Controls.Add(this.Stop_Rec);
            this.Toolbox.Controls.Add(this.Temp_CHECKBOX);
            this.Toolbox.Controls.Add(this.ACC_CHECKBOX);
            this.Toolbox.Controls.Add(this.PPG_CHECKBOX);
            this.Toolbox.Controls.Add(this.GSR_CHECKBOX);
            this.Toolbox.Controls.Add(this.ALL_CHECKBOX);
            this.Toolbox.Controls.Add(this.Reset_But);
            this.Toolbox.Location = new System.Drawing.Point(4, 2);
            this.Toolbox.Margin = new System.Windows.Forms.Padding(2);
            this.Toolbox.Name = "Toolbox";
            this.Toolbox.Padding = new System.Windows.Forms.Padding(2);
            this.Toolbox.Size = new System.Drawing.Size(167, 316);
            this.Toolbox.TabIndex = 13;
            this.Toolbox.TabStop = false;
            this.Toolbox.Text = "Toolbox";
            // 
            // LOC_CHECKBOX
            // 
            this.LOC_CHECKBOX.AutoSize = true;
            this.LOC_CHECKBOX.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F);
            this.LOC_CHECKBOX.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.LOC_CHECKBOX.Location = new System.Drawing.Point(92, 189);
            this.LOC_CHECKBOX.Margin = new System.Windows.Forms.Padding(2);
            this.LOC_CHECKBOX.Name = "LOC_CHECKBOX";
            this.LOC_CHECKBOX.Size = new System.Drawing.Size(55, 20);
            this.LOC_CHECKBOX.TabIndex = 30;
            this.LOC_CHECKBOX.Text = "LOC";
            this.LOC_CHECKBOX.UseVisualStyleBackColor = true;
            this.LOC_CHECKBOX.CheckedChanged += new System.EventHandler(this.LOC_CHECKBOX_CheckedChanged);
            // 
            // Device_Model
            // 
            this.Device_Model.FormattingEnabled = true;
            this.Device_Model.Items.AddRange(new object[] {
            "MoveR-Lite",
            "MoveR-Flex",
            "MoveR-Pro"});
            this.Device_Model.Location = new System.Drawing.Point(4, 92);
            this.Device_Model.Margin = new System.Windows.Forms.Padding(2);
            this.Device_Model.Name = "Device_Model";
            this.Device_Model.Size = new System.Drawing.Size(158, 21);
            this.Device_Model.TabIndex = 40;
            this.Device_Model.Text = "MoveR-Lite";
            this.Device_Model.SelectedIndexChanged += new System.EventHandler(this.Device_Model_SelectedIndexChanged);
            // 
            // Off_Rec
            // 
            this.Off_Rec.Location = new System.Drawing.Point(116, 11);
            this.Off_Rec.Margin = new System.Windows.Forms.Padding(2);
            this.Off_Rec.Name = "Off_Rec";
            this.Off_Rec.Size = new System.Drawing.Size(47, 19);
            this.Off_Rec.TabIndex = 39;
            this.Off_Rec.Text = "Off_Rec";
            this.Off_Rec.UseVisualStyleBackColor = true;
            this.Off_Rec.Click += new System.EventHandler(this.Off_Rec_Click);
            // 
            // Start_Rec
            // 
            this.Start_Rec.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Start_Rec.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Start_Rec.FlatAppearance.BorderColor = System.Drawing.Color.DeepSkyBlue;
            this.Start_Rec.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Start_Rec.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.Start_Rec.ForeColor = System.Drawing.SystemColors.Highlight;
            this.Start_Rec.Location = new System.Drawing.Point(8, 11);
            this.Start_Rec.Margin = new System.Windows.Forms.Padding(2);
            this.Start_Rec.Name = "Start_Rec";
            this.Start_Rec.Size = new System.Drawing.Size(86, 24);
            this.Start_Rec.TabIndex = 41;
            this.Start_Rec.TabStop = false;
            this.Start_Rec.Text = "Start_Rec";
            this.Start_Rec.UseVisualStyleBackColor = false;
            this.Start_Rec.Click += new System.EventHandler(this.Start_Rec_Click);
            // 
            // Start
            // 
            this.Start.FlatAppearance.BorderSize = 0;
            this.Start.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Start.Image = global::MoveR_Wearable.Properties.Resources.start;
            this.Start.Location = new System.Drawing.Point(5, 290);
            this.Start.Margin = new System.Windows.Forms.Padding(2);
            this.Start.Name = "Start";
            this.Start.Size = new System.Drawing.Size(16, 19);
            this.Start.TabIndex = 32;
            this.Start.UseVisualStyleBackColor = true;
            this.Start.Click += new System.EventHandler(this.Start_Click);
            // 
            // Stop
            // 
            this.Stop.FlatAppearance.BorderSize = 0;
            this.Stop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Stop.Image = global::MoveR_Wearable.Properties.Resources.stop;
            this.Stop.Location = new System.Drawing.Point(26, 290);
            this.Stop.Margin = new System.Windows.Forms.Padding(2);
            this.Stop.Name = "Stop";
            this.Stop.Size = new System.Drawing.Size(24, 19);
            this.Stop.TabIndex = 31;
            this.Stop.UseVisualStyleBackColor = true;
            this.Stop.Click += new System.EventHandler(this.Stop_Click);
            // 
            // Location_Req
            // 
            this.Location_Req.FlatAppearance.BorderSize = 0;
            this.Location_Req.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Location_Req.Image = global::MoveR_Wearable.Properties.Resources.Location;
            this.Location_Req.Location = new System.Drawing.Point(112, 283);
            this.Location_Req.Margin = new System.Windows.Forms.Padding(2);
            this.Location_Req.Name = "Location_Req";
            this.Location_Req.Size = new System.Drawing.Size(23, 33);
            this.Location_Req.TabIndex = 40;
            this.Location_Req.UseVisualStyleBackColor = true;
            this.Location_Req.Click += new System.EventHandler(this.Loc_Req_Click);
            // 
            // ACT_CHECKBOX
            // 
            this.ACT_CHECKBOX.AutoSize = true;
            this.ACT_CHECKBOX.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F);
            this.ACT_CHECKBOX.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ACT_CHECKBOX.Location = new System.Drawing.Point(20, 253);
            this.ACT_CHECKBOX.Margin = new System.Windows.Forms.Padding(2);
            this.ACT_CHECKBOX.Name = "ACT_CHECKBOX";
            this.ACT_CHECKBOX.Size = new System.Drawing.Size(91, 20);
            this.ACT_CHECKBOX.TabIndex = 29;
            this.ACT_CHECKBOX.Text = "ACTIVITY";
            this.ACT_CHECKBOX.UseVisualStyleBackColor = true;
            // 
            // Sync
            // 
            this.Sync.FlatAppearance.BorderSize = 0;
            this.Sync.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Sync.Image = global::MoveR_Wearable.Properties.Resources.Sync;
            this.Sync.Location = new System.Drawing.Point(137, 286);
            this.Sync.Margin = new System.Windows.Forms.Padding(2);
            this.Sync.Name = "Sync";
            this.Sync.Size = new System.Drawing.Size(26, 27);
            this.Sync.TabIndex = 26;
            this.Sync.UseVisualStyleBackColor = true;
            this.Sync.Click += new System.EventHandler(this.Sync_Click);
            // 
            // Ports
            // 
            this.Ports.FormattingEnabled = true;
            this.Ports.Location = new System.Drawing.Point(5, 67);
            this.Ports.Name = "Ports";
            this.Ports.Size = new System.Drawing.Size(103, 21);
            this.Ports.TabIndex = 25;
            this.Ports.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // BioZ_CHECKBOX
            // 
            this.BioZ_CHECKBOX.AutoSize = true;
            this.BioZ_CHECKBOX.Enabled = false;
            this.BioZ_CHECKBOX.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F);
            this.BioZ_CHECKBOX.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.BioZ_CHECKBOX.Location = new System.Drawing.Point(92, 221);
            this.BioZ_CHECKBOX.Margin = new System.Windows.Forms.Padding(2);
            this.BioZ_CHECKBOX.Name = "BioZ_CHECKBOX";
            this.BioZ_CHECKBOX.Size = new System.Drawing.Size(60, 20);
            this.BioZ_CHECKBOX.TabIndex = 24;
            this.BioZ_CHECKBOX.Text = "BIOZ";
            this.BioZ_CHECKBOX.UseVisualStyleBackColor = true;
            // 
            // Connect
            // 
            this.Connect.Location = new System.Drawing.Point(112, 66);
            this.Connect.Margin = new System.Windows.Forms.Padding(2);
            this.Connect.Name = "Connect";
            this.Connect.Size = new System.Drawing.Size(50, 23);
            this.Connect.TabIndex = 17;
            this.Connect.Text = "Connect";
            this.Connect.UseVisualStyleBackColor = true;
            this.Connect.Click += new System.EventHandler(this.Connect_Click);
            // 
            // ECG_CHECKBOX
            // 
            this.ECG_CHECKBOX.AutoSize = true;
            this.ECG_CHECKBOX.Enabled = false;
            this.ECG_CHECKBOX.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F);
            this.ECG_CHECKBOX.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ECG_CHECKBOX.Location = new System.Drawing.Point(20, 221);
            this.ECG_CHECKBOX.Margin = new System.Windows.Forms.Padding(2);
            this.ECG_CHECKBOX.Name = "ECG_CHECKBOX";
            this.ECG_CHECKBOX.Size = new System.Drawing.Size(56, 20);
            this.ECG_CHECKBOX.TabIndex = 23;
            this.ECG_CHECKBOX.Text = "ECG";
            this.ECG_CHECKBOX.UseVisualStyleBackColor = true;
            // 
            // Stop_Rec
            // 
            this.Stop_Rec.BackColor = System.Drawing.Color.Transparent;
            this.Stop_Rec.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Stop_Rec.FlatAppearance.BorderSize = 0;
            this.Stop_Rec.FlatAppearance.MouseDownBackColor = System.Drawing.Color.DarkRed;
            this.Stop_Rec.FlatAppearance.MouseOverBackColor = System.Drawing.Color.Firebrick;
            this.Stop_Rec.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Stop_Rec.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.Stop_Rec.ForeColor = System.Drawing.Color.DodgerBlue;
            this.Stop_Rec.Location = new System.Drawing.Point(81, 33);
            this.Stop_Rec.Margin = new System.Windows.Forms.Padding(2);
            this.Stop_Rec.Name = "Stop_Rec";
            this.Stop_Rec.Size = new System.Drawing.Size(87, 29);
            this.Stop_Rec.TabIndex = 15;
            this.Stop_Rec.Text = "Stop_Rec";
            this.Stop_Rec.UseVisualStyleBackColor = false;
            this.Stop_Rec.Click += new System.EventHandler(this.Stop_Rec_Click);
            // 
            // Temp_CHECKBOX
            // 
            this.Temp_CHECKBOX.AutoSize = true;
            this.Temp_CHECKBOX.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F);
            this.Temp_CHECKBOX.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.Temp_CHECKBOX.Location = new System.Drawing.Point(92, 161);
            this.Temp_CHECKBOX.Margin = new System.Windows.Forms.Padding(2);
            this.Temp_CHECKBOX.Name = "Temp_CHECKBOX";
            this.Temp_CHECKBOX.Size = new System.Drawing.Size(65, 20);
            this.Temp_CHECKBOX.TabIndex = 22;
            this.Temp_CHECKBOX.Text = "TEMP";
            this.Temp_CHECKBOX.UseVisualStyleBackColor = true;
            // 
            // ACC_CHECKBOX
            // 
            this.ACC_CHECKBOX.AutoSize = true;
            this.ACC_CHECKBOX.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F);
            this.ACC_CHECKBOX.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ACC_CHECKBOX.Location = new System.Drawing.Point(20, 189);
            this.ACC_CHECKBOX.Margin = new System.Windows.Forms.Padding(2);
            this.ACC_CHECKBOX.Name = "ACC_CHECKBOX";
            this.ACC_CHECKBOX.Size = new System.Drawing.Size(56, 20);
            this.ACC_CHECKBOX.TabIndex = 21;
            this.ACC_CHECKBOX.Text = "ACC";
            this.ACC_CHECKBOX.UseVisualStyleBackColor = true;
            // 
            // PPG_CHECKBOX
            // 
            this.PPG_CHECKBOX.AutoSize = true;
            this.PPG_CHECKBOX.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG_CHECKBOX.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.PPG_CHECKBOX.Location = new System.Drawing.Point(92, 128);
            this.PPG_CHECKBOX.Margin = new System.Windows.Forms.Padding(2);
            this.PPG_CHECKBOX.Name = "PPG_CHECKBOX";
            this.PPG_CHECKBOX.Size = new System.Drawing.Size(55, 20);
            this.PPG_CHECKBOX.TabIndex = 20;
            this.PPG_CHECKBOX.Text = "PPG";
            this.PPG_CHECKBOX.UseVisualStyleBackColor = true;
            // 
            // GSR_CHECKBOX
            // 
            this.GSR_CHECKBOX.AutoSize = true;
            this.GSR_CHECKBOX.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F);
            this.GSR_CHECKBOX.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.GSR_CHECKBOX.Location = new System.Drawing.Point(20, 161);
            this.GSR_CHECKBOX.Margin = new System.Windows.Forms.Padding(2);
            this.GSR_CHECKBOX.Name = "GSR_CHECKBOX";
            this.GSR_CHECKBOX.Size = new System.Drawing.Size(56, 20);
            this.GSR_CHECKBOX.TabIndex = 19;
            this.GSR_CHECKBOX.Text = "GSR";
            this.GSR_CHECKBOX.UseVisualStyleBackColor = true;
            // 
            // ALL_CHECKBOX
            // 
            this.ALL_CHECKBOX.FlatAppearance.BorderSize = 5;
            this.ALL_CHECKBOX.Font = new System.Drawing.Font("Arial Rounded MT Bold", 10.2F);
            this.ALL_CHECKBOX.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ALL_CHECKBOX.Location = new System.Drawing.Point(20, 126);
            this.ALL_CHECKBOX.Margin = new System.Windows.Forms.Padding(2);
            this.ALL_CHECKBOX.Name = "ALL_CHECKBOX";
            this.ALL_CHECKBOX.Size = new System.Drawing.Size(68, 24);
            this.ALL_CHECKBOX.TabIndex = 18;
            this.ALL_CHECKBOX.Text = "ALL";
            this.ALL_CHECKBOX.UseVisualStyleBackColor = true;
            this.ALL_CHECKBOX.CheckedChanged += new System.EventHandler(this.ALL_CheckedChanged);
            // 
            // Reset_But
            // 
            this.Reset_But.FlatAppearance.BorderSize = 0;
            this.Reset_But.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Reset_But.Image = global::MoveR_Wearable.Properties.Resources.Reset;
            this.Reset_But.Location = new System.Drawing.Point(44, 287);
            this.Reset_But.Margin = new System.Windows.Forms.Padding(2);
            this.Reset_But.Name = "Reset_But";
            this.Reset_But.Size = new System.Drawing.Size(33, 24);
            this.Reset_But.TabIndex = 14;
            this.Reset_But.UseVisualStyleBackColor = true;
            this.Reset_But.Click += new System.EventHandler(this.button2_Click_1);
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.panel2);
            this.tabPage2.Location = new System.Drawing.Point(4, 22);
            this.tabPage2.Margin = new System.Windows.Forms.Padding(2);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(2);
            this.tabPage2.Size = new System.Drawing.Size(1184, 323);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "Advanced Settings";
            this.tabPage2.UseVisualStyleBackColor = true;
            this.tabPage2.Click += new System.EventHandler(this.tabPage2_Click);
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.Add_Filter);
            this.panel2.Controls.Add(this.Upload_Settings);
            this.panel2.Location = new System.Drawing.Point(3, 3);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(831, 315);
            this.panel2.TabIndex = 19;
            // 
            // Add_Filter
            // 
            this.Add_Filter.FlatAppearance.BorderSize = 0;
            this.Add_Filter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Add_Filter.Image = ((System.Drawing.Image)(resources.GetObject("Add_Filter.Image")));
            this.Add_Filter.Location = new System.Drawing.Point(802, 2);
            this.Add_Filter.Name = "Add_Filter";
            this.Add_Filter.Size = new System.Drawing.Size(22, 23);
            this.Add_Filter.TabIndex = 4;
            this.Add_Filter.UseVisualStyleBackColor = true;
            this.Add_Filter.Click += new System.EventHandler(this.Add_Filter_Click);
            // 
            // Upload_Settings
            // 
            this.Upload_Settings.Location = new System.Drawing.Point(768, 289);
            this.Upload_Settings.Name = "Upload_Settings";
            this.Upload_Settings.Size = new System.Drawing.Size(58, 23);
            this.Upload_Settings.TabIndex = 1;
            this.Upload_Settings.Text = "Apply";
            this.Upload_Settings.UseVisualStyleBackColor = true;
            this.Upload_Settings.Click += new System.EventHandler(this.Upload_Settings_Click);
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.panel1);
            this.tabPage3.Location = new System.Drawing.Point(4, 22);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage3.Size = new System.Drawing.Size(1184, 323);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "Registers";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.REG_APPLY);
            this.panel1.Controls.Add(this.PPG_REgisters);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.groupBox1);
            this.panel1.Controls.Add(this.Power);
            this.panel1.Location = new System.Drawing.Point(0, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1183, 319);
            this.panel1.TabIndex = 19;
            // 
            // REG_APPLY
            // 
            this.REG_APPLY.Location = new System.Drawing.Point(1122, 197);
            this.REG_APPLY.Margin = new System.Windows.Forms.Padding(2);
            this.REG_APPLY.Name = "REG_APPLY";
            this.REG_APPLY.Size = new System.Drawing.Size(56, 24);
            this.REG_APPLY.TabIndex = 20;
            this.REG_APPLY.Text = "Apply";
            this.REG_APPLY.UseVisualStyleBackColor = true;
            this.REG_APPLY.Click += new System.EventHandler(this.REG_APPLY_Click);
            // 
            // PPG_REgisters
            // 
            this.PPG_REgisters.Controls.Add(this.label9);
            this.PPG_REgisters.Controls.Add(this.PDSEL_CFG_Label);
            this.PPG_REgisters.Controls.Add(this.PDSEL_CFG_Value);
            this.PPG_REgisters.Controls.Add(this.PPG2_PDSEL8);
            this.PPG_REgisters.Controls.Add(this.PPG2_PDSEL8_Lablel);
            this.PPG_REgisters.Controls.Add(this.PPG2_PDSEL8_Value);
            this.PPG_REgisters.Controls.Add(this.PPG2_PDSEL7);
            this.PPG_REgisters.Controls.Add(this.PPG2_PDSEL7_Lablel);
            this.PPG_REgisters.Controls.Add(this.PPG2_PDSEL7_Value);
            this.PPG_REgisters.Controls.Add(this.PPG2_PDSEL6);
            this.PPG_REgisters.Controls.Add(this.PPG2_PDSEL6_Lablel);
            this.PPG_REgisters.Controls.Add(this.PPG2_PDSEL6_Value);
            this.PPG_REgisters.Controls.Add(this.PPG2_PDSEL5);
            this.PPG_REgisters.Controls.Add(this.PPG2_PDSEL4);
            this.PPG_REgisters.Controls.Add(this.PPG2_PDSEL5_Lablel);
            this.PPG_REgisters.Controls.Add(this.PPG2_PDSEL4_Lablel);
            this.PPG_REgisters.Controls.Add(this.PPG2_PDSEL5_Value);
            this.PPG_REgisters.Controls.Add(this.PPG2_PDSEL4_Value);
            this.PPG_REgisters.Controls.Add(this.PPG2_PDSEL3);
            this.PPG_REgisters.Controls.Add(this.PPG2_PDSEL2);
            this.PPG_REgisters.Controls.Add(this.PPG2_PDSEL3_Lablel);
            this.PPG_REgisters.Controls.Add(this.PPG2_PDSEL2_Lablel);
            this.PPG_REgisters.Controls.Add(this.PPG2_PDSEL3_Value);
            this.PPG_REgisters.Controls.Add(this.PPG2_PDSEL2_Value);
            this.PPG_REgisters.Controls.Add(this.PPG2_PDSEL1);
            this.PPG_REgisters.Controls.Add(this.PPG2_PDSEL1_Lablel);
            this.PPG_REgisters.Controls.Add(this.PPG2_PDSEL1_Value);
            this.PPG_REgisters.Controls.Add(this.PPG1_PDSEL8);
            this.PPG_REgisters.Controls.Add(this.PPG1_PDSEL8_Lablel);
            this.PPG_REgisters.Controls.Add(this.PPG1_PDSEL8_Value);
            this.PPG_REgisters.Controls.Add(this.PPG1_PDSEL7);
            this.PPG_REgisters.Controls.Add(this.PPG1_PDSEL7_Lablel);
            this.PPG_REgisters.Controls.Add(this.PPG1_PDSEL7_Value);
            this.PPG_REgisters.Controls.Add(this.PPG1_PDSEL6);
            this.PPG_REgisters.Controls.Add(this.PPG1_PDSEL6_Lablel);
            this.PPG_REgisters.Controls.Add(this.PPG1_PDSEL6_Value);
            this.PPG_REgisters.Controls.Add(this.PPG1_PDSEL5);
            this.PPG_REgisters.Controls.Add(this.PPG1_PDSEL4);
            this.PPG_REgisters.Controls.Add(this.PPG1_PDSEL5_Lablel);
            this.PPG_REgisters.Controls.Add(this.PPG1_PDSEL4_Lablel);
            this.PPG_REgisters.Controls.Add(this.PPG1_PDSEL5_Value);
            this.PPG_REgisters.Controls.Add(this.PPG1_PDSEL4_Value);
            this.PPG_REgisters.Controls.Add(this.PPG1_PDSEL3);
            this.PPG_REgisters.Controls.Add(this.PPG1_PDSEL2);
            this.PPG_REgisters.Controls.Add(this.PPG1_PDSEL3_Lablel);
            this.PPG_REgisters.Controls.Add(this.PPG1_PDSEL2_Lablel);
            this.PPG_REgisters.Controls.Add(this.PPG1_PDSEL3_Value);
            this.PPG_REgisters.Controls.Add(this.PPG1_PDSEL2_Value);
            this.PPG_REgisters.Controls.Add(this.PPG1_PDSEL1);
            this.PPG_REgisters.Controls.Add(this.label7);
            this.PPG_REgisters.Controls.Add(this.PPG1_PDSEL1_Lablel);
            this.PPG_REgisters.Controls.Add(this.LED_SUB8_Label);
            this.PPG_REgisters.Controls.Add(this.PPG1_PDSEL1_Value);
            this.PPG_REgisters.Controls.Add(this.LED_SUB8_Value);
            this.PPG_REgisters.Controls.Add(this.LED_SUB7_Label);
            this.PPG_REgisters.Controls.Add(this.LED_SUB7_Value);
            this.PPG_REgisters.Controls.Add(this.LED_SUB6_Label);
            this.PPG_REgisters.Controls.Add(this.LED_SUB6_Value);
            this.PPG_REgisters.Controls.Add(this.LED_SUB5_Label);
            this.PPG_REgisters.Controls.Add(this.LED_SUB5_Value);
            this.PPG_REgisters.Controls.Add(this.LED_SUB4_Label);
            this.PPG_REgisters.Controls.Add(this.LED_SUB4_Value);
            this.PPG_REgisters.Controls.Add(this.label14);
            this.PPG_REgisters.Controls.Add(this.LED8_ICTRL);
            this.PPG_REgisters.Controls.Add(this.LED8_ICTRL_Value);
            this.PPG_REgisters.Controls.Add(this.label12);
            this.PPG_REgisters.Controls.Add(this.LED7_ICTRL);
            this.PPG_REgisters.Controls.Add(this.LED7_ICTRL_Value);
            this.PPG_REgisters.Controls.Add(this.label10);
            this.PPG_REgisters.Controls.Add(this.LED6_ICTRL);
            this.PPG_REgisters.Controls.Add(this.LED6_ICTRL_Value);
            this.PPG_REgisters.Controls.Add(this.label8);
            this.PPG_REgisters.Controls.Add(this.LED5_ICTRL);
            this.PPG_REgisters.Controls.Add(this.LED5_ICTRL_Value);
            this.PPG_REgisters.Controls.Add(this.label5);
            this.PPG_REgisters.Controls.Add(this.LED4_ICTRL);
            this.PPG_REgisters.Controls.Add(this.LED4_ICTRL_Value);
            this.PPG_REgisters.Controls.Add(this.PPG2_SUB_EN_Label);
            this.PPG_REgisters.Controls.Add(this.PPG1_SUB_EN_Label);
            this.PPG_REgisters.Controls.Add(this.PPG2_SUB_EN_Value);
            this.PPG_REgisters.Controls.Add(this.label6);
            this.PPG_REgisters.Controls.Add(this.PPG1_SUB_EN_Value);
            this.PPG_REgisters.Controls.Add(this.LED3_ICTRL);
            this.PPG_REgisters.Controls.Add(this.LED3_ICTRL_Value);
            this.PPG_REgisters.Controls.Add(this.label4);
            this.PPG_REgisters.Controls.Add(this.LED2_ICTRL);
            this.PPG_REgisters.Controls.Add(this.LED2_ICTRL_Value);
            this.PPG_REgisters.Controls.Add(this.LED_SUB3_Label);
            this.PPG_REgisters.Controls.Add(this.LED_SUB3_Value);
            this.PPG_REgisters.Controls.Add(this.LED_SUB2_Label);
            this.PPG_REgisters.Controls.Add(this.LED_SUB1_Label);
            this.PPG_REgisters.Controls.Add(this.PPG_CFG_Label);
            this.PPG_REgisters.Controls.Add(this.LED_SUB2_Value);
            this.PPG_REgisters.Controls.Add(this.LED_SUB1_Value);
            this.PPG_REgisters.Controls.Add(this.PPG_CFG_Value);
            this.PPG_REgisters.Controls.Add(this.PPG_SINC_CFGB);
            this.PPG_REgisters.Controls.Add(this.PPG_SINC_CFGA);
            this.PPG_REgisters.Controls.Add(this.PPG_SINC_CFGB_Label);
            this.PPG_REgisters.Controls.Add(this.PPG_SINC_CFGA_Label);
            this.PPG_REgisters.Controls.Add(this.PPG_SINC_CFGB_Value);
            this.PPG_REgisters.Controls.Add(this.PPG_SINC_CFGA_Value);
            this.PPG_REgisters.Controls.Add(this.PPGMOD1_CFG3_Label);
            this.PPG_REgisters.Controls.Add(this.PPGMOD1_CFG2_Label);
            this.PPG_REgisters.Controls.Add(this.PPGMOD1_CFG1_Label);
            this.PPG_REgisters.Controls.Add(this.PPGMOD1_CFG3_Value);
            this.PPG_REgisters.Controls.Add(this.PPGMOD1_CFG2_Value);
            this.PPG_REgisters.Controls.Add(this.PPGMOD1_CFG1_Value);
            this.PPG_REgisters.Controls.Add(this.PPG_Reg_Send);
            this.PPG_REgisters.Controls.Add(this.PPG_FREQ_H_Label);
            this.PPG_REgisters.Controls.Add(this.PPG_FREQ_L_Label);
            this.PPG_REgisters.Controls.Add(this.LED1_ICTRL_Label);
            this.PPG_REgisters.Controls.Add(this.PPG_FREQ_H);
            this.PPG_REgisters.Controls.Add(this.PPG_FREQ_L);
            this.PPG_REgisters.Controls.Add(this.LED1_ICTRL);
            this.PPG_REgisters.Controls.Add(this.PPG_FREQ_H_Value);
            this.PPG_REgisters.Controls.Add(this.PPG_FREQ_L_Value);
            this.PPG_REgisters.Controls.Add(this.LED1_ICTRL_Value);
            this.PPG_REgisters.Location = new System.Drawing.Point(3, 139);
            this.PPG_REgisters.Margin = new System.Windows.Forms.Padding(2);
            this.PPG_REgisters.Name = "PPG_REgisters";
            this.PPG_REgisters.Padding = new System.Windows.Forms.Padding(2);
            this.PPG_REgisters.Size = new System.Drawing.Size(1021, 175);
            this.PPG_REgisters.TabIndex = 19;
            this.PPG_REgisters.TabStop = false;
            // 
            // LED_SUB3_Label
            // 
            this.LED_SUB3_Label.AutoSize = true;
            this.LED_SUB3_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED_SUB3_Label.Location = new System.Drawing.Point(152, 60);
            this.LED_SUB3_Label.Name = "LED_SUB3_Label";
            this.LED_SUB3_Label.Size = new System.Drawing.Size(49, 12);
            this.LED_SUB3_Label.TabIndex = 48;
            this.LED_SUB3_Label.Text = "LED SUB3";
            // 
            // LED_SUB3_Value
            // 
            this.LED_SUB3_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED_SUB3_Value.Location = new System.Drawing.Point(235, 58);
            this.LED_SUB3_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.LED_SUB3_Value.Name = "LED_SUB3_Value";
            this.LED_SUB3_Value.Size = new System.Drawing.Size(38, 17);
            this.LED_SUB3_Value.TabIndex = 50;
            // 
            // LED_SUB2_Label
            // 
            this.LED_SUB2_Label.AutoSize = true;
            this.LED_SUB2_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED_SUB2_Label.Location = new System.Drawing.Point(152, 43);
            this.LED_SUB2_Label.Name = "LED_SUB2_Label";
            this.LED_SUB2_Label.Size = new System.Drawing.Size(49, 12);
            this.LED_SUB2_Label.TabIndex = 47;
            this.LED_SUB2_Label.Text = "LED SUB2";
            // 
            // LED_SUB1_Label
            // 
            this.LED_SUB1_Label.AutoSize = true;
            this.LED_SUB1_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED_SUB1_Label.Location = new System.Drawing.Point(151, 23);
            this.LED_SUB1_Label.Name = "LED_SUB1_Label";
            this.LED_SUB1_Label.Size = new System.Drawing.Size(49, 12);
            this.LED_SUB1_Label.TabIndex = 46;
            this.LED_SUB1_Label.Text = "LED SUB1";
            // 
            // PPG_CFG_Label
            // 
            this.PPG_CFG_Label.AutoSize = true;
            this.PPG_CFG_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG_CFG_Label.Location = new System.Drawing.Point(635, 117);
            this.PPG_CFG_Label.Name = "PPG_CFG_Label";
            this.PPG_CFG_Label.Size = new System.Drawing.Size(46, 12);
            this.PPG_CFG_Label.TabIndex = 45;
            this.PPG_CFG_Label.Text = "PPG CFG";
            // 
            // LED_SUB2_Value
            // 
            this.LED_SUB2_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED_SUB2_Value.Location = new System.Drawing.Point(235, 40);
            this.LED_SUB2_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.LED_SUB2_Value.Name = "LED_SUB2_Value";
            this.LED_SUB2_Value.Size = new System.Drawing.Size(38, 17);
            this.LED_SUB2_Value.TabIndex = 44;
            // 
            // LED_SUB1_Value
            // 
            this.LED_SUB1_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED_SUB1_Value.Location = new System.Drawing.Point(235, 21);
            this.LED_SUB1_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.LED_SUB1_Value.Name = "LED_SUB1_Value";
            this.LED_SUB1_Value.Size = new System.Drawing.Size(38, 17);
            this.LED_SUB1_Value.TabIndex = 43;
            this.LED_SUB1_Value.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // PPG_CFG_Value
            // 
            this.PPG_CFG_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG_CFG_Value.Location = new System.Drawing.Point(718, 115);
            this.PPG_CFG_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.PPG_CFG_Value.Name = "PPG_CFG_Value";
            this.PPG_CFG_Value.Size = new System.Drawing.Size(38, 17);
            this.PPG_CFG_Value.TabIndex = 42;
            this.PPG_CFG_Value.Value = new decimal(new int[] {
            6,
            0,
            0,
            0});
            // 
            // PPG_SINC_CFGB
            // 
            this.PPG_SINC_CFGB.AutoSize = true;
            this.PPG_SINC_CFGB.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG_SINC_CFGB.Location = new System.Drawing.Point(757, 98);
            this.PPG_SINC_CFGB.Name = "PPG_SINC_CFGB";
            this.PPG_SINC_CFGB.Size = new System.Drawing.Size(25, 12);
            this.PPG_SINC_CFGB.TabIndex = 40;
            this.PPG_SINC_CFGB.Text = "0x03";
            // 
            // PPG_SINC_CFGA
            // 
            this.PPG_SINC_CFGA.AutoSize = true;
            this.PPG_SINC_CFGA.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG_SINC_CFGA.Location = new System.Drawing.Point(757, 79);
            this.PPG_SINC_CFGA.Name = "PPG_SINC_CFGA";
            this.PPG_SINC_CFGA.Size = new System.Drawing.Size(25, 12);
            this.PPG_SINC_CFGA.TabIndex = 39;
            this.PPG_SINC_CFGA.Text = "0x04";
            // 
            // PPG_SINC_CFGB_Label
            // 
            this.PPG_SINC_CFGB_Label.AutoSize = true;
            this.PPG_SINC_CFGB_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG_SINC_CFGB_Label.Location = new System.Drawing.Point(635, 98);
            this.PPG_SINC_CFGB_Label.Name = "PPG_SINC_CFGB_Label";
            this.PPG_SINC_CFGB_Label.Size = new System.Drawing.Size(77, 12);
            this.PPG_SINC_CFGB_Label.TabIndex = 36;
            this.PPG_SINC_CFGB_Label.Text = "PPG SINC CFGB";
            // 
            // PPG_SINC_CFGA_Label
            // 
            this.PPG_SINC_CFGA_Label.AutoSize = true;
            this.PPG_SINC_CFGA_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG_SINC_CFGA_Label.Location = new System.Drawing.Point(634, 79);
            this.PPG_SINC_CFGA_Label.Name = "PPG_SINC_CFGA_Label";
            this.PPG_SINC_CFGA_Label.Size = new System.Drawing.Size(78, 12);
            this.PPG_SINC_CFGA_Label.TabIndex = 33;
            this.PPG_SINC_CFGA_Label.Text = "PPG SINC CFGA";
            // 
            // PPG_SINC_CFGB_Value
            // 
            this.PPG_SINC_CFGB_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG_SINC_CFGB_Value.Location = new System.Drawing.Point(718, 96);
            this.PPG_SINC_CFGB_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.PPG_SINC_CFGB_Value.Name = "PPG_SINC_CFGB_Value";
            this.PPG_SINC_CFGB_Value.Size = new System.Drawing.Size(38, 17);
            this.PPG_SINC_CFGB_Value.TabIndex = 37;
            this.PPG_SINC_CFGB_Value.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // PPG_SINC_CFGA_Value
            // 
            this.PPG_SINC_CFGA_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG_SINC_CFGA_Value.Location = new System.Drawing.Point(718, 77);
            this.PPG_SINC_CFGA_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.PPG_SINC_CFGA_Value.Name = "PPG_SINC_CFGA_Value";
            this.PPG_SINC_CFGA_Value.Size = new System.Drawing.Size(38, 17);
            this.PPG_SINC_CFGA_Value.TabIndex = 35;
            this.PPG_SINC_CFGA_Value.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            // 
            // PPGMOD1_CFG3_Label
            // 
            this.PPGMOD1_CFG3_Label.AutoSize = true;
            this.PPGMOD1_CFG3_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPGMOD1_CFG3_Label.Location = new System.Drawing.Point(862, 97);
            this.PPGMOD1_CFG3_Label.Name = "PPGMOD1_CFG3_Label";
            this.PPGMOD1_CFG3_Label.Size = new System.Drawing.Size(79, 12);
            this.PPGMOD1_CFG3_Label.TabIndex = 32;
            this.PPGMOD1_CFG3_Label.Text = "PPGMOD1 CFG3";
            // 
            // PPGMOD1_CFG2_Label
            // 
            this.PPGMOD1_CFG2_Label.AutoSize = true;
            this.PPGMOD1_CFG2_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPGMOD1_CFG2_Label.Location = new System.Drawing.Point(861, 78);
            this.PPGMOD1_CFG2_Label.Name = "PPGMOD1_CFG2_Label";
            this.PPGMOD1_CFG2_Label.Size = new System.Drawing.Size(79, 12);
            this.PPGMOD1_CFG2_Label.TabIndex = 31;
            this.PPGMOD1_CFG2_Label.Text = "PPGMOD1 CFG2";
            // 
            // PPGMOD1_CFG1_Label
            // 
            this.PPGMOD1_CFG1_Label.AutoSize = true;
            this.PPGMOD1_CFG1_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPGMOD1_CFG1_Label.Location = new System.Drawing.Point(861, 59);
            this.PPGMOD1_CFG1_Label.Name = "PPGMOD1_CFG1_Label";
            this.PPGMOD1_CFG1_Label.Size = new System.Drawing.Size(79, 12);
            this.PPGMOD1_CFG1_Label.TabIndex = 30;
            this.PPGMOD1_CFG1_Label.Text = "PPGMOD1 CFG1";
            // 
            // PPGMOD1_CFG3_Value
            // 
            this.PPGMOD1_CFG3_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPGMOD1_CFG3_Value.Location = new System.Drawing.Point(942, 95);
            this.PPGMOD1_CFG3_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.PPGMOD1_CFG3_Value.Name = "PPGMOD1_CFG3_Value";
            this.PPGMOD1_CFG3_Value.Size = new System.Drawing.Size(38, 17);
            this.PPGMOD1_CFG3_Value.TabIndex = 29;
            this.PPGMOD1_CFG3_Value.Value = new decimal(new int[] {
            60,
            0,
            0,
            0});
            // 
            // PPGMOD1_CFG2_Value
            // 
            this.PPGMOD1_CFG2_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPGMOD1_CFG2_Value.Location = new System.Drawing.Point(942, 76);
            this.PPGMOD1_CFG2_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.PPGMOD1_CFG2_Value.Name = "PPGMOD1_CFG2_Value";
            this.PPGMOD1_CFG2_Value.Size = new System.Drawing.Size(38, 17);
            this.PPGMOD1_CFG2_Value.TabIndex = 28;
            this.PPGMOD1_CFG2_Value.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // PPGMOD1_CFG1_Value
            // 
            this.PPGMOD1_CFG1_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPGMOD1_CFG1_Value.Location = new System.Drawing.Point(942, 57);
            this.PPGMOD1_CFG1_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.PPGMOD1_CFG1_Value.Name = "PPGMOD1_CFG1_Value";
            this.PPGMOD1_CFG1_Value.Size = new System.Drawing.Size(38, 17);
            this.PPGMOD1_CFG1_Value.TabIndex = 27;
            this.PPGMOD1_CFG1_Value.Value = new decimal(new int[] {
            159,
            0,
            0,
            0});
            // 
            // PPG_Reg_Send
            // 
            this.PPG_Reg_Send.AutoSize = true;
            this.PPG_Reg_Send.Location = new System.Drawing.Point(3, 0);
            this.PPG_Reg_Send.Name = "PPG_Reg_Send";
            this.PPG_Reg_Send.Size = new System.Drawing.Size(48, 17);
            this.PPG_Reg_Send.TabIndex = 26;
            this.PPG_Reg_Send.Text = "PPG";
            this.PPG_Reg_Send.UseVisualStyleBackColor = true;
            // 
            // PPG_FREQ_H_Label
            // 
            this.PPG_FREQ_H_Label.AutoSize = true;
            this.PPG_FREQ_H_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG_FREQ_H_Label.Location = new System.Drawing.Point(981, 41);
            this.PPG_FREQ_H_Label.Name = "PPG_FREQ_H_Label";
            this.PPG_FREQ_H_Label.Size = new System.Drawing.Size(25, 12);
            this.PPG_FREQ_H_Label.TabIndex = 25;
            this.PPG_FREQ_H_Label.Text = "0x02";
            // 
            // PPG_FREQ_L_Label
            // 
            this.PPG_FREQ_L_Label.AutoSize = true;
            this.PPG_FREQ_L_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG_FREQ_L_Label.Location = new System.Drawing.Point(981, 24);
            this.PPG_FREQ_L_Label.Name = "PPG_FREQ_L_Label";
            this.PPG_FREQ_L_Label.Size = new System.Drawing.Size(26, 12);
            this.PPG_FREQ_L_Label.TabIndex = 24;
            this.PPG_FREQ_L_Label.Text = "0x7F";
            // 
            // LED1_ICTRL_Label
            // 
            this.LED1_ICTRL_Label.AutoSize = true;
            this.LED1_ICTRL_Label.Enabled = false;
            this.LED1_ICTRL_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED1_ICTRL_Label.Location = new System.Drawing.Point(120, 25);
            this.LED1_ICTRL_Label.Name = "LED1_ICTRL_Label";
            this.LED1_ICTRL_Label.Size = new System.Drawing.Size(26, 12);
            this.LED1_ICTRL_Label.TabIndex = 23;
            this.LED1_ICTRL_Label.Text = "0x0F";
            // 
            // PPG_FREQ_H
            // 
            this.PPG_FREQ_H.AutoSize = true;
            this.PPG_FREQ_H.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG_FREQ_H.Location = new System.Drawing.Point(861, 40);
            this.PPG_FREQ_H.Name = "PPG_FREQ_H";
            this.PPG_FREQ_H.Size = new System.Drawing.Size(67, 12);
            this.PPG_FREQ_H.TabIndex = 22;
            this.PPG_FREQ_H.Text = "PPG_FREQ_H";
            // 
            // PPG_FREQ_L
            // 
            this.PPG_FREQ_L.AutoSize = true;
            this.PPG_FREQ_L.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG_FREQ_L.Location = new System.Drawing.Point(863, 21);
            this.PPG_FREQ_L.Name = "PPG_FREQ_L";
            this.PPG_FREQ_L.Size = new System.Drawing.Size(65, 12);
            this.PPG_FREQ_L.TabIndex = 21;
            this.PPG_FREQ_L.Text = "PPG_FREQ_L";
            // 
            // LED1_ICTRL
            // 
            this.LED1_ICTRL.AutoSize = true;
            this.LED1_ICTRL.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED1_ICTRL.Location = new System.Drawing.Point(0, 20);
            this.LED1_ICTRL.Name = "LED1_ICTRL";
            this.LED1_ICTRL.Size = new System.Drawing.Size(59, 12);
            this.LED1_ICTRL.TabIndex = 16;
            this.LED1_ICTRL.Text = "LED 1 ICTRL";
            // 
            // PPG_FREQ_H_Value
            // 
            this.PPG_FREQ_H_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG_FREQ_H_Value.Location = new System.Drawing.Point(942, 38);
            this.PPG_FREQ_H_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.PPG_FREQ_H_Value.Name = "PPG_FREQ_H_Value";
            this.PPG_FREQ_H_Value.Size = new System.Drawing.Size(38, 17);
            this.PPG_FREQ_H_Value.TabIndex = 20;
            this.PPG_FREQ_H_Value.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // PPG_FREQ_L_Value
            // 
            this.PPG_FREQ_L_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG_FREQ_L_Value.Location = new System.Drawing.Point(942, 19);
            this.PPG_FREQ_L_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.PPG_FREQ_L_Value.Name = "PPG_FREQ_L_Value";
            this.PPG_FREQ_L_Value.Size = new System.Drawing.Size(38, 17);
            this.PPG_FREQ_L_Value.TabIndex = 21;
            this.PPG_FREQ_L_Value.Value = new decimal(new int[] {
            127,
            0,
            0,
            0});
            // 
            // LED1_ICTRL_Value
            // 
            this.LED1_ICTRL_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED1_ICTRL_Value.Location = new System.Drawing.Point(81, 20);
            this.LED1_ICTRL_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.LED1_ICTRL_Value.Name = "LED1_ICTRL_Value";
            this.LED1_ICTRL_Value.Size = new System.Drawing.Size(38, 17);
            this.LED1_ICTRL_Value.TabIndex = 20;
            this.LED1_ICTRL_Value.Value = new decimal(new int[] {
            16,
            0,
            0,
            0});
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(0, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(51, 13);
            this.label3.TabIndex = 18;
            this.label3.Text = "Registers";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.ECG2_FREQ_L);
            this.groupBox1.Controls.Add(this.ECG_FREQ_H);
            this.groupBox1.Controls.Add(this.numericUpDown6);
            this.groupBox1.Controls.Add(this.ECG_FREQ_L);
            this.groupBox1.Controls.Add(this.numericUpDown5);
            this.groupBox1.Controls.Add(this.ECG1_FREQ_L);
            this.groupBox1.Controls.Add(this.numericUpDown4);
            this.groupBox1.Controls.Add(this.ECG1_FREQ_H);
            this.groupBox1.Controls.Add(this.numericUpDown3);
            this.groupBox1.Controls.Add(this.ECG2_FREQ_H);
            this.groupBox1.Controls.Add(this.numericUpDown2);
            this.groupBox1.Controls.Add(this.numericUpDown1);
            this.groupBox1.Location = new System.Drawing.Point(1038, 3);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(142, 188);
            this.groupBox1.TabIndex = 16;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "ECG Configuration";
            // 
            // ECG2_FREQ_L
            // 
            this.ECG2_FREQ_L.AutoSize = true;
            this.ECG2_FREQ_L.Location = new System.Drawing.Point(3, 133);
            this.ECG2_FREQ_L.Name = "ECG2_FREQ_L";
            this.ECG2_FREQ_L.Size = new System.Drawing.Size(82, 13);
            this.ECG2_FREQ_L.TabIndex = 7;
            this.ECG2_FREQ_L.Text = "ECG2_FREQ_L";
            // 
            // ECG_FREQ_H
            // 
            this.ECG_FREQ_H.AutoSize = true;
            this.ECG_FREQ_H.Location = new System.Drawing.Point(3, 54);
            this.ECG_FREQ_H.Name = "ECG_FREQ_H";
            this.ECG_FREQ_H.Size = new System.Drawing.Size(78, 13);
            this.ECG_FREQ_H.TabIndex = 3;
            this.ECG_FREQ_H.Text = "ECG_FREQ_H";
            // 
            // numericUpDown6
            // 
            this.numericUpDown6.Location = new System.Drawing.Point(91, 152);
            this.numericUpDown6.Name = "numericUpDown6";
            this.numericUpDown6.Size = new System.Drawing.Size(43, 20);
            this.numericUpDown6.TabIndex = 14;
            // 
            // ECG_FREQ_L
            // 
            this.ECG_FREQ_L.AutoSize = true;
            this.ECG_FREQ_L.Location = new System.Drawing.Point(3, 26);
            this.ECG_FREQ_L.Name = "ECG_FREQ_L";
            this.ECG_FREQ_L.Size = new System.Drawing.Size(76, 13);
            this.ECG_FREQ_L.TabIndex = 4;
            this.ECG_FREQ_L.Text = "ECG_FREQ_L";
            // 
            // numericUpDown5
            // 
            this.numericUpDown5.Location = new System.Drawing.Point(91, 126);
            this.numericUpDown5.Name = "numericUpDown5";
            this.numericUpDown5.Size = new System.Drawing.Size(43, 20);
            this.numericUpDown5.TabIndex = 13;
            // 
            // ECG1_FREQ_L
            // 
            this.ECG1_FREQ_L.AutoSize = true;
            this.ECG1_FREQ_L.Location = new System.Drawing.Point(3, 80);
            this.ECG1_FREQ_L.Name = "ECG1_FREQ_L";
            this.ECG1_FREQ_L.Size = new System.Drawing.Size(82, 13);
            this.ECG1_FREQ_L.TabIndex = 5;
            this.ECG1_FREQ_L.Text = "ECG1_FREQ_L";
            // 
            // numericUpDown4
            // 
            this.numericUpDown4.Location = new System.Drawing.Point(91, 99);
            this.numericUpDown4.Name = "numericUpDown4";
            this.numericUpDown4.Size = new System.Drawing.Size(43, 20);
            this.numericUpDown4.TabIndex = 12;
            // 
            // ECG1_FREQ_H
            // 
            this.ECG1_FREQ_H.AutoSize = true;
            this.ECG1_FREQ_H.Location = new System.Drawing.Point(3, 106);
            this.ECG1_FREQ_H.Name = "ECG1_FREQ_H";
            this.ECG1_FREQ_H.Size = new System.Drawing.Size(84, 13);
            this.ECG1_FREQ_H.TabIndex = 6;
            this.ECG1_FREQ_H.Text = "ECG1_FREQ_H";
            // 
            // numericUpDown3
            // 
            this.numericUpDown3.Location = new System.Drawing.Point(91, 73);
            this.numericUpDown3.Name = "numericUpDown3";
            this.numericUpDown3.Size = new System.Drawing.Size(43, 20);
            this.numericUpDown3.TabIndex = 11;
            // 
            // ECG2_FREQ_H
            // 
            this.ECG2_FREQ_H.AutoSize = true;
            this.ECG2_FREQ_H.Location = new System.Drawing.Point(1, 159);
            this.ECG2_FREQ_H.Name = "ECG2_FREQ_H";
            this.ECG2_FREQ_H.Size = new System.Drawing.Size(84, 13);
            this.ECG2_FREQ_H.TabIndex = 8;
            this.ECG2_FREQ_H.Text = "ECG2_FREQ_H";
            // 
            // numericUpDown2
            // 
            this.numericUpDown2.Location = new System.Drawing.Point(91, 47);
            this.numericUpDown2.Name = "numericUpDown2";
            this.numericUpDown2.Size = new System.Drawing.Size(43, 20);
            this.numericUpDown2.TabIndex = 10;
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(91, 20);
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(43, 20);
            this.numericUpDown1.TabIndex = 9;
            // 
            // Power
            // 
            this.Power.Controls.Add(this.IF_CFG);
            this.Power.Controls.Add(this.IF_CFG_Label);
            this.Power.Controls.Add(this.IF_CFG_Value);
            this.Power.Controls.Add(this.ISO_Label);
            this.Power.Controls.Add(this.CLK_ISO_Value);
            this.Power.Controls.Add(this.CLK_CFG_Value);
            this.Power.Controls.Add(this.CLK_LBL);
            this.Power.Controls.Add(this.Power_Reg_Send);
            this.Power.Controls.Add(this.PWR_CFG_Value);
            this.Power.Controls.Add(this.Pwr_label);
            this.Power.Location = new System.Drawing.Point(3, 13);
            this.Power.Name = "Power";
            this.Power.Size = new System.Drawing.Size(177, 121);
            this.Power.TabIndex = 17;
            this.Power.TabStop = false;
            // 
            // IF_CFG
            // 
            this.IF_CFG.AutoSize = true;
            this.IF_CFG.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IF_CFG.Location = new System.Drawing.Point(141, 97);
            this.IF_CFG.Name = "IF_CFG";
            this.IF_CFG.Size = new System.Drawing.Size(30, 13);
            this.IF_CFG.TabIndex = 44;
            this.IF_CFG.Text = "0x02";
            // 
            // IF_CFG_Label
            // 
            this.IF_CFG_Label.AutoSize = true;
            this.IF_CFG_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IF_CFG_Label.Location = new System.Drawing.Point(-1, 96);
            this.IF_CFG_Label.Name = "IF_CFG_Label";
            this.IF_CFG_Label.Size = new System.Drawing.Size(40, 13);
            this.IF_CFG_Label.TabIndex = 43;
            this.IF_CFG_Label.Text = "IF CFG";
            // 
            // IF_CFG_Value
            // 
            this.IF_CFG_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.IF_CFG_Value.Location = new System.Drawing.Point(96, 95);
            this.IF_CFG_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.IF_CFG_Value.Name = "IF_CFG_Value";
            this.IF_CFG_Value.Size = new System.Drawing.Size(43, 18);
            this.IF_CFG_Value.TabIndex = 42;
            this.IF_CFG_Value.Value = new decimal(new int[] {
            193,
            0,
            0,
            0});
            // 
            // ISO_Label
            // 
            this.ISO_Label.AutoSize = true;
            this.ISO_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ISO_Label.Location = new System.Drawing.Point(6, 45);
            this.ISO_Label.Name = "ISO_Label";
            this.ISO_Label.Size = new System.Drawing.Size(25, 13);
            this.ISO_Label.TabIndex = 18;
            this.ISO_Label.Text = "ISO";
            // 
            // CLK_ISO_Value
            // 
            this.CLK_ISO_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CLK_ISO_Value.Location = new System.Drawing.Point(96, 40);
            this.CLK_ISO_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.CLK_ISO_Value.Name = "CLK_ISO_Value";
            this.CLK_ISO_Value.Size = new System.Drawing.Size(43, 18);
            this.CLK_ISO_Value.TabIndex = 17;
            this.CLK_ISO_Value.Value = new decimal(new int[] {
            8,
            0,
            0,
            0});
            // 
            // Power_Reg_Send
            // 
            this.Power_Reg_Send.AutoSize = true;
            this.Power_Reg_Send.Location = new System.Drawing.Point(4, 0);
            this.Power_Reg_Send.Name = "Power_Reg_Send";
            this.Power_Reg_Send.Size = new System.Drawing.Size(56, 17);
            this.Power_Reg_Send.TabIndex = 16;
            this.Power_Reg_Send.Text = "Power";
            this.Power_Reg_Send.UseVisualStyleBackColor = true;
            // 
            // PWR_CFG_Value
            // 
            this.PWR_CFG_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PWR_CFG_Value.Location = new System.Drawing.Point(96, 19);
            this.PWR_CFG_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.PWR_CFG_Value.Name = "PWR_CFG_Value";
            this.PWR_CFG_Value.Size = new System.Drawing.Size(43, 18);
            this.PWR_CFG_Value.TabIndex = 0;
            this.PWR_CFG_Value.Value = new decimal(new int[] {
            23,
            0,
            0,
            0});
            // 
            // Pwr_label
            // 
            this.Pwr_label.AutoSize = true;
            this.Pwr_label.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Pwr_label.Location = new System.Drawing.Point(6, 26);
            this.Pwr_label.Name = "Pwr_label";
            this.Pwr_label.Size = new System.Drawing.Size(30, 13);
            this.Pwr_label.TabIndex = 1;
            this.Pwr_label.Text = "PWR";
            // 
            // CLK_CFG_Value
            // 
            this.CLK_CFG_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CLK_CFG_Value.Location = new System.Drawing.Point(96, 63);
            this.CLK_CFG_Value.Name = "CLK_CFG_Value";
            this.CLK_CFG_Value.Size = new System.Drawing.Size(43, 18);
            this.CLK_CFG_Value.TabIndex = 15;
            this.CLK_CFG_Value.Value = new decimal(new int[] {
            7,
            0,
            0,
            0});
            // 
            // CLK_LBL
            // 
            this.CLK_LBL.AutoSize = true;
            this.CLK_LBL.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.CLK_LBL.Location = new System.Drawing.Point(6, 65);
            this.CLK_LBL.Name = "CLK_LBL";
            this.CLK_LBL.Size = new System.Drawing.Size(27, 13);
            this.CLK_LBL.TabIndex = 2;
            this.CLK_LBL.Text = "CLK";
            // 
            // Plotter
            // 
            this.Plotter.Controls.Add(this.MA_Value);
            this.Plotter.Controls.Add(this.Smooting_But);
            this.Plotter.Controls.Add(this.Dot_But);
            this.Plotter.Controls.Add(this.Marker_But);
            this.Plotter.Controls.Add(this.AUC_But);
            this.Plotter.Controls.Add(this.PPG_Label);
            this.Plotter.Controls.Add(this.IMU_Label);
            this.Plotter.Controls.Add(this.GSR_Label);
            this.Plotter.Controls.Add(this.Record_But);
            this.Plotter.Controls.Add(this.Plot_Reset);
            this.Plotter.Controls.Add(this.Interpolation_But);
            this.Plotter.Controls.Add(this.Autoscale_But);
            this.Plotter.Controls.Add(this.Plot_Panel_ACC);
            this.Plotter.Controls.Add(this.Print_EN);
            this.Plotter.Controls.Add(this.Plot_Panel_GSR);
            this.Plotter.Controls.Add(this.Plot_Panel_PPG);
            this.Plotter.Controls.Add(this.Wearable_Values);
            this.Plotter.Enabled = false;
            this.Plotter.Font = new System.Drawing.Font("Arial Narrow", 11F);
            this.Plotter.Location = new System.Drawing.Point(180, 378);
            this.Plotter.Name = "Plotter";
            this.Plotter.Size = new System.Drawing.Size(1008, 332);
            this.Plotter.TabIndex = 6;
            this.Plotter.TabStop = false;
            this.Plotter.Text = "Plotter";
            this.Plotter.Enter += new System.EventHandler(this.Plotter_Enter);
            // 
            // MA_Value
            // 
            this.MA_Value.Location = new System.Drawing.Point(753, 26);
            this.MA_Value.Margin = new System.Windows.Forms.Padding(2);
            this.MA_Value.Name = "MA_Value";
            this.MA_Value.Size = new System.Drawing.Size(32, 24);
            this.MA_Value.TabIndex = 54;
            this.MA_Value.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            // 
            // Smooting_But
            // 
            this.Smooting_But.FlatAppearance.BorderSize = 0;
            this.Smooting_But.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Smooting_But.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Smooting_But.ForeColor = System.Drawing.SystemColors.Highlight;
            this.Smooting_But.Location = new System.Drawing.Point(666, 28);
            this.Smooting_But.Name = "Smooting_But";
            this.Smooting_But.Size = new System.Drawing.Size(82, 23);
            this.Smooting_But.TabIndex = 52;
            this.Smooting_But.Text = "Smooting";
            this.Smooting_But.UseVisualStyleBackColor = true;
            this.Smooting_But.Click += new System.EventHandler(this.Smoothing_But_Click);
            // 
            // Dot_But
            // 
            this.Dot_But.FlatAppearance.BorderSize = 0;
            this.Dot_But.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Dot_But.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Dot_But.ForeColor = System.Drawing.SystemColors.Highlight;
            this.Dot_But.Location = new System.Drawing.Point(416, 30);
            this.Dot_But.Name = "Dot_But";
            this.Dot_But.Size = new System.Drawing.Size(49, 23);
            this.Dot_But.TabIndex = 53;
            this.Dot_But.Text = "Dot";
            this.Dot_But.UseVisualStyleBackColor = true;
            this.Dot_But.Click += new System.EventHandler(this.Plot_Dot);
            // 
            // Marker_But
            // 
            this.Marker_But.FlatAppearance.BorderSize = 0;
            this.Marker_But.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Marker_But.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Marker_But.ForeColor = System.Drawing.SystemColors.Highlight;
            this.Marker_But.Location = new System.Drawing.Point(471, 30);
            this.Marker_But.Name = "Marker_But";
            this.Marker_But.Size = new System.Drawing.Size(68, 23);
            this.Marker_But.TabIndex = 51;
            this.Marker_But.Text = "Marker";
            this.Marker_But.UseVisualStyleBackColor = true;
            this.Marker_But.Click += new System.EventHandler(this.Marker_But_Click);
            // 
            // AUC_But
            // 
            this.AUC_But.FlatAppearance.BorderSize = 0;
            this.AUC_But.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.AUC_But.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.AUC_But.ForeColor = System.Drawing.SystemColors.Highlight;
            this.AUC_But.Location = new System.Drawing.Point(353, 30);
            this.AUC_But.Name = "AUC_But";
            this.AUC_But.Size = new System.Drawing.Size(57, 23);
            this.AUC_But.TabIndex = 50;
            this.AUC_But.Text = "AUC";
            this.AUC_But.UseVisualStyleBackColor = true;
            this.AUC_But.Click += new System.EventHandler(this.AUC_But_Click);
            // 
            // PPG_Label
            // 
            this.PPG_Label.AutoSize = true;
            this.PPG_Label.Enabled = false;
            this.PPG_Label.Font = new System.Drawing.Font("Arial Narrow", 11F);
            this.PPG_Label.Location = new System.Drawing.Point(279, 309);
            this.PPG_Label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.PPG_Label.Name = "PPG_Label";
            this.PPG_Label.Size = new System.Drawing.Size(35, 20);
            this.PPG_Label.TabIndex = 49;
            this.PPG_Label.Text = "PPG";
            // 
            // IMU_Label
            // 
            this.IMU_Label.AutoSize = true;
            this.IMU_Label.Enabled = false;
            this.IMU_Label.Font = new System.Drawing.Font("Arial Narrow", 11F);
            this.IMU_Label.Location = new System.Drawing.Point(564, 309);
            this.IMU_Label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.IMU_Label.Name = "IMU_Label";
            this.IMU_Label.Size = new System.Drawing.Size(32, 20);
            this.IMU_Label.TabIndex = 48;
            this.IMU_Label.Text = "IMU";
            // 
            // GSR_Label
            // 
            this.GSR_Label.AutoSize = true;
            this.GSR_Label.Enabled = false;
            this.GSR_Label.Font = new System.Drawing.Font("Arial Narrow", 11F);
            this.GSR_Label.Location = new System.Drawing.Point(829, 309);
            this.GSR_Label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.GSR_Label.Name = "GSR_Label";
            this.GSR_Label.Size = new System.Drawing.Size(36, 20);
            this.GSR_Label.TabIndex = 47;
            this.GSR_Label.Text = "GSR";
            // 
            // Record_But
            // 
            this.Record_But.FlatAppearance.BorderSize = 0;
            this.Record_But.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Record_But.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Record_But.ForeColor = System.Drawing.SystemColors.Highlight;
            this.Record_But.Image = global::MoveR_Wearable.Properties.Resources.Rec_Off;
            this.Record_But.Location = new System.Drawing.Point(982, 11);
            this.Record_But.Margin = new System.Windows.Forms.Padding(2);
            this.Record_But.Name = "Record_But";
            this.Record_But.Size = new System.Drawing.Size(25, 23);
            this.Record_But.TabIndex = 30;
            this.Record_But.UseVisualStyleBackColor = true;
            this.Record_But.Click += new System.EventHandler(this.Record_Data);
            // 
            // Plot_Reset
            // 
            this.Plot_Reset.FlatAppearance.BorderSize = 0;
            this.Plot_Reset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Plot_Reset.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Plot_Reset.ForeColor = System.Drawing.SystemColors.Highlight;
            this.Plot_Reset.Location = new System.Drawing.Point(536, 30);
            this.Plot_Reset.Name = "Plot_Reset";
            this.Plot_Reset.Size = new System.Drawing.Size(60, 23);
            this.Plot_Reset.TabIndex = 2;
            this.Plot_Reset.Text = "Reset";
            this.Plot_Reset.UseVisualStyleBackColor = true;
            // 
            // Interpolation_But
            // 
            this.Interpolation_But.FlatAppearance.BorderSize = 0;
            this.Interpolation_But.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Interpolation_But.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Interpolation_But.ForeColor = System.Drawing.SystemColors.Highlight;
            this.Interpolation_But.Location = new System.Drawing.Point(259, 28);
            this.Interpolation_But.Name = "Interpolation_But";
            this.Interpolation_But.Size = new System.Drawing.Size(88, 23);
            this.Interpolation_But.TabIndex = 1;
            this.Interpolation_But.Text = "Interpolation";
            this.Interpolation_But.UseVisualStyleBackColor = true;
            this.Interpolation_But.Click += new System.EventHandler(this.Interpolation_But_Click);
            // 
            // Autoscale_But
            // 
            this.Autoscale_But.FlatAppearance.BorderSize = 0;
            this.Autoscale_But.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Autoscale_But.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Autoscale_But.ForeColor = System.Drawing.SystemColors.Highlight;
            this.Autoscale_But.Location = new System.Drawing.Point(595, 28);
            this.Autoscale_But.Name = "Autoscale_But";
            this.Autoscale_But.Size = new System.Drawing.Size(71, 23);
            this.Autoscale_But.TabIndex = 0;
            this.Autoscale_But.Text = "Autoscale";
            this.Autoscale_But.UseVisualStyleBackColor = true;
            this.Autoscale_But.Click += new System.EventHandler(this.Autoscale_But_Click);
            // 
            // Plot_Panel_ACC
            // 
            this.Plot_Panel_ACC.Location = new System.Drawing.Point(446, 61);
            this.Plot_Panel_ACC.Margin = new System.Windows.Forms.Padding(2);
            this.Plot_Panel_ACC.Name = "Plot_Panel_ACC";
            this.Plot_Panel_ACC.Size = new System.Drawing.Size(265, 248);
            this.Plot_Panel_ACC.TabIndex = 36;
            // 
            // Print_EN
            // 
            this.Print_EN.FlatAppearance.BorderSize = 0;
            this.Print_EN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Print_EN.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Print_EN.ForeColor = System.Drawing.SystemColors.Highlight;
            this.Print_EN.Location = new System.Drawing.Point(177, 28);
            this.Print_EN.Name = "Print_EN";
            this.Print_EN.Size = new System.Drawing.Size(75, 23);
            this.Print_EN.TabIndex = 4;
            this.Print_EN.Text = "En-Print";
            this.Print_EN.UseVisualStyleBackColor = true;
            this.Print_EN.Click += new System.EventHandler(this.Print_EN_Click);
            // 
            // Plot_Panel_GSR
            // 
            this.Plot_Panel_GSR.Location = new System.Drawing.Point(715, 61);
            this.Plot_Panel_GSR.Margin = new System.Windows.Forms.Padding(2);
            this.Plot_Panel_GSR.Name = "Plot_Panel_GSR";
            this.Plot_Panel_GSR.Size = new System.Drawing.Size(265, 248);
            this.Plot_Panel_GSR.TabIndex = 36;
            this.Plot_Panel_GSR.Paint += new System.Windows.Forms.PaintEventHandler(this.Plot_Panel_GSR_Paint);
            // 
            // Plot_Panel_PPG
            // 
            this.Plot_Panel_PPG.Location = new System.Drawing.Point(177, 61);
            this.Plot_Panel_PPG.Margin = new System.Windows.Forms.Padding(2);
            this.Plot_Panel_PPG.Name = "Plot_Panel_PPG";
            this.Plot_Panel_PPG.Size = new System.Drawing.Size(265, 248);
            this.Plot_Panel_PPG.TabIndex = 35;
            // 
            // Wearable_Values
            // 
            this.Wearable_Values.Controls.Add(this.BATT_LVL);
            this.Wearable_Values.Controls.Add(this.Batt_Label);
            this.Wearable_Values.Controls.Add(this.HR_Label);
            this.Wearable_Values.Controls.Add(this.Pedo_Label);
            this.Wearable_Values.Controls.Add(this.Activity_Label);
            this.Wearable_Values.Controls.Add(this.Temp_Label);
            this.Wearable_Values.Controls.Add(this.pictureBox6);
            this.Wearable_Values.Controls.Add(this.pictureBox5);
            this.Wearable_Values.Controls.Add(this.Reset_Pedometer);
            this.Wearable_Values.Controls.Add(this.HR_Value);
            this.Wearable_Values.Controls.Add(this.BATT_VLT);
            this.Wearable_Values.Controls.Add(this.BATT_CUR);
            this.Wearable_Values.Controls.Add(this.Step_Value);
            this.Wearable_Values.Controls.Add(this.pictureBox4);
            this.Wearable_Values.Controls.Add(this.Activity_Value);
            this.Wearable_Values.Controls.Add(this.pictureBox3);
            this.Wearable_Values.Controls.Add(this.pictureBox2);
            this.Wearable_Values.Controls.Add(this.Temp_Value);
            this.Wearable_Values.Font = new System.Drawing.Font("Arial Narrow", 9F);
            this.Wearable_Values.Location = new System.Drawing.Point(5, 23);
            this.Wearable_Values.Margin = new System.Windows.Forms.Padding(2);
            this.Wearable_Values.Name = "Wearable_Values";
            this.Wearable_Values.Padding = new System.Windows.Forms.Padding(2);
            this.Wearable_Values.Size = new System.Drawing.Size(169, 288);
            this.Wearable_Values.TabIndex = 34;
            this.Wearable_Values.TabStop = false;
            this.Wearable_Values.Text = "Measures";
            // 
            // BATT_LVL
            // 
            this.BATT_LVL.AutoSize = true;
            this.BATT_LVL.Font = new System.Drawing.Font("Arial Narrow", 10F);
            this.BATT_LVL.Location = new System.Drawing.Point(120, 232);
            this.BATT_LVL.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.BATT_LVL.Name = "BATT_LVL";
            this.BATT_LVL.Size = new System.Drawing.Size(24, 17);
            this.BATT_LVL.TabIndex = 6;
            this.BATT_LVL.Text = "NA";
            // 
            // Batt_Label
            // 
            this.Batt_Label.AutoSize = true;
            this.Batt_Label.Enabled = false;
            this.Batt_Label.Location = new System.Drawing.Point(43, 262);
            this.Batt_Label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Batt_Label.Name = "Batt_Label";
            this.Batt_Label.Size = new System.Drawing.Size(52, 16);
            this.Batt_Label.TabIndex = 47;
            this.Batt_Label.Text = "BATTERY";
            // 
            // HR_Label
            // 
            this.HR_Label.AutoSize = true;
            this.HR_Label.Enabled = false;
            this.HR_Label.Location = new System.Drawing.Point(43, 215);
            this.HR_Label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.HR_Label.Name = "HR_Label";
            this.HR_Label.Size = new System.Drawing.Size(22, 16);
            this.HR_Label.TabIndex = 46;
            this.HR_Label.Text = "HR";
            // 
            // Pedo_Label
            // 
            this.Pedo_Label.AutoSize = true;
            this.Pedo_Label.Enabled = false;
            this.Pedo_Label.Location = new System.Drawing.Point(43, 165);
            this.Pedo_Label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Pedo_Label.Name = "Pedo_Label";
            this.Pedo_Label.Size = new System.Drawing.Size(43, 16);
            this.Pedo_Label.TabIndex = 45;
            this.Pedo_Label.Text = "STEPS:";
            // 
            // Activity_Label
            // 
            this.Activity_Label.AutoSize = true;
            this.Activity_Label.Enabled = false;
            this.Activity_Label.Location = new System.Drawing.Point(43, 107);
            this.Activity_Label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Activity_Label.Name = "Activity_Label";
            this.Activity_Label.Size = new System.Drawing.Size(52, 16);
            this.Activity_Label.TabIndex = 44;
            this.Activity_Label.Text = "ACTIVITY";
            // 
            // Temp_Label
            // 
            this.Temp_Label.AutoSize = true;
            this.Temp_Label.Enabled = false;
            this.Temp_Label.Location = new System.Drawing.Point(43, 56);
            this.Temp_Label.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Temp_Label.Name = "Temp_Label";
            this.Temp_Label.Size = new System.Drawing.Size(38, 16);
            this.Temp_Label.TabIndex = 43;
            this.Temp_Label.Text = "TEMP.";
            this.Temp_Label.Click += new System.EventHandler(this.Temp_Label_Click);
            // 
            // pictureBox6
            // 
            this.pictureBox6.Image = global::MoveR_Wearable.Properties.Resources.Batt;
            this.pictureBox6.Location = new System.Drawing.Point(7, 250);
            this.pictureBox6.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox6.Name = "pictureBox6";
            this.pictureBox6.Size = new System.Drawing.Size(25, 34);
            this.pictureBox6.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox6.TabIndex = 42;
            this.pictureBox6.TabStop = false;
            // 
            // pictureBox5
            // 
            this.pictureBox5.Enabled = false;
            this.pictureBox5.Image = global::MoveR_Wearable.Properties.Resources.heart;
            this.pictureBox5.InitialImage = global::MoveR_Wearable.Properties.Resources.heart;
            this.pictureBox5.Location = new System.Drawing.Point(7, 209);
            this.pictureBox5.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(25, 28);
            this.pictureBox5.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox5.TabIndex = 41;
            this.pictureBox5.TabStop = false;
            // 
            // Reset_Pedometer
            // 
            this.Reset_Pedometer.FlatAppearance.BorderSize = 0;
            this.Reset_Pedometer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.Reset_Pedometer.Image = global::MoveR_Wearable.Properties.Resources.Ref;
            this.Reset_Pedometer.Location = new System.Drawing.Point(92, 161);
            this.Reset_Pedometer.Margin = new System.Windows.Forms.Padding(2);
            this.Reset_Pedometer.Name = "Reset_Pedometer";
            this.Reset_Pedometer.Size = new System.Drawing.Size(24, 20);
            this.Reset_Pedometer.TabIndex = 39;
            this.Reset_Pedometer.UseVisualStyleBackColor = true;
            this.Reset_Pedometer.Click += new System.EventHandler(this.Pedo_Reset);
            // 
            // HR_Value
            // 
            this.HR_Value.AutoSize = true;
            this.HR_Value.Font = new System.Drawing.Font("Arial Narrow", 10F);
            this.HR_Value.Location = new System.Drawing.Point(120, 209);
            this.HR_Value.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.HR_Value.Name = "HR_Value";
            this.HR_Value.Size = new System.Drawing.Size(24, 17);
            this.HR_Value.TabIndex = 7;
            this.HR_Value.Text = "NA";
            // 
            // BATT_VLT
            // 
            this.BATT_VLT.AutoSize = true;
            this.BATT_VLT.Font = new System.Drawing.Font("Arial Narrow", 10F);
            this.BATT_VLT.Location = new System.Drawing.Point(120, 266);
            this.BATT_VLT.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.BATT_VLT.Name = "BATT_VLT";
            this.BATT_VLT.Size = new System.Drawing.Size(24, 17);
            this.BATT_VLT.TabIndex = 8;
            this.BATT_VLT.Text = "NA";
            // 
            // BATT_CUR
            // 
            this.BATT_CUR.AutoSize = true;
            this.BATT_CUR.Font = new System.Drawing.Font("Arial Narrow", 10F);
            this.BATT_CUR.Location = new System.Drawing.Point(120, 250);
            this.BATT_CUR.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.BATT_CUR.Name = "BATT_CUR";
            this.BATT_CUR.Size = new System.Drawing.Size(24, 17);
            this.BATT_CUR.TabIndex = 7;
            this.BATT_CUR.Text = "NA";
            // 
            // Step_Value
            // 
            this.Step_Value.AutoSize = true;
            this.Step_Value.Font = new System.Drawing.Font("Arial Narrow", 10F);
            this.Step_Value.Location = new System.Drawing.Point(120, 165);
            this.Step_Value.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Step_Value.Name = "Step_Value";
            this.Step_Value.Size = new System.Drawing.Size(24, 17);
            this.Step_Value.TabIndex = 5;
            this.Step_Value.Text = "NA";
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox4.Image")));
            this.pictureBox4.Location = new System.Drawing.Point(1, 150);
            this.pictureBox4.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(41, 41);
            this.pictureBox4.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox4.TabIndex = 4;
            this.pictureBox4.TabStop = false;
            // 
            // Activity_Value
            // 
            this.Activity_Value.AutoSize = true;
            this.Activity_Value.Font = new System.Drawing.Font("Arial Narrow", 10F);
            this.Activity_Value.Location = new System.Drawing.Point(120, 107);
            this.Activity_Value.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Activity_Value.Name = "Activity_Value";
            this.Activity_Value.Size = new System.Drawing.Size(24, 17);
            this.Activity_Value.TabIndex = 3;
            this.Activity_Value.Text = "NA";
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(1, 98);
            this.pictureBox3.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(35, 33);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 2;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = global::MoveR_Wearable.Properties.Resources.Termo;
            this.pictureBox2.Location = new System.Drawing.Point(0, 38);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(2);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(39, 34);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 1;
            this.pictureBox2.TabStop = false;
            // 
            // Temp_Value
            // 
            this.Temp_Value.AutoSize = true;
            this.Temp_Value.Font = new System.Drawing.Font("Arial Narrow", 10F);
            this.Temp_Value.Location = new System.Drawing.Point(120, 56);
            this.Temp_Value.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Temp_Value.Name = "Temp_Value";
            this.Temp_Value.Size = new System.Drawing.Size(24, 17);
            this.Temp_Value.TabIndex = 0;
            this.Temp_Value.Text = "NA";
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.settingToolStripMenuItem,
            this.firmwareToolStripMenuItem,
            this.analyserToolStripMenuItem,
            this.helpToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(1191, 24);
            this.menuStrip1.TabIndex = 7;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(37, 20);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // settingToolStripMenuItem
            // 
            this.settingToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.communicationToolStripMenuItem,
            this.BLE_Analayser_Button,
            this.consoleToolStripMenuItem,
            this.devicesManagerToolStripMenuItem});
            this.settingToolStripMenuItem.Name = "settingToolStripMenuItem";
            this.settingToolStripMenuItem.Size = new System.Drawing.Size(56, 20);
            this.settingToolStripMenuItem.Text = "Setting";
            // 
            // communicationToolStripMenuItem
            // 
            this.communicationToolStripMenuItem.Name = "communicationToolStripMenuItem";
            this.communicationToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.communicationToolStripMenuItem.Text = "Communication";
            this.communicationToolStripMenuItem.Click += new System.EventHandler(this.Communication_Window);
            // 
            // BLE_Analayser_Button
            // 
            this.BLE_Analayser_Button.Name = "BLE_Analayser_Button";
            this.BLE_Analayser_Button.Size = new System.Drawing.Size(180, 22);
            this.BLE_Analayser_Button.Text = "BLE Analyser";
            this.BLE_Analayser_Button.Click += new System.EventHandler(this.BLE_Analayser_Page);
            // 
            // consoleToolStripMenuItem
            // 
            this.consoleToolStripMenuItem.Name = "consoleToolStripMenuItem";
            this.consoleToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.consoleToolStripMenuItem.Text = "Console";
            this.consoleToolStripMenuItem.Click += new System.EventHandler(this.Console_Window_Click);
            // 
            // devicesManagerToolStripMenuItem
            // 
            this.devicesManagerToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.moveRLiteToolStripMenuItem,
            this.moveRToolStripMenuItem,
            this.moveRProToolStripMenuItem});
            this.devicesManagerToolStripMenuItem.Name = "devicesManagerToolStripMenuItem";
            this.devicesManagerToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.devicesManagerToolStripMenuItem.Text = "Devices Manager";
            // 
            // moveRLiteToolStripMenuItem
            // 
            this.moveRLiteToolStripMenuItem.Name = "moveRLiteToolStripMenuItem";
            this.moveRLiteToolStripMenuItem.Size = new System.Drawing.Size(137, 22);
            this.moveRLiteToolStripMenuItem.Text = "MoveR-Lite";
            // 
            // moveRToolStripMenuItem
            // 
            this.moveRToolStripMenuItem.Name = "moveRToolStripMenuItem";
            this.moveRToolStripMenuItem.Size = new System.Drawing.Size(137, 22);
            this.moveRToolStripMenuItem.Text = "MoveR-Flex";
            this.moveRToolStripMenuItem.Click += new System.EventHandler(this.moveRToolStripMenuItem_Click);
            // 
            // moveRProToolStripMenuItem
            // 
            this.moveRProToolStripMenuItem.Name = "moveRProToolStripMenuItem";
            this.moveRProToolStripMenuItem.Size = new System.Drawing.Size(137, 22);
            this.moveRProToolStripMenuItem.Text = "MoveR-Pro";
            // 
            // firmwareToolStripMenuItem
            // 
            this.firmwareToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.updateToolStripMenuItem,
            this.manifestToolStripMenuItem});
            this.firmwareToolStripMenuItem.Name = "firmwareToolStripMenuItem";
            this.firmwareToolStripMenuItem.Size = new System.Drawing.Size(68, 20);
            this.firmwareToolStripMenuItem.Text = "Firmware";
            // 
            // updateToolStripMenuItem
            // 
            this.updateToolStripMenuItem.Name = "updateToolStripMenuItem";
            this.updateToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.updateToolStripMenuItem.Text = "Update";
            this.updateToolStripMenuItem.Click += new System.EventHandler(this.FW_Update_Window_Click);
            // 
            // manifestToolStripMenuItem
            // 
            this.manifestToolStripMenuItem.Name = "manifestToolStripMenuItem";
            this.manifestToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.manifestToolStripMenuItem.Text = "Manifest";
            this.manifestToolStripMenuItem.Click += new System.EventHandler(this.Manifest_Card_Click);
            // 
            // analyserToolStripMenuItem
            // 
            this.analyserToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.bLEConnectivityToolStripMenuItem});
            this.analyserToolStripMenuItem.Name = "analyserToolStripMenuItem";
            this.analyserToolStripMenuItem.Size = new System.Drawing.Size(64, 20);
            this.analyserToolStripMenuItem.Text = "Analyser";
            // 
            // bLEConnectivityToolStripMenuItem
            // 
            this.bLEConnectivityToolStripMenuItem.Name = "bLEConnectivityToolStripMenuItem";
            this.bLEConnectivityToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.bLEConnectivityToolStripMenuItem.Text = "BLE Connectivity";
            // 
            // helpToolStripMenuItem
            // 
            this.helpToolStripMenuItem.Name = "helpToolStripMenuItem";
            this.helpToolStripMenuItem.Size = new System.Drawing.Size(44, 20);
            this.helpToolStripMenuItem.Text = "Help";
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(61, 4);
            // 
            // Message
            // 
            this.Message.AutoSize = true;
            this.Message.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Message.Location = new System.Drawing.Point(13, 712);
            this.Message.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Message.Name = "Message";
            this.Message.Size = new System.Drawing.Size(75, 13);
            this.Message.TabIndex = 8;
            this.Message.Text = "Sample Rates:";
            // 
            // ACC_SR
            // 
            this.ACC_SR.AutoSize = true;
            this.ACC_SR.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ACC_SR.Location = new System.Drawing.Point(86, 714);
            this.ACC_SR.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.ACC_SR.Name = "ACC_SR";
            this.ACC_SR.Size = new System.Drawing.Size(37, 9);
            this.ACC_SR.TabIndex = 9;
            this.ACC_SR.Text = "ACC: NA";
            // 
            // GSR_SR
            // 
            this.GSR_SR.AutoSize = true;
            this.GSR_SR.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.GSR_SR.Location = new System.Drawing.Point(138, 714);
            this.GSR_SR.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.GSR_SR.Name = "GSR_SR";
            this.GSR_SR.Size = new System.Drawing.Size(37, 9);
            this.GSR_SR.TabIndex = 10;
            this.GSR_SR.Text = "GSR: NA";
            // 
            // PPG_SR
            // 
            this.PPG_SR.AutoSize = true;
            this.PPG_SR.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG_SR.Location = new System.Drawing.Point(186, 714);
            this.PPG_SR.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.PPG_SR.Name = "PPG_SR";
            this.PPG_SR.Size = new System.Drawing.Size(36, 9);
            this.PPG_SR.TabIndex = 11;
            this.PPG_SR.Text = "PPG: NA";
            // 
            // TEMP_SR
            // 
            this.TEMP_SR.AutoSize = true;
            this.TEMP_SR.Font = new System.Drawing.Font("Microsoft Sans Serif", 6F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TEMP_SR.Location = new System.Drawing.Point(234, 714);
            this.TEMP_SR.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.TEMP_SR.Name = "TEMP_SR";
            this.TEMP_SR.Size = new System.Drawing.Size(42, 9);
            this.TEMP_SR.TabIndex = 12;
            this.TEMP_SR.Text = "TEMP: NA";
            // 
            // Time
            // 
            this.Time.AutoSize = true;
            this.Time.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Time.Location = new System.Drawing.Point(1060, 714);
            this.Time.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.Time.Name = "Time";
            this.Time.Size = new System.Drawing.Size(49, 13);
            this.Time.TabIndex = 39;
            this.Time.Text = "00:00:00";
            // 
            // toolStripDropDown1
            // 
            this.toolStripDropDown1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.toolStripDropDown1.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.Flow;
            this.toolStripDropDown1.Name = "toolStripDropDown1";
            this.toolStripDropDown1.Size = new System.Drawing.Size(2, 4);
            // 
            // MoveR_Devices_Only
            // 
            this.MoveR_Devices_Only.AutoSize = true;
            this.MoveR_Devices_Only.Font = new System.Drawing.Font("Arial Rounded MT Bold", 8F);
            this.MoveR_Devices_Only.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.MoveR_Devices_Only.Location = new System.Drawing.Point(114, 408);
            this.MoveR_Devices_Only.Margin = new System.Windows.Forms.Padding(2);
            this.MoveR_Devices_Only.Name = "MoveR_Devices_Only";
            this.MoveR_Devices_Only.Size = new System.Drawing.Size(61, 16);
            this.MoveR_Devices_Only.TabIndex = 49;
            this.MoveR_Devices_Only.Text = "MoveR";
            this.MoveR_Devices_Only.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Arial Rounded MT Bold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(4, 409);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(58, 14);
            this.label2.TabIndex = 47;
            this.label2.Text = "Devices:";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(5, 569);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(59, 13);
            this.label1.TabIndex = 46;
            this.label1.Text = "Services:";
            // 
            // ServicesListview
            // 
            this.ServicesListview.HideSelection = false;
            this.ServicesListview.Location = new System.Drawing.Point(5, 588);
            this.ServicesListview.Margin = new System.Windows.Forms.Padding(2);
            this.ServicesListview.Name = "ServicesListview";
            this.ServicesListview.Size = new System.Drawing.Size(165, 119);
            this.ServicesListview.TabIndex = 45;
            this.ServicesListview.UseCompatibleStateImageBehavior = false;
            this.ServicesListview.View = System.Windows.Forms.View.Details;
            this.ServicesListview.MouseClick += new System.Windows.Forms.MouseEventHandler(this.ServicesListview_MouseClick);
            // 
            // BLEList
            // 
            this.BLEList.HideSelection = false;
            this.BLEList.Location = new System.Drawing.Point(5, 427);
            this.BLEList.Margin = new System.Windows.Forms.Padding(2);
            this.BLEList.Name = "BLEList";
            this.BLEList.Size = new System.Drawing.Size(165, 140);
            this.BLEList.TabIndex = 41;
            this.BLEList.UseCompatibleStateImageBehavior = false;
            // 
            // BLEConnect
            // 
            this.BLEConnect.FlatAppearance.BorderSize = 2;
            this.BLEConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BLEConnect.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BLEConnect.ForeColor = System.Drawing.SystemColors.Highlight;
            this.BLEConnect.Location = new System.Drawing.Point(90, 378);
            this.BLEConnect.Margin = new System.Windows.Forms.Padding(2);
            this.BLEConnect.Name = "BLEConnect";
            this.BLEConnect.Size = new System.Drawing.Size(80, 23);
            this.BLEConnect.TabIndex = 44;
            this.BLEConnect.Text = "Connect";
            this.BLEConnect.UseVisualStyleBackColor = true;
            this.BLEConnect.Click += new System.EventHandler(this.BLE_Connect);
            // 
            // BLEScan
            // 
            this.BLEScan.FlatAppearance.BorderSize = 2;
            this.BLEScan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BLEScan.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BLEScan.ForeColor = System.Drawing.SystemColors.Highlight;
            this.BLEScan.Location = new System.Drawing.Point(5, 378);
            this.BLEScan.Margin = new System.Windows.Forms.Padding(2);
            this.BLEScan.Name = "BLEScan";
            this.BLEScan.Size = new System.Drawing.Size(79, 23);
            this.BLEScan.TabIndex = 43;
            this.BLEScan.Text = "BLE Scan";
            this.BLEScan.UseVisualStyleBackColor = true;
            this.BLEScan.Click += new System.EventHandler(this.Start_BLE_Scan);
            // 
            // BLE_Waiting_box
            // 
            this.BLE_Waiting_box.Image = global::MoveR_Wearable.Properties.Resources.loading_gif;
            this.BLE_Waiting_box.Location = new System.Drawing.Point(16, 444);
            this.BLE_Waiting_box.Margin = new System.Windows.Forms.Padding(2);
            this.BLE_Waiting_box.Name = "BLE_Waiting_box";
            this.BLE_Waiting_box.Size = new System.Drawing.Size(133, 112);
            this.BLE_Waiting_box.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.BLE_Waiting_box.TabIndex = 48;
            this.BLE_Waiting_box.TabStop = false;
            this.BLE_Waiting_box.Visible = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Enabled = false;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(120, 44);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(26, 12);
            this.label4.TabIndex = 65;
            this.label4.Text = "0x0F";
            // 
            // LED2_ICTRL
            // 
            this.LED2_ICTRL.AutoSize = true;
            this.LED2_ICTRL.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED2_ICTRL.Location = new System.Drawing.Point(0, 39);
            this.LED2_ICTRL.Name = "LED2_ICTRL";
            this.LED2_ICTRL.Size = new System.Drawing.Size(59, 12);
            this.LED2_ICTRL.TabIndex = 63;
            this.LED2_ICTRL.Text = "LED 2 ICTRL";
            // 
            // LED2_ICTRL_Value
            // 
            this.LED2_ICTRL_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED2_ICTRL_Value.Location = new System.Drawing.Point(81, 39);
            this.LED2_ICTRL_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.LED2_ICTRL_Value.Name = "LED2_ICTRL_Value";
            this.LED2_ICTRL_Value.Size = new System.Drawing.Size(38, 17);
            this.LED2_ICTRL_Value.TabIndex = 64;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Enabled = false;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(120, 63);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(26, 12);
            this.label6.TabIndex = 68;
            this.label6.Text = "0x0F";
            // 
            // LED3_ICTRL
            // 
            this.LED3_ICTRL.AutoSize = true;
            this.LED3_ICTRL.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED3_ICTRL.Location = new System.Drawing.Point(0, 58);
            this.LED3_ICTRL.Name = "LED3_ICTRL";
            this.LED3_ICTRL.Size = new System.Drawing.Size(59, 12);
            this.LED3_ICTRL.TabIndex = 66;
            this.LED3_ICTRL.Text = "LED 3 ICTRL";
            // 
            // LED3_ICTRL_Value
            // 
            this.LED3_ICTRL_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED3_ICTRL_Value.Location = new System.Drawing.Point(81, 58);
            this.LED3_ICTRL_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.LED3_ICTRL_Value.Name = "LED3_ICTRL_Value";
            this.LED3_ICTRL_Value.Size = new System.Drawing.Size(38, 17);
            this.LED3_ICTRL_Value.TabIndex = 67;
            // 
            // PPG1_SUB_EN_Label
            // 
            this.PPG1_SUB_EN_Label.AutoSize = true;
            this.PPG1_SUB_EN_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG1_SUB_EN_Label.Location = new System.Drawing.Point(635, 136);
            this.PPG1_SUB_EN_Label.Name = "PPG1_SUB_EN_Label";
            this.PPG1_SUB_EN_Label.Size = new System.Drawing.Size(65, 12);
            this.PPG1_SUB_EN_Label.TabIndex = 47;
            this.PPG1_SUB_EN_Label.Text = "PPG1 SUB EN";
            // 
            // PPG1_SUB_EN_Value
            // 
            this.PPG1_SUB_EN_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG1_SUB_EN_Value.Location = new System.Drawing.Point(718, 134);
            this.PPG1_SUB_EN_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.PPG1_SUB_EN_Value.Name = "PPG1_SUB_EN_Value";
            this.PPG1_SUB_EN_Value.Size = new System.Drawing.Size(38, 17);
            this.PPG1_SUB_EN_Value.TabIndex = 46;
            this.PPG1_SUB_EN_Value.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            // 
            // PPG2_SUB_EN_Label
            // 
            this.PPG2_SUB_EN_Label.AutoSize = true;
            this.PPG2_SUB_EN_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG2_SUB_EN_Label.Location = new System.Drawing.Point(635, 155);
            this.PPG2_SUB_EN_Label.Name = "PPG2_SUB_EN_Label";
            this.PPG2_SUB_EN_Label.Size = new System.Drawing.Size(65, 12);
            this.PPG2_SUB_EN_Label.TabIndex = 47;
            this.PPG2_SUB_EN_Label.Text = "PPG2 SUB EN";
            // 
            // PPG2_SUB_EN_Value
            // 
            this.PPG2_SUB_EN_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG2_SUB_EN_Value.Location = new System.Drawing.Point(718, 153);
            this.PPG2_SUB_EN_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.PPG2_SUB_EN_Value.Name = "PPG2_SUB_EN_Value";
            this.PPG2_SUB_EN_Value.Size = new System.Drawing.Size(38, 17);
            this.PPG2_SUB_EN_Value.TabIndex = 46;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Enabled = false;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(120, 82);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(26, 12);
            this.label5.TabIndex = 71;
            this.label5.Text = "0x0F";
            // 
            // LED4_ICTRL
            // 
            this.LED4_ICTRL.AutoSize = true;
            this.LED4_ICTRL.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED4_ICTRL.Location = new System.Drawing.Point(0, 77);
            this.LED4_ICTRL.Name = "LED4_ICTRL";
            this.LED4_ICTRL.Size = new System.Drawing.Size(59, 12);
            this.LED4_ICTRL.TabIndex = 69;
            this.LED4_ICTRL.Text = "LED 4 ICTRL";
            // 
            // LED4_ICTRL_Value
            // 
            this.LED4_ICTRL_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED4_ICTRL_Value.Location = new System.Drawing.Point(81, 77);
            this.LED4_ICTRL_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.LED4_ICTRL_Value.Name = "LED4_ICTRL_Value";
            this.LED4_ICTRL_Value.Size = new System.Drawing.Size(38, 17);
            this.LED4_ICTRL_Value.TabIndex = 70;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Enabled = false;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(121, 101);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(26, 12);
            this.label8.TabIndex = 74;
            this.label8.Text = "0x0F";
            // 
            // LED5_ICTRL
            // 
            this.LED5_ICTRL.AutoSize = true;
            this.LED5_ICTRL.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED5_ICTRL.Location = new System.Drawing.Point(1, 96);
            this.LED5_ICTRL.Name = "LED5_ICTRL";
            this.LED5_ICTRL.Size = new System.Drawing.Size(59, 12);
            this.LED5_ICTRL.TabIndex = 72;
            this.LED5_ICTRL.Text = "LED 5 ICTRL";
            // 
            // LED5_ICTRL_Value
            // 
            this.LED5_ICTRL_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED5_ICTRL_Value.Location = new System.Drawing.Point(82, 96);
            this.LED5_ICTRL_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.LED5_ICTRL_Value.Name = "LED5_ICTRL_Value";
            this.LED5_ICTRL_Value.Size = new System.Drawing.Size(38, 17);
            this.LED5_ICTRL_Value.TabIndex = 73;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Enabled = false;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(121, 120);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(26, 12);
            this.label10.TabIndex = 77;
            this.label10.Text = "0x0F";
            // 
            // LED6_ICTRL
            // 
            this.LED6_ICTRL.AutoSize = true;
            this.LED6_ICTRL.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED6_ICTRL.Location = new System.Drawing.Point(1, 115);
            this.LED6_ICTRL.Name = "LED6_ICTRL";
            this.LED6_ICTRL.Size = new System.Drawing.Size(59, 12);
            this.LED6_ICTRL.TabIndex = 75;
            this.LED6_ICTRL.Text = "LED 6 ICTRL";
            // 
            // LED6_ICTRL_Value
            // 
            this.LED6_ICTRL_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED6_ICTRL_Value.Location = new System.Drawing.Point(82, 115);
            this.LED6_ICTRL_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.LED6_ICTRL_Value.Name = "LED6_ICTRL_Value";
            this.LED6_ICTRL_Value.Size = new System.Drawing.Size(38, 17);
            this.LED6_ICTRL_Value.TabIndex = 76;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Enabled = false;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(121, 139);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(26, 12);
            this.label12.TabIndex = 80;
            this.label12.Text = "0x0F";
            // 
            // LED7_ICTRL
            // 
            this.LED7_ICTRL.AutoSize = true;
            this.LED7_ICTRL.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED7_ICTRL.Location = new System.Drawing.Point(1, 134);
            this.LED7_ICTRL.Name = "LED7_ICTRL";
            this.LED7_ICTRL.Size = new System.Drawing.Size(59, 12);
            this.LED7_ICTRL.TabIndex = 78;
            this.LED7_ICTRL.Text = "LED 7 ICTRL";
            // 
            // LED7_ICTRL_Value
            // 
            this.LED7_ICTRL_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED7_ICTRL_Value.Location = new System.Drawing.Point(82, 134);
            this.LED7_ICTRL_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.LED7_ICTRL_Value.Name = "LED7_ICTRL_Value";
            this.LED7_ICTRL_Value.Size = new System.Drawing.Size(38, 17);
            this.LED7_ICTRL_Value.TabIndex = 79;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Enabled = false;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(121, 157);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(26, 12);
            this.label14.TabIndex = 83;
            this.label14.Text = "0x0F";
            // 
            // LED8_ICTRL
            // 
            this.LED8_ICTRL.AutoSize = true;
            this.LED8_ICTRL.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED8_ICTRL.Location = new System.Drawing.Point(1, 152);
            this.LED8_ICTRL.Name = "LED8_ICTRL";
            this.LED8_ICTRL.Size = new System.Drawing.Size(59, 12);
            this.LED8_ICTRL.TabIndex = 81;
            this.LED8_ICTRL.Text = "LED 8 ICTRL";
            // 
            // LED8_ICTRL_Value
            // 
            this.LED8_ICTRL_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED8_ICTRL_Value.Location = new System.Drawing.Point(82, 152);
            this.LED8_ICTRL_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.LED8_ICTRL_Value.Name = "LED8_ICTRL_Value";
            this.LED8_ICTRL_Value.Size = new System.Drawing.Size(38, 17);
            this.LED8_ICTRL_Value.TabIndex = 82;
            // 
            // LED_SUB4_Label
            // 
            this.LED_SUB4_Label.AutoSize = true;
            this.LED_SUB4_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED_SUB4_Label.Location = new System.Drawing.Point(152, 79);
            this.LED_SUB4_Label.Name = "LED_SUB4_Label";
            this.LED_SUB4_Label.Size = new System.Drawing.Size(49, 12);
            this.LED_SUB4_Label.TabIndex = 84;
            this.LED_SUB4_Label.Text = "LED SUB4";
            // 
            // LED_SUB4_Value
            // 
            this.LED_SUB4_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED_SUB4_Value.Location = new System.Drawing.Point(235, 77);
            this.LED_SUB4_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.LED_SUB4_Value.Name = "LED_SUB4_Value";
            this.LED_SUB4_Value.Size = new System.Drawing.Size(38, 17);
            this.LED_SUB4_Value.TabIndex = 85;
            // 
            // LED_SUB5_Label
            // 
            this.LED_SUB5_Label.AutoSize = true;
            this.LED_SUB5_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED_SUB5_Label.Location = new System.Drawing.Point(152, 98);
            this.LED_SUB5_Label.Name = "LED_SUB5_Label";
            this.LED_SUB5_Label.Size = new System.Drawing.Size(49, 12);
            this.LED_SUB5_Label.TabIndex = 86;
            this.LED_SUB5_Label.Text = "LED SUB5";
            // 
            // LED_SUB5_Value
            // 
            this.LED_SUB5_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED_SUB5_Value.Location = new System.Drawing.Point(235, 96);
            this.LED_SUB5_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.LED_SUB5_Value.Name = "LED_SUB5_Value";
            this.LED_SUB5_Value.Size = new System.Drawing.Size(38, 17);
            this.LED_SUB5_Value.TabIndex = 87;
            // 
            // LED_SUB6_Label
            // 
            this.LED_SUB6_Label.AutoSize = true;
            this.LED_SUB6_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED_SUB6_Label.Location = new System.Drawing.Point(152, 117);
            this.LED_SUB6_Label.Name = "LED_SUB6_Label";
            this.LED_SUB6_Label.Size = new System.Drawing.Size(49, 12);
            this.LED_SUB6_Label.TabIndex = 88;
            this.LED_SUB6_Label.Text = "LED SUB6";
            // 
            // LED_SUB6_Value
            // 
            this.LED_SUB6_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED_SUB6_Value.Location = new System.Drawing.Point(235, 115);
            this.LED_SUB6_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.LED_SUB6_Value.Name = "LED_SUB6_Value";
            this.LED_SUB6_Value.Size = new System.Drawing.Size(38, 17);
            this.LED_SUB6_Value.TabIndex = 89;
            // 
            // LED_SUB7_Label
            // 
            this.LED_SUB7_Label.AutoSize = true;
            this.LED_SUB7_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED_SUB7_Label.Location = new System.Drawing.Point(152, 136);
            this.LED_SUB7_Label.Name = "LED_SUB7_Label";
            this.LED_SUB7_Label.Size = new System.Drawing.Size(49, 12);
            this.LED_SUB7_Label.TabIndex = 90;
            this.LED_SUB7_Label.Text = "LED SUB7";
            // 
            // LED_SUB7_Value
            // 
            this.LED_SUB7_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED_SUB7_Value.Location = new System.Drawing.Point(235, 134);
            this.LED_SUB7_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.LED_SUB7_Value.Name = "LED_SUB7_Value";
            this.LED_SUB7_Value.Size = new System.Drawing.Size(38, 17);
            this.LED_SUB7_Value.TabIndex = 91;
            // 
            // LED_SUB8_Label
            // 
            this.LED_SUB8_Label.AutoSize = true;
            this.LED_SUB8_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED_SUB8_Label.Location = new System.Drawing.Point(152, 155);
            this.LED_SUB8_Label.Name = "LED_SUB8_Label";
            this.LED_SUB8_Label.Size = new System.Drawing.Size(49, 12);
            this.LED_SUB8_Label.TabIndex = 92;
            this.LED_SUB8_Label.Text = "LED SUB8";
            // 
            // LED_SUB8_Value
            // 
            this.LED_SUB8_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.LED_SUB8_Value.Location = new System.Drawing.Point(235, 153);
            this.LED_SUB8_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.LED_SUB8_Value.Name = "LED_SUB8_Value";
            this.LED_SUB8_Value.Size = new System.Drawing.Size(38, 17);
            this.LED_SUB8_Value.TabIndex = 93;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Enabled = false;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(274, 25);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(26, 12);
            this.label7.TabIndex = 94;
            this.label7.Text = "0x0F";
            // 
            // PPG1_PDSEL1
            // 
            this.PPG1_PDSEL1.AutoSize = true;
            this.PPG1_PDSEL1.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG1_PDSEL1.Location = new System.Drawing.Point(435, 23);
            this.PPG1_PDSEL1.Name = "PPG1_PDSEL1";
            this.PPG1_PDSEL1.Size = new System.Drawing.Size(25, 12);
            this.PPG1_PDSEL1.TabIndex = 42;
            this.PPG1_PDSEL1.Text = "0x04";
            // 
            // PPG1_PDSEL1_Lablel
            // 
            this.PPG1_PDSEL1_Lablel.AutoSize = true;
            this.PPG1_PDSEL1_Lablel.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG1_PDSEL1_Lablel.Location = new System.Drawing.Point(312, 23);
            this.PPG1_PDSEL1_Lablel.Name = "PPG1_PDSEL1_Lablel";
            this.PPG1_PDSEL1_Lablel.Size = new System.Drawing.Size(66, 12);
            this.PPG1_PDSEL1_Lablel.TabIndex = 40;
            this.PPG1_PDSEL1_Lablel.Text = "PPG1 PDSEL1";
            // 
            // PPG1_PDSEL1_Value
            // 
            this.PPG1_PDSEL1_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG1_PDSEL1_Value.Location = new System.Drawing.Point(396, 21);
            this.PPG1_PDSEL1_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.PPG1_PDSEL1_Value.Name = "PPG1_PDSEL1_Value";
            this.PPG1_PDSEL1_Value.Size = new System.Drawing.Size(38, 17);
            this.PPG1_PDSEL1_Value.TabIndex = 41;
            this.PPG1_PDSEL1_Value.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            // 
            // PPG1_PDSEL2
            // 
            this.PPG1_PDSEL2.AutoSize = true;
            this.PPG1_PDSEL2.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG1_PDSEL2.Location = new System.Drawing.Point(435, 42);
            this.PPG1_PDSEL2.Name = "PPG1_PDSEL2";
            this.PPG1_PDSEL2.Size = new System.Drawing.Size(25, 12);
            this.PPG1_PDSEL2.TabIndex = 97;
            this.PPG1_PDSEL2.Text = "0x04";
            // 
            // PPG1_PDSEL2_Lablel
            // 
            this.PPG1_PDSEL2_Lablel.AutoSize = true;
            this.PPG1_PDSEL2_Lablel.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG1_PDSEL2_Lablel.Location = new System.Drawing.Point(312, 42);
            this.PPG1_PDSEL2_Lablel.Name = "PPG1_PDSEL2_Lablel";
            this.PPG1_PDSEL2_Lablel.Size = new System.Drawing.Size(66, 12);
            this.PPG1_PDSEL2_Lablel.TabIndex = 95;
            this.PPG1_PDSEL2_Lablel.Text = "PPG1 PDSEL2";
            // 
            // PPG1_PDSEL2_Value
            // 
            this.PPG1_PDSEL2_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG1_PDSEL2_Value.Location = new System.Drawing.Point(396, 40);
            this.PPG1_PDSEL2_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.PPG1_PDSEL2_Value.Name = "PPG1_PDSEL2_Value";
            this.PPG1_PDSEL2_Value.Size = new System.Drawing.Size(38, 17);
            this.PPG1_PDSEL2_Value.TabIndex = 96;
            // 
            // PPG1_PDSEL3
            // 
            this.PPG1_PDSEL3.AutoSize = true;
            this.PPG1_PDSEL3.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG1_PDSEL3.Location = new System.Drawing.Point(435, 60);
            this.PPG1_PDSEL3.Name = "PPG1_PDSEL3";
            this.PPG1_PDSEL3.Size = new System.Drawing.Size(25, 12);
            this.PPG1_PDSEL3.TabIndex = 100;
            this.PPG1_PDSEL3.Text = "0x04";
            // 
            // PPG1_PDSEL3_Lablel
            // 
            this.PPG1_PDSEL3_Lablel.AutoSize = true;
            this.PPG1_PDSEL3_Lablel.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG1_PDSEL3_Lablel.Location = new System.Drawing.Point(312, 60);
            this.PPG1_PDSEL3_Lablel.Name = "PPG1_PDSEL3_Lablel";
            this.PPG1_PDSEL3_Lablel.Size = new System.Drawing.Size(66, 12);
            this.PPG1_PDSEL3_Lablel.TabIndex = 98;
            this.PPG1_PDSEL3_Lablel.Text = "PPG1 PDSEL3";
            // 
            // PPG1_PDSEL3_Value
            // 
            this.PPG1_PDSEL3_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG1_PDSEL3_Value.Location = new System.Drawing.Point(396, 58);
            this.PPG1_PDSEL3_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.PPG1_PDSEL3_Value.Name = "PPG1_PDSEL3_Value";
            this.PPG1_PDSEL3_Value.Size = new System.Drawing.Size(38, 17);
            this.PPG1_PDSEL3_Value.TabIndex = 99;
            // 
            // PPG1_PDSEL4
            // 
            this.PPG1_PDSEL4.AutoSize = true;
            this.PPG1_PDSEL4.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG1_PDSEL4.Location = new System.Drawing.Point(435, 79);
            this.PPG1_PDSEL4.Name = "PPG1_PDSEL4";
            this.PPG1_PDSEL4.Size = new System.Drawing.Size(25, 12);
            this.PPG1_PDSEL4.TabIndex = 103;
            this.PPG1_PDSEL4.Text = "0x04";
            // 
            // PPG1_PDSEL4_Lablel
            // 
            this.PPG1_PDSEL4_Lablel.AutoSize = true;
            this.PPG1_PDSEL4_Lablel.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG1_PDSEL4_Lablel.Location = new System.Drawing.Point(312, 79);
            this.PPG1_PDSEL4_Lablel.Name = "PPG1_PDSEL4_Lablel";
            this.PPG1_PDSEL4_Lablel.Size = new System.Drawing.Size(66, 12);
            this.PPG1_PDSEL4_Lablel.TabIndex = 101;
            this.PPG1_PDSEL4_Lablel.Text = "PPG1 PDSEL4";
            // 
            // PPG1_PDSEL4_Value
            // 
            this.PPG1_PDSEL4_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG1_PDSEL4_Value.Location = new System.Drawing.Point(396, 77);
            this.PPG1_PDSEL4_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.PPG1_PDSEL4_Value.Name = "PPG1_PDSEL4_Value";
            this.PPG1_PDSEL4_Value.Size = new System.Drawing.Size(38, 17);
            this.PPG1_PDSEL4_Value.TabIndex = 102;
            // 
            // PPG1_PDSEL5
            // 
            this.PPG1_PDSEL5.AutoSize = true;
            this.PPG1_PDSEL5.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG1_PDSEL5.Location = new System.Drawing.Point(435, 98);
            this.PPG1_PDSEL5.Name = "PPG1_PDSEL5";
            this.PPG1_PDSEL5.Size = new System.Drawing.Size(25, 12);
            this.PPG1_PDSEL5.TabIndex = 100;
            this.PPG1_PDSEL5.Text = "0x04";
            // 
            // PPG1_PDSEL5_Lablel
            // 
            this.PPG1_PDSEL5_Lablel.AutoSize = true;
            this.PPG1_PDSEL5_Lablel.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG1_PDSEL5_Lablel.Location = new System.Drawing.Point(312, 98);
            this.PPG1_PDSEL5_Lablel.Name = "PPG1_PDSEL5_Lablel";
            this.PPG1_PDSEL5_Lablel.Size = new System.Drawing.Size(66, 12);
            this.PPG1_PDSEL5_Lablel.TabIndex = 98;
            this.PPG1_PDSEL5_Lablel.Text = "PPG1 PDSEL5";
            // 
            // PPG1_PDSEL5_Value
            // 
            this.PPG1_PDSEL5_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG1_PDSEL5_Value.Location = new System.Drawing.Point(396, 96);
            this.PPG1_PDSEL5_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.PPG1_PDSEL5_Value.Name = "PPG1_PDSEL5_Value";
            this.PPG1_PDSEL5_Value.Size = new System.Drawing.Size(38, 17);
            this.PPG1_PDSEL5_Value.TabIndex = 99;
            // 
            // PPG1_PDSEL6
            // 
            this.PPG1_PDSEL6.AutoSize = true;
            this.PPG1_PDSEL6.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG1_PDSEL6.Location = new System.Drawing.Point(435, 117);
            this.PPG1_PDSEL6.Name = "PPG1_PDSEL6";
            this.PPG1_PDSEL6.Size = new System.Drawing.Size(25, 12);
            this.PPG1_PDSEL6.TabIndex = 106;
            this.PPG1_PDSEL6.Text = "0x04";
            // 
            // PPG1_PDSEL6_Lablel
            // 
            this.PPG1_PDSEL6_Lablel.AutoSize = true;
            this.PPG1_PDSEL6_Lablel.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG1_PDSEL6_Lablel.Location = new System.Drawing.Point(312, 117);
            this.PPG1_PDSEL6_Lablel.Name = "PPG1_PDSEL6_Lablel";
            this.PPG1_PDSEL6_Lablel.Size = new System.Drawing.Size(66, 12);
            this.PPG1_PDSEL6_Lablel.TabIndex = 104;
            this.PPG1_PDSEL6_Lablel.Text = "PPG1 PDSEL6";
            // 
            // PPG1_PDSEL6_Value
            // 
            this.PPG1_PDSEL6_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG1_PDSEL6_Value.Location = new System.Drawing.Point(396, 115);
            this.PPG1_PDSEL6_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.PPG1_PDSEL6_Value.Name = "PPG1_PDSEL6_Value";
            this.PPG1_PDSEL6_Value.Size = new System.Drawing.Size(38, 17);
            this.PPG1_PDSEL6_Value.TabIndex = 105;
            // 
            // PPG1_PDSEL7
            // 
            this.PPG1_PDSEL7.AutoSize = true;
            this.PPG1_PDSEL7.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG1_PDSEL7.Location = new System.Drawing.Point(435, 136);
            this.PPG1_PDSEL7.Name = "PPG1_PDSEL7";
            this.PPG1_PDSEL7.Size = new System.Drawing.Size(25, 12);
            this.PPG1_PDSEL7.TabIndex = 109;
            this.PPG1_PDSEL7.Text = "0x04";
            // 
            // PPG1_PDSEL7_Lablel
            // 
            this.PPG1_PDSEL7_Lablel.AutoSize = true;
            this.PPG1_PDSEL7_Lablel.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG1_PDSEL7_Lablel.Location = new System.Drawing.Point(312, 136);
            this.PPG1_PDSEL7_Lablel.Name = "PPG1_PDSEL7_Lablel";
            this.PPG1_PDSEL7_Lablel.Size = new System.Drawing.Size(66, 12);
            this.PPG1_PDSEL7_Lablel.TabIndex = 107;
            this.PPG1_PDSEL7_Lablel.Text = "PPG1 PDSEL7";
            // 
            // PPG1_PDSEL7_Value
            // 
            this.PPG1_PDSEL7_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG1_PDSEL7_Value.Location = new System.Drawing.Point(396, 134);
            this.PPG1_PDSEL7_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.PPG1_PDSEL7_Value.Name = "PPG1_PDSEL7_Value";
            this.PPG1_PDSEL7_Value.Size = new System.Drawing.Size(38, 17);
            this.PPG1_PDSEL7_Value.TabIndex = 108;
            // 
            // PPG1_PDSEL8
            // 
            this.PPG1_PDSEL8.AutoSize = true;
            this.PPG1_PDSEL8.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG1_PDSEL8.Location = new System.Drawing.Point(435, 155);
            this.PPG1_PDSEL8.Name = "PPG1_PDSEL8";
            this.PPG1_PDSEL8.Size = new System.Drawing.Size(25, 12);
            this.PPG1_PDSEL8.TabIndex = 112;
            this.PPG1_PDSEL8.Text = "0x04";
            // 
            // PPG1_PDSEL8_Lablel
            // 
            this.PPG1_PDSEL8_Lablel.AutoSize = true;
            this.PPG1_PDSEL8_Lablel.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG1_PDSEL8_Lablel.Location = new System.Drawing.Point(312, 155);
            this.PPG1_PDSEL8_Lablel.Name = "PPG1_PDSEL8_Lablel";
            this.PPG1_PDSEL8_Lablel.Size = new System.Drawing.Size(66, 12);
            this.PPG1_PDSEL8_Lablel.TabIndex = 110;
            this.PPG1_PDSEL8_Lablel.Text = "PPG1 PDSEL8";
            // 
            // PPG1_PDSEL8_Value
            // 
            this.PPG1_PDSEL8_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG1_PDSEL8_Value.Location = new System.Drawing.Point(396, 153);
            this.PPG1_PDSEL8_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.PPG1_PDSEL8_Value.Name = "PPG1_PDSEL8_Value";
            this.PPG1_PDSEL8_Value.Size = new System.Drawing.Size(38, 17);
            this.PPG1_PDSEL8_Value.TabIndex = 111;
            // 
            // PPG2_PDSEL8
            // 
            this.PPG2_PDSEL8.AutoSize = true;
            this.PPG2_PDSEL8.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG2_PDSEL8.Location = new System.Drawing.Point(595, 155);
            this.PPG2_PDSEL8.Name = "PPG2_PDSEL8";
            this.PPG2_PDSEL8.Size = new System.Drawing.Size(25, 12);
            this.PPG2_PDSEL8.TabIndex = 136;
            this.PPG2_PDSEL8.Text = "0x04";
            // 
            // PPG2_PDSEL8_Lablel
            // 
            this.PPG2_PDSEL8_Lablel.AutoSize = true;
            this.PPG2_PDSEL8_Lablel.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG2_PDSEL8_Lablel.Location = new System.Drawing.Point(472, 155);
            this.PPG2_PDSEL8_Lablel.Name = "PPG2_PDSEL8_Lablel";
            this.PPG2_PDSEL8_Lablel.Size = new System.Drawing.Size(66, 12);
            this.PPG2_PDSEL8_Lablel.TabIndex = 134;
            this.PPG2_PDSEL8_Lablel.Text = "PPG2 PDSEL8";
            // 
            // PPG2_PDSEL8_Value
            // 
            this.PPG2_PDSEL8_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG2_PDSEL8_Value.Location = new System.Drawing.Point(556, 153);
            this.PPG2_PDSEL8_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.PPG2_PDSEL8_Value.Name = "PPG2_PDSEL8_Value";
            this.PPG2_PDSEL8_Value.Size = new System.Drawing.Size(38, 17);
            this.PPG2_PDSEL8_Value.TabIndex = 135;
            // 
            // PPG2_PDSEL7
            // 
            this.PPG2_PDSEL7.AutoSize = true;
            this.PPG2_PDSEL7.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG2_PDSEL7.Location = new System.Drawing.Point(595, 136);
            this.PPG2_PDSEL7.Name = "PPG2_PDSEL7";
            this.PPG2_PDSEL7.Size = new System.Drawing.Size(25, 12);
            this.PPG2_PDSEL7.TabIndex = 133;
            this.PPG2_PDSEL7.Text = "0x04";
            // 
            // PPG2_PDSEL7_Lablel
            // 
            this.PPG2_PDSEL7_Lablel.AutoSize = true;
            this.PPG2_PDSEL7_Lablel.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG2_PDSEL7_Lablel.Location = new System.Drawing.Point(472, 136);
            this.PPG2_PDSEL7_Lablel.Name = "PPG2_PDSEL7_Lablel";
            this.PPG2_PDSEL7_Lablel.Size = new System.Drawing.Size(66, 12);
            this.PPG2_PDSEL7_Lablel.TabIndex = 131;
            this.PPG2_PDSEL7_Lablel.Text = "PPG2 PDSEL7";
            // 
            // PPG2_PDSEL7_Value
            // 
            this.PPG2_PDSEL7_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG2_PDSEL7_Value.Location = new System.Drawing.Point(556, 134);
            this.PPG2_PDSEL7_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.PPG2_PDSEL7_Value.Name = "PPG2_PDSEL7_Value";
            this.PPG2_PDSEL7_Value.Size = new System.Drawing.Size(38, 17);
            this.PPG2_PDSEL7_Value.TabIndex = 132;
            // 
            // PPG2_PDSEL6
            // 
            this.PPG2_PDSEL6.AutoSize = true;
            this.PPG2_PDSEL6.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG2_PDSEL6.Location = new System.Drawing.Point(595, 117);
            this.PPG2_PDSEL6.Name = "PPG2_PDSEL6";
            this.PPG2_PDSEL6.Size = new System.Drawing.Size(25, 12);
            this.PPG2_PDSEL6.TabIndex = 130;
            this.PPG2_PDSEL6.Text = "0x04";
            // 
            // PPG2_PDSEL6_Lablel
            // 
            this.PPG2_PDSEL6_Lablel.AutoSize = true;
            this.PPG2_PDSEL6_Lablel.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG2_PDSEL6_Lablel.Location = new System.Drawing.Point(472, 117);
            this.PPG2_PDSEL6_Lablel.Name = "PPG2_PDSEL6_Lablel";
            this.PPG2_PDSEL6_Lablel.Size = new System.Drawing.Size(66, 12);
            this.PPG2_PDSEL6_Lablel.TabIndex = 128;
            this.PPG2_PDSEL6_Lablel.Text = "PPG2 PDSEL6";
            // 
            // PPG2_PDSEL6_Value
            // 
            this.PPG2_PDSEL6_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG2_PDSEL6_Value.Location = new System.Drawing.Point(556, 115);
            this.PPG2_PDSEL6_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.PPG2_PDSEL6_Value.Name = "PPG2_PDSEL6_Value";
            this.PPG2_PDSEL6_Value.Size = new System.Drawing.Size(38, 17);
            this.PPG2_PDSEL6_Value.TabIndex = 129;
            // 
            // PPG2_PDSEL5
            // 
            this.PPG2_PDSEL5.AutoSize = true;
            this.PPG2_PDSEL5.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG2_PDSEL5.Location = new System.Drawing.Point(595, 98);
            this.PPG2_PDSEL5.Name = "PPG2_PDSEL5";
            this.PPG2_PDSEL5.Size = new System.Drawing.Size(25, 12);
            this.PPG2_PDSEL5.TabIndex = 123;
            this.PPG2_PDSEL5.Text = "0x04";
            // 
            // PPG2_PDSEL4
            // 
            this.PPG2_PDSEL4.AutoSize = true;
            this.PPG2_PDSEL4.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG2_PDSEL4.Location = new System.Drawing.Point(595, 79);
            this.PPG2_PDSEL4.Name = "PPG2_PDSEL4";
            this.PPG2_PDSEL4.Size = new System.Drawing.Size(25, 12);
            this.PPG2_PDSEL4.TabIndex = 127;
            this.PPG2_PDSEL4.Text = "0x04";
            // 
            // PPG2_PDSEL5_Lablel
            // 
            this.PPG2_PDSEL5_Lablel.AutoSize = true;
            this.PPG2_PDSEL5_Lablel.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG2_PDSEL5_Lablel.Location = new System.Drawing.Point(472, 98);
            this.PPG2_PDSEL5_Lablel.Name = "PPG2_PDSEL5_Lablel";
            this.PPG2_PDSEL5_Lablel.Size = new System.Drawing.Size(66, 12);
            this.PPG2_PDSEL5_Lablel.TabIndex = 120;
            this.PPG2_PDSEL5_Lablel.Text = "PPG2 PDSEL5";
            // 
            // PPG2_PDSEL4_Lablel
            // 
            this.PPG2_PDSEL4_Lablel.AutoSize = true;
            this.PPG2_PDSEL4_Lablel.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG2_PDSEL4_Lablel.Location = new System.Drawing.Point(472, 79);
            this.PPG2_PDSEL4_Lablel.Name = "PPG2_PDSEL4_Lablel";
            this.PPG2_PDSEL4_Lablel.Size = new System.Drawing.Size(66, 12);
            this.PPG2_PDSEL4_Lablel.TabIndex = 125;
            this.PPG2_PDSEL4_Lablel.Text = "PPG2 PDSEL4";
            // 
            // PPG2_PDSEL5_Value
            // 
            this.PPG2_PDSEL5_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG2_PDSEL5_Value.Location = new System.Drawing.Point(556, 96);
            this.PPG2_PDSEL5_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.PPG2_PDSEL5_Value.Name = "PPG2_PDSEL5_Value";
            this.PPG2_PDSEL5_Value.Size = new System.Drawing.Size(38, 17);
            this.PPG2_PDSEL5_Value.TabIndex = 121;
            // 
            // PPG2_PDSEL4_Value
            // 
            this.PPG2_PDSEL4_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG2_PDSEL4_Value.Location = new System.Drawing.Point(556, 77);
            this.PPG2_PDSEL4_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.PPG2_PDSEL4_Value.Name = "PPG2_PDSEL4_Value";
            this.PPG2_PDSEL4_Value.Size = new System.Drawing.Size(38, 17);
            this.PPG2_PDSEL4_Value.TabIndex = 126;
            // 
            // PPG2_PDSEL3
            // 
            this.PPG2_PDSEL3.AutoSize = true;
            this.PPG2_PDSEL3.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG2_PDSEL3.Location = new System.Drawing.Point(595, 60);
            this.PPG2_PDSEL3.Name = "PPG2_PDSEL3";
            this.PPG2_PDSEL3.Size = new System.Drawing.Size(25, 12);
            this.PPG2_PDSEL3.TabIndex = 124;
            this.PPG2_PDSEL3.Text = "0x04";
            // 
            // PPG2_PDSEL2
            // 
            this.PPG2_PDSEL2.AutoSize = true;
            this.PPG2_PDSEL2.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG2_PDSEL2.Location = new System.Drawing.Point(595, 42);
            this.PPG2_PDSEL2.Name = "PPG2_PDSEL2";
            this.PPG2_PDSEL2.Size = new System.Drawing.Size(25, 12);
            this.PPG2_PDSEL2.TabIndex = 118;
            this.PPG2_PDSEL2.Text = "0x04";
            // 
            // PPG2_PDSEL3_Lablel
            // 
            this.PPG2_PDSEL3_Lablel.AutoSize = true;
            this.PPG2_PDSEL3_Lablel.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG2_PDSEL3_Lablel.Location = new System.Drawing.Point(472, 60);
            this.PPG2_PDSEL3_Lablel.Name = "PPG2_PDSEL3_Lablel";
            this.PPG2_PDSEL3_Lablel.Size = new System.Drawing.Size(66, 12);
            this.PPG2_PDSEL3_Lablel.TabIndex = 119;
            this.PPG2_PDSEL3_Lablel.Text = "PPG2 PDSEL3";
            // 
            // PPG2_PDSEL2_Lablel
            // 
            this.PPG2_PDSEL2_Lablel.AutoSize = true;
            this.PPG2_PDSEL2_Lablel.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG2_PDSEL2_Lablel.Location = new System.Drawing.Point(472, 42);
            this.PPG2_PDSEL2_Lablel.Name = "PPG2_PDSEL2_Lablel";
            this.PPG2_PDSEL2_Lablel.Size = new System.Drawing.Size(66, 12);
            this.PPG2_PDSEL2_Lablel.TabIndex = 116;
            this.PPG2_PDSEL2_Lablel.Text = "PPG2 PDSEL2";
            // 
            // PPG2_PDSEL3_Value
            // 
            this.PPG2_PDSEL3_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG2_PDSEL3_Value.Location = new System.Drawing.Point(556, 58);
            this.PPG2_PDSEL3_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.PPG2_PDSEL3_Value.Name = "PPG2_PDSEL3_Value";
            this.PPG2_PDSEL3_Value.Size = new System.Drawing.Size(38, 17);
            this.PPG2_PDSEL3_Value.TabIndex = 122;
            // 
            // PPG2_PDSEL2_Value
            // 
            this.PPG2_PDSEL2_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG2_PDSEL2_Value.Location = new System.Drawing.Point(556, 40);
            this.PPG2_PDSEL2_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.PPG2_PDSEL2_Value.Name = "PPG2_PDSEL2_Value";
            this.PPG2_PDSEL2_Value.Size = new System.Drawing.Size(38, 17);
            this.PPG2_PDSEL2_Value.TabIndex = 117;
            // 
            // PPG2_PDSEL1
            // 
            this.PPG2_PDSEL1.AutoSize = true;
            this.PPG2_PDSEL1.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG2_PDSEL1.Location = new System.Drawing.Point(595, 23);
            this.PPG2_PDSEL1.Name = "PPG2_PDSEL1";
            this.PPG2_PDSEL1.Size = new System.Drawing.Size(25, 12);
            this.PPG2_PDSEL1.TabIndex = 115;
            this.PPG2_PDSEL1.Text = "0x04";
            // 
            // PPG2_PDSEL1_Lablel
            // 
            this.PPG2_PDSEL1_Lablel.AutoSize = true;
            this.PPG2_PDSEL1_Lablel.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG2_PDSEL1_Lablel.Location = new System.Drawing.Point(472, 23);
            this.PPG2_PDSEL1_Lablel.Name = "PPG2_PDSEL1_Lablel";
            this.PPG2_PDSEL1_Lablel.Size = new System.Drawing.Size(66, 12);
            this.PPG2_PDSEL1_Lablel.TabIndex = 113;
            this.PPG2_PDSEL1_Lablel.Text = "PPG2 PDSEL1";
            // 
            // PPG2_PDSEL1_Value
            // 
            this.PPG2_PDSEL1_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PPG2_PDSEL1_Value.Location = new System.Drawing.Point(556, 21);
            this.PPG2_PDSEL1_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.PPG2_PDSEL1_Value.Name = "PPG2_PDSEL1_Value";
            this.PPG2_PDSEL1_Value.Size = new System.Drawing.Size(38, 17);
            this.PPG2_PDSEL1_Value.TabIndex = 114;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(757, 23);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(25, 12);
            this.label9.TabIndex = 139;
            this.label9.Text = "0x04";
            // 
            // PDSEL_CFG_Label
            // 
            this.PDSEL_CFG_Label.AutoSize = true;
            this.PDSEL_CFG_Label.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PDSEL_CFG_Label.Location = new System.Drawing.Point(634, 23);
            this.PDSEL_CFG_Label.Name = "PDSEL_CFG_Label";
            this.PDSEL_CFG_Label.Size = new System.Drawing.Size(57, 12);
            this.PDSEL_CFG_Label.TabIndex = 137;
            this.PDSEL_CFG_Label.Text = "PDSEL CFG";
            // 
            // PDSEL_CFG_Value
            // 
            this.PDSEL_CFG_Value.Font = new System.Drawing.Font("Microsoft Sans Serif", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PDSEL_CFG_Value.Location = new System.Drawing.Point(718, 21);
            this.PDSEL_CFG_Value.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.PDSEL_CFG_Value.Name = "PDSEL_CFG_Value";
            this.PDSEL_CFG_Value.Size = new System.Drawing.Size(38, 17);
            this.PDSEL_CFG_Value.TabIndex = 138;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1191, 727);
            this.Controls.Add(this.MoveR_Devices_Only);
            this.Controls.Add(this.BLE_Waiting_box);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.ServicesListview);
            this.Controls.Add(this.BLEList);
            this.Controls.Add(this.BLEConnect);
            this.Controls.Add(this.BLEScan);
            this.Controls.Add(this.Time);
            this.Controls.Add(this.TEMP_SR);
            this.Controls.Add(this.PPG_SR);
            this.Controls.Add(this.GSR_SR);
            this.Controls.Add(this.ACC_SR);
            this.Controls.Add(this.Message);
            this.Controls.Add(this.Plotter);
            this.Controls.Add(this.Wired);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "Form1";
            this.Text = "MoveR";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Wired.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.Offline_Plots.ResumeLayout(false);
            this.Explorer.ResumeLayout(false);
            this.Toolbox.ResumeLayout(false);
            this.Toolbox.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.tabPage3.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.PPG_REgisters.ResumeLayout(false);
            this.PPG_REgisters.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.LED_SUB3_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.LED_SUB2_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.LED_SUB1_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG_CFG_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG_SINC_CFGB_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG_SINC_CFGA_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPGMOD1_CFG3_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPGMOD1_CFG2_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPGMOD1_CFG1_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG_FREQ_H_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG_FREQ_L_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.LED1_ICTRL_Value)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.Power.ResumeLayout(false);
            this.Power.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.IF_CFG_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CLK_ISO_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PWR_CFG_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.CLK_CFG_Value)).EndInit();
            this.Plotter.ResumeLayout(false);
            this.Plotter.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.MA_Value)).EndInit();
            this.Wearable_Values.ResumeLayout(false);
            this.Wearable_Values.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.BLE_Waiting_box)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bindingSource1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.LED2_ICTRL_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.LED3_ICTRL_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG1_SUB_EN_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG2_SUB_EN_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.LED4_ICTRL_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.LED5_ICTRL_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.LED6_ICTRL_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.LED7_ICTRL_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.LED8_ICTRL_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.LED_SUB4_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.LED_SUB5_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.LED_SUB6_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.LED_SUB7_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.LED_SUB8_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG1_PDSEL1_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG1_PDSEL2_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG1_PDSEL3_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG1_PDSEL4_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG1_PDSEL5_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG1_PDSEL6_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG1_PDSEL7_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG1_PDSEL8_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG2_PDSEL8_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG2_PDSEL7_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG2_PDSEL6_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG2_PDSEL5_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG2_PDSEL4_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG2_PDSEL3_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG2_PDSEL2_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PPG2_PDSEL1_Value)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.PDSEL_CFG_Value)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TabControl Wired;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.GroupBox Toolbox;
        private System.Windows.Forms.Button Connect;
        private System.Windows.Forms.Button Stop_Rec;
        private System.Windows.Forms.Button Start_Rec;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button Reset_But;
        private System.Windows.Forms.CheckBox BioZ_CHECKBOX;
        private System.Windows.Forms.CheckBox ECG_CHECKBOX;
        private System.Windows.Forms.CheckBox Temp_CHECKBOX;
        private System.Windows.Forms.CheckBox ACC_CHECKBOX;
        private System.Windows.Forms.CheckBox PPG_CHECKBOX;
        private System.Windows.Forms.CheckBox GSR_CHECKBOX;
        private System.Windows.Forms.CheckBox ALL_CHECKBOX;
        private System.IO.Ports.SerialPort serialPort1;
        private System.Windows.Forms.ComboBox Ports;
        private System.Windows.Forms.GroupBox Plotter;
        private System.Windows.Forms.Button Autoscale_But;
        private System.Windows.Forms.Button Plot_Reset;
        private System.Windows.Forms.Button Interpolation_But;
        private System.Windows.Forms.Button Print_EN;
        private System.Windows.Forms.GroupBox Offline_Plots;
        private System.Windows.Forms.DateTimePicker dateTimePicker2;
        private System.Windows.Forms.Button Offline_Plot_But;
        private System.Windows.Forms.Panel Plots_off;
        private System.Windows.Forms.Button Record_But;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem settingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem communicationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem BLE_Analayser_Button;
        private System.Windows.Forms.ToolStripMenuItem firmwareToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem updateToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem helpToolStripMenuItem;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.Button Sync;
        private System.Windows.Forms.Button FLASH_CLEAR;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.BindingSource bindingSource1;
        private System.Windows.Forms.GroupBox Explorer;
        private System.Windows.Forms.ListView Explorer_View;
        private System.Windows.Forms.CheckBox ACT_CHECKBOX;
        private System.Windows.Forms.CheckBox LOC_CHECKBOX;
        private System.Windows.Forms.Button Stop;
        private System.Windows.Forms.GroupBox Wearable_Values;
        private System.Windows.Forms.Label Temp_Value;
        private System.Windows.Forms.Panel Plot_Panel_PPG;
        private System.Windows.Forms.ToolStripMenuItem analyserToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem bLEConnectivityToolStripMenuItem;
        private System.Windows.Forms.Label Message;
        private System.Windows.Forms.Label ACC_SR;
        private System.Windows.Forms.Label GSR_SR;
        private System.Windows.Forms.Label PPG_SR;
        private System.Windows.Forms.Label TEMP_SR;
        private System.Windows.Forms.Panel Plot_Panel_GSR;
        private System.Windows.Forms.Panel Plot_Panel_ACC;
        private System.Windows.Forms.Label Activity_Value;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.Label Step_Value;
        private System.Windows.Forms.PictureBox pictureBox4;
        private System.Windows.Forms.Label BATT_CUR;
        private System.Windows.Forms.Label BATT_LVL;
        private System.Windows.Forms.Label BATT_VLT;
        private Label Time;
        private Label HR_Value;
        private Button Reset_Pedometer;
        private Button Start;
        private Button Off_Rec;
        private Button Location_Req;
        private ProgressBar Dwnld_Prgrss;
        private ComboBox Device_Model;
        private ToolStripDropDown toolStripDropDown1;
        private PictureBox pictureBox2;
        private PictureBox pictureBox5;
        private PictureBox pictureBox6;
        private Label HR_Label;
        private Label Pedo_Label;
        private Label Activity_Label;
        private Label Temp_Label;
        private Label Batt_Label;
        private Label GSR_Label;
        private Label PPG_Label;
        private Label IMU_Label;
        private CheckBox MoveR_Devices_Only;
        private PictureBox BLE_Waiting_box;
        private Label label2;
        private Label label1;
        private ListView ServicesListview;
        private ListView BLEList;
        private Button BLEConnect;
        private Button BLEScan;
        private Button AUC_But;
        private Button Marker_But;
        private Button Smooting_But;
        private Button Dot_But;
        private NumericUpDown MA_Value;
        private ToolStripMenuItem consoleToolStripMenuItem;
        private ToolStripMenuItem devicesManagerToolStripMenuItem;
        private ToolStripMenuItem moveRLiteToolStripMenuItem;
        private ToolStripMenuItem moveRToolStripMenuItem;
        private ToolStripMenuItem moveRProToolStripMenuItem;
        private ToolStripMenuItem manifestToolStripMenuItem;
        private Panel panel2;
        private Button Upload_Settings;
        private Button Add_Filter;
        private TabPage tabPage3;
        private Panel panel1;
        private Button REG_APPLY;
        private GroupBox PPG_REgisters;
        private NumericUpDown LED_SUB3_Value;
        private Label LED_SUB2_Label;
        private Label LED_SUB1_Label;
        private Label PPG_CFG_Label;
        private NumericUpDown LED_SUB2_Value;
        private NumericUpDown LED_SUB1_Value;
        private NumericUpDown PPG_CFG_Value;
        private Label PPG_SINC_CFGB;
        private Label PPG_SINC_CFGA;
        private Label PPG_SINC_CFGB_Label;
        private Label PPG_SINC_CFGA_Label;
        private NumericUpDown PPG_SINC_CFGB_Value;
        private NumericUpDown PPG_SINC_CFGA_Value;
        private Label PPGMOD1_CFG3_Label;
        private Label PPGMOD1_CFG2_Label;
        private Label PPGMOD1_CFG1_Label;
        private NumericUpDown PPGMOD1_CFG3_Value;
        private NumericUpDown PPGMOD1_CFG2_Value;
        private NumericUpDown PPGMOD1_CFG1_Value;
        private CheckBox PPG_Reg_Send;
        private Label PPG_FREQ_H_Label;
        private Label PPG_FREQ_L_Label;
        private Label LED1_ICTRL_Label;
        private Label PPG_FREQ_H;
        private Label PPG_FREQ_L;
        private Label LED1_ICTRL;
        private NumericUpDown PPG_FREQ_H_Value;
        private NumericUpDown PPG_FREQ_L_Value;
        private NumericUpDown LED1_ICTRL_Value;
        private Label label3;
        private GroupBox groupBox1;
        private Label ECG2_FREQ_L;
        private Label ECG_FREQ_H;
        private NumericUpDown numericUpDown6;
        private Label ECG_FREQ_L;
        private NumericUpDown numericUpDown5;
        private Label ECG1_FREQ_L;
        private NumericUpDown numericUpDown4;
        private Label ECG1_FREQ_H;
        private NumericUpDown numericUpDown3;
        private Label ECG2_FREQ_H;
        private NumericUpDown numericUpDown2;
        private NumericUpDown numericUpDown1;
        private GroupBox Power;
        private Label ISO_Label;
        private NumericUpDown CLK_ISO_Value;
        private CheckBox Power_Reg_Send;
        private NumericUpDown CLK_CFG_Value;
        private NumericUpDown PWR_CFG_Value;
        private Label Pwr_label;
        private Label CLK_LBL;
        private Label LED_SUB3_Label;
        private Label IF_CFG;
        private Label IF_CFG_Label;
        private NumericUpDown IF_CFG_Value;
        private Label label6;
        private Label LED3_ICTRL;
        private NumericUpDown LED3_ICTRL_Value;
        private Label label4;
        private Label LED2_ICTRL;
        private NumericUpDown LED2_ICTRL_Value;
        private Label PPG2_SUB_EN_Label;
        private Label PPG1_SUB_EN_Label;
        private NumericUpDown PPG2_SUB_EN_Value;
        private NumericUpDown PPG1_SUB_EN_Value;
        private Label label14;
        private Label LED8_ICTRL;
        private NumericUpDown LED8_ICTRL_Value;
        private Label label12;
        private Label LED7_ICTRL;
        private NumericUpDown LED7_ICTRL_Value;
        private Label label10;
        private Label LED6_ICTRL;
        private NumericUpDown LED6_ICTRL_Value;
        private Label label8;
        private Label LED5_ICTRL;
        private NumericUpDown LED5_ICTRL_Value;
        private Label label5;
        private Label LED4_ICTRL;
        private NumericUpDown LED4_ICTRL_Value;
        private Label LED_SUB8_Label;
        private NumericUpDown LED_SUB8_Value;
        private Label LED_SUB7_Label;
        private NumericUpDown LED_SUB7_Value;
        private Label LED_SUB6_Label;
        private NumericUpDown LED_SUB6_Value;
        private Label LED_SUB5_Label;
        private NumericUpDown LED_SUB5_Value;
        private Label LED_SUB4_Label;
        private NumericUpDown LED_SUB4_Value;
        private Label label7;
        private Label PPG1_PDSEL1;
        private Label PPG1_PDSEL1_Lablel;
        private NumericUpDown PPG1_PDSEL1_Value;
        private Label PPG1_PDSEL2;
        private Label PPG1_PDSEL2_Lablel;
        private NumericUpDown PPG1_PDSEL2_Value;
        private Label PPG1_PDSEL8;
        private Label PPG1_PDSEL8_Lablel;
        private NumericUpDown PPG1_PDSEL8_Value;
        private Label PPG1_PDSEL7;
        private Label PPG1_PDSEL7_Lablel;
        private NumericUpDown PPG1_PDSEL7_Value;
        private Label PPG1_PDSEL6;
        private Label PPG1_PDSEL6_Lablel;
        private NumericUpDown PPG1_PDSEL6_Value;
        private Label PPG1_PDSEL5;
        private Label PPG1_PDSEL4;
        private Label PPG1_PDSEL5_Lablel;
        private Label PPG1_PDSEL4_Lablel;
        private NumericUpDown PPG1_PDSEL5_Value;
        private NumericUpDown PPG1_PDSEL4_Value;
        private Label PPG1_PDSEL3;
        private Label PPG1_PDSEL3_Lablel;
        private NumericUpDown PPG1_PDSEL3_Value;
        private Label PPG2_PDSEL8;
        private Label PPG2_PDSEL8_Lablel;
        private NumericUpDown PPG2_PDSEL8_Value;
        private Label PPG2_PDSEL7;
        private Label PPG2_PDSEL7_Lablel;
        private NumericUpDown PPG2_PDSEL7_Value;
        private Label PPG2_PDSEL6;
        private Label PPG2_PDSEL6_Lablel;
        private NumericUpDown PPG2_PDSEL6_Value;
        private Label PPG2_PDSEL5;
        private Label PPG2_PDSEL4;
        private Label PPG2_PDSEL5_Lablel;
        private Label PPG2_PDSEL4_Lablel;
        private NumericUpDown PPG2_PDSEL5_Value;
        private NumericUpDown PPG2_PDSEL4_Value;
        private Label PPG2_PDSEL3;
        private Label PPG2_PDSEL2;
        private Label PPG2_PDSEL3_Lablel;
        private Label PPG2_PDSEL2_Lablel;
        private NumericUpDown PPG2_PDSEL3_Value;
        private NumericUpDown PPG2_PDSEL2_Value;
        private Label PPG2_PDSEL1;
        private Label PPG2_PDSEL1_Lablel;
        private NumericUpDown PPG2_PDSEL1_Value;
        private Label label9;
        private Label PDSEL_CFG_Label;
        private NumericUpDown PDSEL_CFG_Value;
    }
}

