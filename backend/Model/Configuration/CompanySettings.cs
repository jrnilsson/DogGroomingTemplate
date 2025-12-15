namespace backend.Model.Configuration;

/// <summary>
/// Core company information and contact details
/// </summary>
public class CompanySettings
{
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public CompanyAddress Address { get; set; } = new();
    public string? Website { get; set; }
    public CompanySocialMedia? SocialMedia { get; set; }
}