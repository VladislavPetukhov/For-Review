using Project.Core.Models;

namespace Project.Core.Services
{
  public interface ISaveFileFactory
  {
    SaveFile CreateEmpty();
  }

  public sealed class SaveFileFactory : ISaveFileFactory
  {
    private const int CurrentVersion = 1;

    public SaveFile CreateEmpty()
    {
      return new SaveFile
      {
        Version = CurrentVersion,
        AudioSettings = new AudioSettings()
      };
    }
  }
}
