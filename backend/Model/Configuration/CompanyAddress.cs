namespace backend.Model.Configuration;

/// <summary>
/// Physical address information
/// </summary>
public class CompanyAddress
{
    public string Street { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string PostalCode { get; set; } = string.Empty;
    public string Country { get; set; } = "Denmark";
    
    public string Formatted => $"{Street}, {PostalCode} {City}, {Country}";
}