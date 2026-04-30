using System.Globalization;
using System.Linq;
using HtmlAgilityPack;
using Microsoft.Extensions.Logging;

namespace PriceTracker.Services;

public class ApartmentPriceParser : IApartmentPriceParser
{
  private readonly HttpClient _httpClient;
  private readonly ILogger<ApartmentPriceParser> _logger;

  public ApartmentPriceParser(HttpClient httpClient, ILogger<ApartmentPriceParser> logger)
  {
    _httpClient = httpClient;
    _logger = logger;
  }

  public async Task<decimal?> GetPriceAsync(string apartmentUrl, CancellationToken cancellationToken)
  {
    try
    {
      _logger.LogInformation("Loading apartment page: {Url}", apartmentUrl);
      var html = await _httpClient.GetStringAsync(apartmentUrl, cancellationToken);
      _logger.LogInformation("Page loaded. Html length: {Length}", html.Length);
      var doc = new HtmlDocument();
      doc.LoadHtml(html);
      var price = ExtractPriceFromPage(doc);
      if (price.HasValue)
        _logger.LogInformation("Parsed price: {Price}", price.Value);
      else
        _logger.LogWarning("Price not found on page: {Url}", apartmentUrl);
      return price;
    }
    catch (TaskCanceledException ex)
    {
      _logger.LogError(ex, "Timeout while loading apartment page: {Url}", apartmentUrl);
      return null;
    }
    catch (HttpRequestException ex)
    {
      _logger.LogError(ex, "Http error while loading apartment page: {Url}", apartmentUrl);
      return null;
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Unexpected error while parsing apartment page: {Url}", apartmentUrl);
      return null;
    }
  }

  private decimal? ExtractPriceFromPage(HtmlDocument doc)
  {
    var basicPriceNode = doc.DocumentNode.SelectSingleNode(
        "//span[contains(@class,'_basic_price')]"
    );
    if (basicPriceNode != null)
    {
      var priceText = string.Concat(basicPriceNode.InnerText.Where(c => char.IsDigit(c) || c == ',' || c == '.'));
      priceText = priceText.Replace(',', '.');
      if (decimal.TryParse(priceText, NumberStyles.Number, CultureInfo.InvariantCulture, out var price))
        return price;
    }

    var fullPriceNode = doc.DocumentNode.SelectSingleNode(
        "//span[contains(@class,'FullPaymentMethodsItem_full_price')]"
    );
    if (fullPriceNode != null)
    {
      var priceText = string.Concat(fullPriceNode.InnerText.Where(c => char.IsDigit(c) || c == ',' || c == '.'));
      priceText = priceText.Replace(',', '.');
      if (decimal.TryParse(priceText, NumberStyles.Number, CultureInfo.InvariantCulture, out var price))
        return price;
    }

    var promoPriceNode = doc.DocumentNode.SelectSingleNode(
        "//span[contains(@class,'FullPaymentMethodsItem_promo_price')]"
    );
    if (promoPriceNode != null)
    {
      var priceText = string.Concat(promoPriceNode.InnerText.Where(c => char.IsDigit(c) || c == ',' || c == '.'));
      priceText = priceText.Replace(',', '.');
      if (decimal.TryParse(priceText, NumberStyles.Number, CultureInfo.InvariantCulture, out var price))
        return price;
    }

    var mortgageNode = doc.DocumentNode.SelectSingleNode(
        "//span[contains(@class,'_method_amount')]"
    );
    if (mortgageNode != null)
    {
      var priceText = string.Concat(mortgageNode.InnerText.Where(c => char.IsDigit(c) || c == ',' || c == '.'));
      priceText = priceText.Replace(',', '.');
      if (decimal.TryParse(priceText, NumberStyles.Number, CultureInfo.InvariantCulture, out var price))
        return price;
    }

    return null;
  }
}
