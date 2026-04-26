namespace PriceTracker.Dtos;

public class ApartmentPriceResponse
{
  public string ApartmentUrl { get; set; } = string.Empty;

  public string Email { get; set; } = string.Empty;

  public decimal? CurrentPrice { get; set; }

  public DateTime CheckedAtUtc { get; set; }
}
