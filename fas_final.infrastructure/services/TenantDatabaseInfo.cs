namespace fas_final.infrastructure.services;

public class TenantDatabaseInfo
{
    public string ServerName { get; set; } = string.Empty;

    public string DatabaseName { get; set; } = string.Empty;

    public string CredentialKey { get; set; } = string.Empty;

    public string SubscriptionTier { get; set; } = "Basic";

    public bool IsLocalMode { get; set; } = false;

    public string ConnectionString { get; set; } = string.Empty;
}
