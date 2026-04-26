namespace PriceTracker.Models
{
  public class ApartmentSubscription
  {
    public int Id { get; set; }

    public string ApartmentUrl { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public decimal? LastKnownPrice { get; set; }

    public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;

    public DateTime? LastCheckedAtUtc { get; set; }
  }
}
