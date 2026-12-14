using System.Threading.Tasks;
using System.Windows.Forms;
using MomentumCRM.domain.entities;
using MomentumCRM.Services;
using MomentumCRM.UIComponents;

namespace MomentumCRM.Forms
{
    // Replace an agency's connection string. The API tries it first and only saves it if it connects.
    public class ConnectionDialog : FormDialog
    {
        private readonly AgencyClient _client;
        private readonly CompanyDatabase _agency;

        private readonly TextBox txtConnection = new TextBox { Width = 520, UseSystemPasswordChar = true };

        public ConnectionDialog(AgencyClient client, CompanyDatabase agency) : base("Change database connection")
        {
            _client = client;
            _agency = agency;

            AddNote(agency.AgencyName + " (" + agency.AgencyCode + "): now using " + (agency.Source ?? "").ToLower() + ", database " + agency.DatabaseName + ".");
            AddField("New connection string", txtConnection);
            AddNote("It is saved encrypted. A connection string in the API's settings file, if there is one, still takes priority.");

            SaveText = "Test and save";
        }

        protected override async Task<string> SaveAsync()
        {
            var result = await _client.UpdateConnectionAsync(_agency.CompanyId, txtConnection.Text.Trim());
            return result.Success ? null : result.Error;
        }
    }
}