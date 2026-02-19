using I2.Loc;

namespace Project.Infrastructure.Services
{
  public class LocalizationProvider : ILocalizationProvider
  {
    public string GetTranslation(string localizationKey) => 
      LocalizationManager.GetTranslation(localizationKey);

    public bool HasLanguage(string language) => 
      LocalizationManager.HasLanguage(language);

    public void SetLanguage(string language) => 
      LocalizationManager.CurrentLanguage = language;
  }
}