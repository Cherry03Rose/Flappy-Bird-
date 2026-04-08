using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

public class RoundButton : Button
{
    public Image Icon { get; set; }

    public RoundButton()
    {
        this.FlatStyle = FlatStyle.Flat;
        this.FlatAppearance.BorderSize = 0;
        this.BackColor = Color.FromArgb(130, 127, 255); // pastel purple
        this.ForeColor = Color.White;
        this.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        this.Size = new Size(160, 50);
        this.DoubleBuffered = true;
    }

    protected override void OnPaint(PaintEventArgs pevent)
    {
        base.OnPaint(pevent);
        Graphics g = pevent.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;

        Rectangle rect = this.ClientRectangle;
        int radius = 20;

        // Create rounded path
        GraphicsPath path = new GraphicsPath();
        path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
        path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
        path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
        path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
        path.CloseFigure();

        this.Region = new Region(path);

        // Fill background
        using (SolidBrush brush = new SolidBrush(this.BackColor))
        {
            g.FillPath(brush, path);
        }

        // Thicker border (4px) with soft white for a clean look
        using (Pen borderPen = new Pen(Color.FromArgb(220, 255, 255, 255), 4))
        {
            g.DrawPath(borderPen, path);
        }

        // Optional subtle shadow inside (optional depth effect)
        using (Pen innerShadow = new Pen(Color.FromArgb(50, 0, 0, 0), 1))
        {
            g.DrawPath(innerShadow, path);
        }

        // Draw icon if it exists
        if (Icon != null)
        {
            g.DrawImage(Icon, new Rectangle(15, 11, 28, 28));
        }

        // Draw text
        using (SolidBrush textBrush = new SolidBrush(this.ForeColor))
        {
            float textX = Icon != null ? 52 : 20;
            float textY = (this.Height - this.Font.Height) / 2f;
            g.DrawString(this.Text, this.Font, textBrush, textX, textY);
        }
    }
}
