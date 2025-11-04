using System.Windows.Forms;

namespace MoveR_Wearable
{
    partial class Console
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Console));
            this.Console_Box = new System.Windows.Forms.RichTextBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // Console_Box
            // 
            this.Console_Box.BackColor = System.Drawing.Color.Gray;
            this.Console_Box.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.Console_Box.Location = new System.Drawing.Point(12, 12);
            this.Console_Box.Name = "Console_Box";
            this.Console_Box.Size = new System.Drawing.Size(351, 280);
            this.Console_Box.TabIndex = 0;
            this.Console_Box.Text = "";
            // 
            // panel1
            // 
            this.panel1.Location = new System.Drawing.Point(345, 1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(18, 303);
            this.panel1.TabIndex = 1;
            // 
            // Console
            // 
            this.AllowDrop = true;
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Gray;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(375, 304);
            this.ControlBox = false;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.Console_Box);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Location = new System.Drawing.Point(1000, 100);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Console";
            this.Opacity = 0.85D;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.TopMost = true;
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.RichTextBox Console_Box;
        private Panel panel1;
    }
}
