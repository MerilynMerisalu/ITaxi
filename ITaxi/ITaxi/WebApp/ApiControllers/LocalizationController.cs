using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using App.Public.DTO.v1;

namespace WebApp.ApiControllers
{
    [Route("api/v{version:apiVersion}/[controller]")]
    [AllowAnonymous]
    [ApiVersion("1.0")]
    [ApiController]
    public class LocalizationController : ControllerBase
    {
        private readonly RequestLocalizationOptions _localizationOptions;

        public LocalizationController(IOptions<RequestLocalizationOptions> options)
        {
            _localizationOptions = options.Value;
        }
        [HttpGet]
        public ActionResult<LocalizationDTO> GetLocalization()
        {
            var cultures = _localizationOptions.SupportedCultures?.Select(l => l.Name).ToList() ?? [];
            var defaultCulture = _localizationOptions.DefaultRequestCulture.UICulture.Name;
            var localizations = new LocalizationDTO() { SupportedUICultures = cultures, DefaultCulture = defaultCulture };
            return Ok(localizations);
        }
    }
}
