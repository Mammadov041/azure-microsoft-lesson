namespace MyTranslatorService.Services.Abstract;

public interface ILanguageService
{
    Task<string> TranslateTextAsync(string text, string toLanguage);
}
