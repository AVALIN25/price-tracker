using Microsoft.AspNetCore.Mvc;
using PriceTracker.Dtos;
using PriceTracker.Services;

namespace PriceTracker.Controllers;

[ApiController]
[Route("api/apartments")]
public class ApartmentsController : ControllerBase
{
  private readonly ISubscriptionService _subscriptionService;

  public ApartmentsController(ISubscriptionService subscriptionService)
  {
    _subscriptionService = subscriptionService;
  }

  [HttpGet("prices")]
  public async Task<ActionResult<IReadOnlyCollection<ApartmentPriceResponse>>> GetPrices(
      CancellationToken cancellationToken)
  {
    var prices = await _subscriptionService.GetActualPricesAsync(cancellationToken);

    return Ok(prices);
  }
}
