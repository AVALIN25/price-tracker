using System.ComponentModel.DataAnnotations;

namespace PriceTracker.Dtos;

public class CreateSubscriptionRequest
{
  [Required]
  [Url]
  public string ApartmentUrl { get; set; } = string.Empty;

  [Required]
  [EmailAddress]
  public string Email { get; set; } = string.Empty;
}
