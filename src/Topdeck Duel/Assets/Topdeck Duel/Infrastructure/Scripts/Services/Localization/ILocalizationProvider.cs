namespace Project.Infrastructure.Services
{
  public interface ILocalizationProvider
  {
    string GetTranslation(string localizationKey);
    bool HasLanguage(string language);
    void SetLanguage(string language);
  }
}