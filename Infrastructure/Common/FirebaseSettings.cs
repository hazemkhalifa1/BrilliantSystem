namespace BrilliantSystem.Infrastructure.Common;

/// <summary>
/// Strongly-typed settings bound from the "Firebase" configuration section.
/// </summary>
public class FirebaseSettings
{
    public string ProjectId { get; set; } = string.Empty;

    /// <summary>Path to the service-account JSON key file.</summary>
    public string CredentialsFilePath { get; set; } = string.Empty;
}
