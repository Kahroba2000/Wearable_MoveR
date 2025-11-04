using System;
using System.Drawing;
using System.Windows.Forms;

namespace MoveR_Wearable
{
    public partial class Console : Form
    {
        private bool isDragging = false;
        private Point dragStartPoint = Point.Empty;
        private Label closeLabel;

        public Console(Form parentForm)
        {
            InitializeComponent();

            this.Owner = parentForm;


            // Form settings
            this.FormBorderStyle = FormBorderStyle.None;
            this.BackColor = Color.Gray;
            this.Opacity = 0.85;
            this.StartPosition = FormStartPosition.Manual;
            this.Size = new Size(400, 300);
            this.Location = new Point(parentForm.Right - this.Width - 50, 100);

            // Rounded corners
            int radius = 20;
            var path = new System.Drawing.Drawing2D.GraphicsPath();

            // top-left
            path.AddArc(0, 0, radius, radius, 180, 90);
            // top-right
            path.AddArc(this.Width - radius, 0, radius, radius, 270, 90);
            // bottom-right
            path.AddArc(this.Width - radius, this.Height - radius, radius, radius, 0, 90);
            // bottom-left
            path.AddArc(0, this.Height - radius, radius, radius, 90, 90);

            path.CloseAllFigures();
            this.Region = new Region(path);

            // Close label
            closeLabel = new Label
            {
                Text = "✕",
                AutoSize = true,
                ForeColor = Color.White,
                BackColor = Color.Transparent,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Location = new Point(this.ClientSize.Width - 25, 5)
            };
            closeLabel.Click += (s, e) => this.Hide();
            closeLabel.BringToFront();
            this.Controls.Add(closeLabel);

            // Attach drag events recursively to form and all children except close label
            AddDragEvents(this);
        }

        // Recursive function to attach drag events
        private void AddDragEvents(Control ctrl)
        {
            if (ctrl == closeLabel) return; // skip close label

            ctrl.MouseDown += Console_MouseDown;
            ctrl.MouseMove += Console_MouseMove;
            ctrl.MouseUp += Console_MouseUp;

            foreach (Control child in ctrl.Controls)
            {
                AddDragEvents(child);
            }
        }

        // --- DRAG LOGIC ---
        private void Console_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                dragStartPoint = Cursor.Position; // absolute screen coordinates
            }
        }

        private void Console_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging && this.Owner != null)
            {
                Point diff = new Point(Cursor.Position.X - dragStartPoint.X, Cursor.Position.Y - dragStartPoint.Y);

                int newX = this.Left + diff.X;
                int newY = this.Top + diff.Y;

                Rectangle parentRect = this.Owner.RectangleToScreen(this.Owner.ClientRectangle);

                newX = Math.Max(parentRect.Left, Math.Min(newX, parentRect.Right - this.Width));
                newY = Math.Max(parentRect.Top, Math.Min(newY, parentRect.Bottom - this.Height));

                this.Location = new Point(newX, newY);

                dragStartPoint = Cursor.Position;
            }
        }

        private void Console_MouseUp(object sender, MouseEventArgs e)
        {
            isDragging = false;
        }


        public void AppendMessage(string message, Color color)
        {
            if (Console_Box.InvokeRequired)
            {
                Console_Box.Invoke(new Action(() => AppendMessage(message, color)));
                return;
            }

            // Prepend timestamp
            string timestamp = DateTime.Now.ToString("dd/MM HH:mm");
            string messageWithTime = $"{timestamp}: {message}";

            Console_Box.SelectionStart = Console_Box.TextLength;
            Console_Box.SelectionLength = 0;
            Console_Box.SelectionColor = color;
            Console_Box.AppendText(messageWithTime + Environment.NewLine);
            Console_Box.ScrollToCaret();
        }
    }
}
