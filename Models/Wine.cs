using System.Text.Json.Serialization;

namespace WineshopManagerClient.Models;

public class WineType
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = "";
}

public class Wine
{
    [JsonPropertyName("id")]
    public int Id { get; set; }

    [JsonPropertyName("name")]
    public string Name { get; set; } = "";

    [JsonPropertyName("wineTypeId")]
    public int WineTypeId { get; set; }

    [JsonPropertyName("wineType")]
    public WineType? WineType { get; set; }

    [JsonPropertyName("quantity")]
    public int Quantity { get; set; }

    [JsonPropertyName("amountBeforeTax")]
    public decimal AmountBeforeTax { get; set; }

    [JsonPropertyName("taxRate")]
    public decimal TaxRate { get; set; }

    [JsonPropertyName("threshold")]
    public int Threshold { get; set; }

    // Computed property: true when stock is low (at or below threshold).
    // Not from the API — we compute it here so the UI can bind to it.
    public bool IsLowStock => Quantity <= Threshold;
}
