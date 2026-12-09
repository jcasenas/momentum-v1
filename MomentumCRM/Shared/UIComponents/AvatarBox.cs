using System.Drawing;
using System.Windows.Forms;
using MomentumCRM.Helpers;

namespace MomentumCRM.UIComponents
{
    // The round initials avatar from the sidebar, as a control of any size
    public class AvatarBox : Control
    {
        private string _personName = "";

        public string PersonName
        {
            get { return _personName; }
            set { _personName = value ?? ""; Invalidate(); }
        }

        public AvatarBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            BackColor = Color.White;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Painter.Prepare(e.Graphics);
            Painter.DrawAvatar(e.Graphics, new Rectangle(0, 0, Width, Height), _personName);
        }
    }
}