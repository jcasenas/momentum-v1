using System.Threading.Tasks;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Forms
{
    // Asks for the reason when a payment is voided, a void is requested, or a request is rejected.
    // It only collects the reason; the screen sends it to the API.
    public partial class VoidReasonDialog : FormDialog
    {
        public string Reason { get; private set; }

        public VoidReasonDialog() : this("Void payment", "", "Void") { }   // Designer-only

        public VoidReasonDialog(string title, string note, string saveText) : base(title)
        {
            InitializeComponent();

            if (!string.IsNullOrEmpty(note)) AddNote(note);
            AddField("Reason", txtReason);
            SaveText = saveText;
        }

        protected override Task<string> SaveAsync()
        {
            string reason = txtReason.Text.Trim();
            if (reason.Length < 5) return Task.FromResult("Give a reason of at least 5 characters.");

            Reason = reason;
            return Task.FromResult<string>(null);
        }
    }
}