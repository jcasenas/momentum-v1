namespace MomentumCRM.Models
{
    // Source is text: "Settings file", "Saved in Master", "Shared template", "Missing"
    public class ConnectionDto
    {
        public int CompanyId { get; set; }
        public string Code { get; set; }
        public string Name { get; set; }
        public string ServerName { get; set; }
        public string DatabaseName { get; set; }
        public string Source { get; set; }
    }

    public class ConnectionTestDto
    {
        public bool Ok { get; set; }
        public string Message { get; set; }
    }
}