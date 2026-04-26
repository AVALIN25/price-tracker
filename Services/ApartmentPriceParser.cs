using System.Globalization;
using System.Text.RegularExpressions;
using HtmlAgilityPack;

namespace PriceTracker.Services;

public class ApartmentPriceParser : IApartmentPriceParser
{
  private readonly HttpClient _httpClient;
  private readonly ILogger<ApartmentPriceParser> _logger;

  public ApartmentPriceParser(
      HttpClient httpClient,
      ILogger<ApartmentPriceParser> logger)
  {
    _httpClient = httpClient;
    _logger = logger;
  }

  public async Task<decimal?> GetPriceAsync(
    string apartmentUrl,
    CancellationToken cancellationToken)
  {
    try
    {
      _logger.LogInformation("Loading apartment page: {Url}", apartmentUrl);

      var html = await _httpClient.GetStringAsync(apartmentUrl, cancellationToken);

      _logger.LogInformation("Page loaded. Html length: {Length}", html.Length);

      var doc = new HtmlDocument();
      doc.LoadHtml(html);

      var text = doc.DocumentNode.InnerText;

      return ExtractPriceFromText(text);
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

  private decimal? ExtractPriceFromText(string text)
  {
    if (string.IsNullOrWhiteSpace(text))
      return null;

    var normalizedText = Regex.Replace(text, @"\s+", " ");

    var matches = Regex.Matches(
        normalizedText,
        @"(?<price>\d[\d\s]{4,})\s*₽");

    if (matches.Count == 0)
    {
      _logger.LogWarning("Price was not found on page");
      return null;
    }

    var prices = matches
        .Select(m => m.Groups["price"].Value)
        .Select(raw => raw.Replace(" ", ""))
        .Where(raw => decimal.TryParse(
            raw,
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out _))
        .Select(raw => decimal.Parse(
            raw,
            NumberStyles.Number,
            CultureInfo.InvariantCulture))
        .Where(price => price > 1_000_000)
        .ToList();

    if (prices.Count == 0)
      return null;

    return prices.Min();
  }
}
