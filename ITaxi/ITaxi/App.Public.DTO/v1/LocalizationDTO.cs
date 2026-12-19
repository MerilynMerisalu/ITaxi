namespace WebApp.ApiControllers
{
    public class LocalizationDTO
    {
        public string DefaultCulture { get; set; } = string.Empty;
        public List<string>? SupportedUICultures { get; set; } = [];
    }
}