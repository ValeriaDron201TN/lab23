using System;
using System.Drawing;
using System.Windows.Forms;

namespace lab23
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnDraw_Click(object sender, EventArgs e)
        {
            this.Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias; 

            g.Clear(Color.White);

            int centerX = this.Width / 2;
            int centerY = this.Height / 2;

            Pen axisPen = new Pen(Color.Black, 2);       
            Pen gridPen = new Pen(Color.LightGray, 1);   
            Pen graphPen = new Pen(Color.Blue, 3);       
            Font drawFont = new Font("Arial", 10);
            Brush textBrush = Brushes.Black;

            int scale = 20; 

            for (int i = -this.Width; i < this.Width; i += scale)
            {
                g.DrawLine(gridPen, centerX + i, 0, centerX + i, this.Height);
                if (i != 0 && (centerX + i) % (scale * 2) == 0)
                    g.DrawString((i / scale).ToString(), drawFont, textBrush, centerX + i - 7, centerY + 5);
            }

            for (int j = -this.Height; j < this.Height; j += scale)
            {
                g.DrawLine(gridPen, 0, centerY + j, this.Width, centerY + j);
                if (j != 0 && (centerY - j) % (scale * 2) == 0)
                    g.DrawString((j / scale).ToString(), drawFont, textBrush, centerX + 5, centerY - j - 7);
            }

            g.DrawLine(axisPen, 0, centerY, this.Width, centerY);  
            g.DrawLine(axisPen, centerX, 0, centerX, this.Height); 

            g.DrawString("X", new Font("Arial", 12, FontStyle.Bold), textBrush, this.Width - 25, centerY - 20);
            g.DrawString("Y", new Font("Arial", 12, FontStyle.Bold), textBrush, centerX + 10, 10);
            g.DrawString("0", drawFont, textBrush, centerX - 15, centerY + 5);

            double p = 1.0;
            if (!double.TryParse(txtP.Text, out p) || p <= 0)
            {
                p = 5.0; 
                txtP.Text = "5";
            }

            PointF[] pointsUpper = new PointF[200];
            PointF[] pointsLower = new PointF[200];
            int index = 0;

            double tStep = 0.1;

            for (double t = 0; index < 200; t += tStep)
            {
                double xVal = t;
                double sqrtVal = 2 * p * t;

                if (sqrtVal >= 0)
                {
                    double yVal = Math.Sqrt(sqrtVal);

                    float screenX = (float)(centerX + xVal * scale);
                    float screenYUpper = (float)(centerY - yVal * scale);
                    float screenYLower = (float)(centerY + yVal * scale); 
                    pointsUpper[index] = new PointF(screenX, screenYUpper);
                    pointsLower[index] = new PointF(screenX, screenYLower);
                    index++;
                }
            }

            g.DrawLines(graphPen, pointsUpper);
            g.DrawLines(graphPen, pointsLower);
        }
    }
}