using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using MomentumCRM.Helpers;

namespace MomentumCRM.UIComponents
{
    // The Momentum logo mark.
    public class LogoMark : Control
    {
        public LogoMark()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer
                     | ControlStyles.SupportsTransparentBackColor | ControlStyles.ResizeRedraw, true);
            BackColor = Color.Transparent;
            Size = new Size(40, 40);
            TabStop = false;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            if (DesignMode || LicenseManager.UsageMode == LicenseUsageMode.Designtime) return;

            Image mark = Brand.Mark;
            float scale = System.Math.Min((float)Width / mark.Width, (float)Height / mark.Height);
            float w = mark.Width * scale, h = mark.Height * scale;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            e.Graphics.DrawImage(mark, (Width - w) / 2f, (Height - h) / 2f, w, h);
        }
    }
}