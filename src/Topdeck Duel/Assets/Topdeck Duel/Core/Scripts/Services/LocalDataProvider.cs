using Project.Common.Extensions;
using Project.Core.Models;
using Project.Infrastructure.Services;
using Project.Infrastructure.Services.Audio;
using VContainer.Unity;

namespace Project.Core.Services
{
  public interface ILocalDataProvider
  {
    IAudioSettings AudioSettings { get; }
    void SaveGame();
    void SetAudioVolume(AudioType audioType, float volume);
    void SetAudioMuted(AudioType audioType, bool isMuted);
  }

  public class LocalDataProvider : ILocalDataProvider, IInitializable
  {
    private readonly ISaveLoadService _saveLoadService;
    private readonly ISaveFileFactory _saveFileFactory;
    private readonly IVolumeValidator _volumeValidator;

    private SaveFile _saveFile;

    public IAudioSettings AudioSettings => _saveFile!.AudioSettings;

    public LocalDataProvider(
      ISaveLoadService saveLoadService,
      ISaveFileFactory saveFileFactory,
      IVolumeValidator volumeValidator)
    {
      _saveLoadService = saveLoadService;
      _saveFileFactory = saveFileFactory;
      _volumeValidator = volumeValidator;
    }

    public void Initialize()
    {
      if (_saveLoadService.TryLoad(SavePath.Save, out SaveFile saveFile))
        _saveFile = saveFile;
      else
        _saveFile = _saveFileFactory.CreateEmpty();
    }

    public void SaveGame()
    {
      _saveLoadService.Save(SavePath.Save, _saveFile);
    }

    public void SetAudioVolume(AudioType audioType, float volume)
    {
      _volumeValidator.Validate(volume);

      float currentVolume = _saveFile.AudioSettings.GetVolume(audioType);

      if (currentVolume.Approximately(volume))
        return;

      _saveFile.AudioSettings.SetVolume(audioType, volume);
    }

    public void SetAudioMuted(AudioType audioType, bool isMuted)
    {
      bool currentMuted = _saveFile.AudioSettings.GetIsMuted(audioType);

      if (currentMuted == isMuted)
        return;

      _saveFile.AudioSettings.SetMuted(audioType, isMuted);
    }
  }
}
