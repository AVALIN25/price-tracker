namespace PriceTracker.Services;

public interface IApartmentPriceParser
{
  Task<decimal?> GetPriceAsync(string apartmentUrl, CancellationToken cancellationToken);
}
