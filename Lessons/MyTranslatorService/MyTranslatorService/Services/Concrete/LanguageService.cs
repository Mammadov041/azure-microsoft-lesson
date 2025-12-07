using MyTranslatorService.Models;
using MyTranslatorService.Services.Abstract;
using System.Text.Json;
using System.Text;

public class LanguageService : ILanguageService
{
    private readonly HttpClient _httpClient;
    private readonly string _subscriptionKey;
    private readonly string _endPoint;
    private readonly string _region;
    private readonly ILogger<LanguageService> _logger;
    private readonly IConfiguration _configuration;

    public LanguageService(IHttpClientFactory httpClientFactory, IConfiguration configuration, ILogger<LanguageService> logger)
    {
        _httpClient = httpClientFactory.CreateClient();
        _subscriptionKey = configuration["AzureLanguageService:SubscriptionKey"];
        _endPoint = configuration["AzureLanguageService:EndPoint"] ;

        _logger = logger;
    }

    public async Task<string> TranslateTextAsync(string text, string toLanguage)
    {
        try
        {
            var requestBody = new object[] { new { Text = text } };
            var content = new StringContent(JsonSerializer.Serialize(requestBody), Encoding.UTF8, "application/json");

            _httpClient.DefaultRequestHeaders.Clear();

            _httpClient.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Key", _subscriptionKey);
            _httpClient.DefaultRequestHeaders.Add("Ocp-Apim-Subscription-Region", _region);

            var translationUrl = $"{_endPoint}/translate?api-version=3.0&from=en&to={toLanguage}";

            var response = await _httpClient.PostAsync(translationUrl, content);

            if (!response.IsSuccessStatusCode)
            {
                var errorResponse = await response.Content.ReadAsStringAsync();
                _logger.LogError("Translation API error. Status Code: {StatusCode}, Response: {Response}",
                                 response.StatusCode, errorResponse);
                throw new ApplicationException($"Translation API returned an error: {response.StatusCode}");
            }

            var responseBody = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<List<TranslationResult>>(responseBody);
            return result?.FirstOrDefault()?.Translations?.FirstOrDefault()?.Text ?? string.Empty;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred during translation.");
            throw new ApplicationException("An error occurred while translating text.", ex);
        }
    }

}
