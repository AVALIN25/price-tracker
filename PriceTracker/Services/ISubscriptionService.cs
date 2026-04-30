using PriceTracker.Dtos;

namespace PriceTracker.Services;

public interface ISubscriptionService
{
  Task<SubscriptionResponse> CreateAsync(
      CreateSubscriptionRequest request,
      CancellationToken cancellationToken);

  Task<IReadOnlyCollection<ApartmentPriceResponse>> GetActualPricesAsync(
      CancellationToken cancellationToken);
}
