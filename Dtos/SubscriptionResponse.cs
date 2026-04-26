namespace PriceTracker.Dtos;

public class SubscriptionResponse
{
  public int Id { get; set; }

  public string ApartmentUrl { get; set; } = string.Empty;

  public string Email { get; set; } = string.Empty;

  public decimal? LastKnownPrice { get; set; }

  public DateTime CreatedAtUtc { get; set; }

  public DateTime? LastCheckedAtUtc { get; set; }
}
