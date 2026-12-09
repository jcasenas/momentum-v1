namespace MomentumCRM.infrastructure.data
{
    // Lets the API supply an agency's connection string that is saved in the Master database
    public interface ITenantConnectionResolver
    {
        string? GetStoredConnection(string companyCode);
    }
}