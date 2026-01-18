using System;
using System.Drawing;
using System.Windows.Forms;

namespace MousePainter
{
    public partial class Form1 : Form
    {
        private Bitmap canvas;
        private bool isDrawing = false;
        private Point lastPoint;

        public Form1()
        {
            InitializeComponent();

            this.Text = "Painter";
            this.DoubleBuffered = true;

            // Hook events (so you don't need to find them in Properties)
            this.Load += Form1_Load;
            this.Paint += Form1_Paint;
            this.MouseDown += Form1_MouseDown;
            this.MouseMove += Form1_MouseMove;
            this.MouseUp += Form1_MouseUp;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            canvas = new Bitmap(this.ClientSize.Width, this.ClientSize.Height);
            using (Graphics g = Graphics.FromImage(canvas))
                g.Clear(Color.White);
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            if (canvas != null)
                e.Graphics.DrawImageUnscaled(canvas, 0, 0);
        }

        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                isDrawing = true;
                lastPoint = e.Location;
            }
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            if (!isDrawing || canvas == null) return;

            using (Graphics g = Graphics.FromImage(canvas))
            using (Pen pen = new Pen(Color.Black, 2))
            {
                g.DrawLine(pen, lastPoint, e.Location);
            }

            lastPoint = e.Location;
            Invalidate(); // refresh
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                isDrawing = false;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            using (Graphics g = Graphics.FromImage(canvas))
            {
                g.Clear(Color.White);
            }
            Invalidate(); // refresh
        }
    }
}