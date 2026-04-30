using Microsoft.AspNetCore.Mvc;
using PriceTracker.Dtos;
using PriceTracker.Services;

namespace PriceTracker.Controllers;

[ApiController]
[Route("api/subscriptions")]
public class SubscriptionsController : ControllerBase
{
  private readonly ISubscriptionService _subscriptionService;

  public SubscriptionsController(ISubscriptionService subscriptionService)
  {
    _subscriptionService = subscriptionService;
  }

  [HttpPost]
  public async Task<ActionResult<SubscriptionResponse>> Create(
      [FromBody] CreateSubscriptionRequest request,
      CancellationToken cancellationToken)
  {
    try
    {
      var result = await _subscriptionService.CreateAsync(
          request,
          cancellationToken);

      return Ok(result);
    }
    catch (ArgumentException ex)
    {
      return BadRequest(new { error = ex.Message });
    }
    catch (InvalidOperationException ex)
    {
      return Conflict(new { error = ex.Message });
    }
  }
}
