using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyTranslatorService.Dtos;
using MyTranslatorService.Services.Abstract;

namespace MyTranslatorService.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TranslationController : ControllerBase
{
    private readonly ILanguageService _languageService;

    public TranslationController(ILanguageService languageService)
    {
        _languageService = languageService;
    }

    [HttpPost("translate")]
    public async Task<IActionResult> Translate([FromBody]TranslationRequest translationRequest)
    {
        if (string.IsNullOrWhiteSpace(translationRequest.Text) || string.IsNullOrEmpty(translationRequest.Text))
        {
            return BadRequest("Invalid Input !");
        }
        var translatedText = await _languageService.TranslateTextAsync(translationRequest.Text, translationRequest.ToLanguage);
        return Ok(new {TranslatedText = translatedText});
    }
}
