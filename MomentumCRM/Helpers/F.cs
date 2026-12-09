using System.Drawing;

namespace MomentumCRM.Helpers
{
    // Plain Segoe UI. Designer-safe, no bundled fonts.
    // R = Regular, M = Medium (renders as Regular at this weight; Segoe UI has no Medium),
    // B = Bold (was SemiBold), L = Light (renders as Regular).
    public static class F
    {
        public static Font R(float pt) => new Font("Segoe UI", pt, FontStyle.Regular, GraphicsUnit.Point);
        public static Font M(float pt) => new Font("Segoe UI", pt, FontStyle.Regular, GraphicsUnit.Point);
        public static Font B(float pt) => new Font("Segoe UI", pt, FontStyle.Bold, GraphicsUnit.Point);
        public static Font L(float pt) => new Font("Segoe UI", pt, FontStyle.Regular, GraphicsUnit.Point);
    }
}