using Microsoft.EntityFrameworkCore;
using PriceTracker.Data;
using PriceTracker.Dtos;
using PriceTracker.Models;

namespace PriceTracker.Services;

public class SubscriptionService : ISubscriptionService
{
  private readonly AppDbContext _dbContext;
  private readonly IApartmentPriceParser _priceParser;

  public SubscriptionService(
      AppDbContext dbContext,
      IApartmentPriceParser priceParser)
  {
    _dbContext = dbContext;
    _priceParser = priceParser;
  }

  public async Task<SubscriptionResponse> CreateAsync(
      CreateSubscriptionRequest request,
      CancellationToken cancellationToken)
  {
    ValidatePrinzipUrl(request.ApartmentUrl);

    var alreadyExists = await _dbContext.ApartmentSubscriptions
        .AnyAsync(x =>
            x.ApartmentUrl == request.ApartmentUrl &&
            x.Email == request.Email,
            cancellationToken);

    if (alreadyExists)
      throw new InvalidOperationException("Subscription already exists.");

    var currentPrice = await _priceParser.GetPriceAsync(
        request.ApartmentUrl,
        cancellationToken);

    var subscription = new ApartmentSubscription
    {
      ApartmentUrl = request.ApartmentUrl,
      Email = request.Email,
      LastKnownPrice = currentPrice,
      CreatedAtUtc = DateTime.UtcNow,
      LastCheckedAtUtc = DateTime.UtcNow
    };

    _dbContext.ApartmentSubscriptions.Add(subscription);
    await _dbContext.SaveChangesAsync(cancellationToken);

    return new SubscriptionResponse
    {
      Id = subscription.Id,
      ApartmentUrl = subscription.ApartmentUrl,
      Email = subscription.Email,
      LastKnownPrice = subscription.LastKnownPrice,
      CreatedAtUtc = subscription.CreatedAtUtc,
      LastCheckedAtUtc = subscription.LastCheckedAtUtc
    };
  }

  public async Task<IReadOnlyCollection<ApartmentPriceResponse>> GetActualPricesAsync(
      CancellationToken cancellationToken)
  {
    var subscriptions = await _dbContext.ApartmentSubscriptions
        .AsNoTracking()
        .ToListAsync(cancellationToken);

    var result = new List<ApartmentPriceResponse>();

    foreach (var subscription in subscriptions)
    {
      var currentPrice = await _priceParser.GetPriceAsync(
          subscription.ApartmentUrl,
          cancellationToken);

      result.Add(new ApartmentPriceResponse
      {
        ApartmentUrl = subscription.ApartmentUrl,
        Email = subscription.Email,
        CurrentPrice = currentPrice,
        CheckedAtUtc = DateTime.UtcNow
      });
    }

    return result;
  }

  private static void ValidatePrinzipUrl(string apartmentUrl)
  {
    if (!Uri.TryCreate(apartmentUrl, UriKind.Absolute, out var uri))
      throw new ArgumentException("Invalid apartment URL.");

    if (!uri.Host.Equals("prinzip.su", StringComparison.OrdinalIgnoreCase))
      throw new ArgumentException("Only prinzip.su URLs are allowed.");

    if (!uri.AbsolutePath.StartsWith("/apartments/", StringComparison.OrdinalIgnoreCase))
      throw new ArgumentException("URL must be a prinzip.su apartment page.");
  }
}
