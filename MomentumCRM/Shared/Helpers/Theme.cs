using System.Drawing;

namespace MomentumCRM.Helpers
{
    // Colors from the Momentum color palette
    public static class Theme
    {
        public static readonly Color Base = Hex("#305CDE");              // Royal Blue
        public static readonly Color Azure = Hex("#456CE1");
        public static readonly Color LightPeriwinkle = Hex("#98AEEE");
        public static readonly Color BabyBlue = Hex("#C1CEF5");          // inactive sidebar text
        public static readonly Color IceBlue = Hex("#D6DEF8");
        public static readonly Color Frost = Hex("#EAEFFC");
        public static readonly Color StormBlue = Hex("#68759C");         // secondary text and captions
        public static readonly Color MarineBlue = Hex("#182E6F");
        public static readonly Color Navy = Hex("#0E1C43");              // sidebar and table headers
        public static readonly Color InkBlue = Hex("#0A122C");           // primary text
        public static readonly Color White = Color.White;

        public static readonly Color PageBackground = Hex("#F4F5F8");
        public static readonly Color Border = Hex("#E3E8F5");
        public static readonly Color NavyCard = Hex("#14244F");          // tenant card on the sidebar
        public static readonly Color NavyBorder = Hex("#26386A");

        // Status badges: tint behind, strong color for the text
        public static readonly Color BlueTint = Hex("#DCE4FA");
        public static readonly Color AmberTint = Hex("#F8EBCB");
        public static readonly Color AmberText = Hex("#9A6B12");
        public static readonly Color GreenTint = Hex("#D8EEDF");
        public static readonly Color GreenText = Hex("#2E7D4F");
        public static readonly Color RedTint = Hex("#FBE4E4");
        public static readonly Color RedText = Hex("#B4363C");
        public static readonly Color RedBorder = Hex("#F2C3C3");

        private static Color Hex(string hex)
        {
            return ColorTranslator.FromHtml(hex);
        }
    }
}