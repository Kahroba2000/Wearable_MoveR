namespace MoveR_Wearable
{
    partial class Plot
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
            this.Time_Series = new OxyPlot.WindowsForms.PlotView();
            this.SuspendLayout();
            // 
            // Time_Series
            // 
            this.Time_Series.Location = new System.Drawing.Point(12, 12);
            this.Time_Series.Name = "Time_Series";
            this.Time_Series.PanCursor = System.Windows.Forms.Cursors.Hand;
            this.Time_Series.Size = new System.Drawing.Size(1122, 217);
            this.Time_Series.TabIndex = 0;
            this.Time_Series.Text = "plotView1";
            this.Time_Series.ZoomHorizontalCursor = System.Windows.Forms.Cursors.SizeWE;
            this.Time_Series.ZoomRectangleCursor = System.Windows.Forms.Cursors.SizeNWSE;
            this.Time_Series.ZoomVerticalCursor = System.Windows.Forms.Cursors.SizeNS;
            this.Time_Series.Click += new System.EventHandler(this.Time_Series_Click);
            // 
            // Plot
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1146, 241);
            this.Controls.Add(this.Time_Series);
            this.Name = "Plot";
            this.Text = "Plot";
            this.ResumeLayout(false);

        }

        #endregion

        private OxyPlot.WindowsForms.PlotView Time_Series;
    }
}