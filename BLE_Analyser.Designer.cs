namespace MoveR_Wearable
{
    partial class BLE_Analyser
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(BLE_Analyser));
            this.BLE_Anlayser_View = new System.Windows.Forms.ListView();
            this.Stats_Plot = new System.Windows.Forms.Panel();
            this.Samples_number = new System.Windows.Forms.NumericUpDown();
            this.Buffer_size = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.Samples_number)).BeginInit();
            this.SuspendLayout();
            // 
            // BLE_Anlayser_View
            // 
            this.BLE_Anlayser_View.FullRowSelect = true;
            this.BLE_Anlayser_View.GridLines = true;
            this.BLE_Anlayser_View.HideSelection = false;
            this.BLE_Anlayser_View.Location = new System.Drawing.Point(16, 15);
            this.BLE_Anlayser_View.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.BLE_Anlayser_View.Name = "BLE_Anlayser_View";
            this.BLE_Anlayser_View.OwnerDraw = true;
            this.BLE_Anlayser_View.Size = new System.Drawing.Size(416, 486);
            this.BLE_Anlayser_View.TabIndex = 0;
            this.BLE_Anlayser_View.UseCompatibleStateImageBehavior = false;
            this.BLE_Anlayser_View.DrawColumnHeader += new System.Windows.Forms.DrawListViewColumnHeaderEventHandler(this.BLE_Anlayser_View_DrawColumnHeader);
            this.BLE_Anlayser_View.DrawItem += new System.Windows.Forms.DrawListViewItemEventHandler(this.BLE_Anlayser_View_DrawItem);
            this.BLE_Anlayser_View.DrawSubItem += new System.Windows.Forms.DrawListViewSubItemEventHandler(this.BLE_Anlayser_View_DrawSubItem);
            // 
            // Stats_Plot
            // 
            this.Stats_Plot.Location = new System.Drawing.Point(440, 44);
            this.Stats_Plot.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Stats_Plot.Name = "Stats_Plot";
            this.Stats_Plot.Size = new System.Drawing.Size(432, 457);
            this.Stats_Plot.TabIndex = 3;
            // 
            // Samples_number
            // 
            this.Samples_number.Location = new System.Drawing.Point(776, 15);
            this.Samples_number.Name = "Samples_number";
            this.Samples_number.Size = new System.Drawing.Size(92, 22);
            this.Samples_number.TabIndex = 4;
            this.Samples_number.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // Buffer_size
            // 
            this.Buffer_size.AutoSize = true;
            this.Buffer_size.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Buffer_size.Location = new System.Drawing.Point(666, 17);
            this.Buffer_size.Name = "Buffer_size";
            this.Buffer_size.Size = new System.Drawing.Size(93, 20);
            this.Buffer_size.TabIndex = 5;
            this.Buffer_size.Text = "Buffer Size";
            // 
            // BLE_Analyser
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(880, 543);
            this.Controls.Add(this.Buffer_size);
            this.Controls.Add(this.Samples_number);
            this.Controls.Add(this.Stats_Plot);
            this.Controls.Add(this.BLE_Anlayser_View);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "BLE_Analyser";
            this.Text = "BLE_Analyser";
            ((System.ComponentModel.ISupportInitialize)(this.Samples_number)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListView BLE_Anlayser_View;
        private System.Windows.Forms.Panel Stats_Plot;
        private System.Windows.Forms.NumericUpDown Samples_number;
        private System.Windows.Forms.Label Buffer_size;
    }
}