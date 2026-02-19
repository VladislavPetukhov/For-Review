using System;
using System.Collections.Generic;
using System.Runtime.Serialization;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Project.Core.Models
{
  [Serializable]
  public sealed class SaveFile
  {
    public int Version { get; set; }
    public AudioSettings AudioSettings { get; set; }
  }

  public interface IAudioSettings
  {
    IReadOnlyList<AudioSetting> List { get; }
    float GetVolume(AudioType audioType);
    bool GetIsMuted(AudioType audioType);
  }

  [Serializable]
  public sealed class AudioSettings : IAudioSettings
  {
    [JsonExtensionData] private IDictionary<string, JToken> _legacyData;

    public List<AudioSetting> List { get; set; } = new List<AudioSetting>();

    IReadOnlyList<AudioSetting> IAudioSettings.List => List;

    public AudioSettings()
    {
      EnsureDefaults();
    }

    [OnDeserialized]
    private void OnDeserialized(StreamingContext context)
    {
      EnsureDefaults();
      ApplyLegacyData();
    }

    public float GetVolume(AudioType audioType) =>
      GetOrCreateSetting(audioType).Volume;

    public bool GetIsMuted(AudioType audioType) =>
      GetOrCreateSetting(audioType).IsMuted;

    public void SetVolume(AudioType audioType, float volume)
    {
      AudioSetting audioSetting = GetOrCreateSetting(audioType);
      audioSetting.Volume = volume;
    }

    public void SetMuted(AudioType audioType, bool isMuted)
    {
      AudioSetting audioSetting = GetOrCreateSetting(audioType);
      audioSetting.IsMuted = isMuted;
    }

    private void EnsureDefaults()
    {
      if (List == null)
        List = new List<AudioSetting>();

      GetOrCreateSetting(AudioType.Sfx);
      GetOrCreateSetting(AudioType.Music);
      GetOrCreateSetting(AudioType.Ambience);
    }

    private AudioSetting GetOrCreateSetting(AudioType audioType)
    {
      if (audioType == AudioType.None)
        throw new ArgumentOutOfRangeException(nameof(audioType), audioType, "AudioType can not be None");

      AudioSetting audioSetting = List.Find(setting => setting.AudioType == audioType);

      if (audioSetting != null)
        return audioSetting;

      AudioSetting defaultSetting = CreateDefault(audioType);
      List.Add(defaultSetting);
      return defaultSetting;
    }

    private static AudioSetting CreateDefault(AudioType audioType)
    {
      if (audioType == AudioType.Sfx)
        return new AudioSetting { AudioType = audioType, Volume = 0.5f, IsMuted = false };

      if (audioType == AudioType.Music)
        return new AudioSetting { AudioType = audioType, Volume = 0.5f, IsMuted = false };

      if (audioType == AudioType.Ambience)
        return new AudioSetting { AudioType = audioType, Volume = 0.25f, IsMuted = false };

      throw new ArgumentOutOfRangeException(nameof(audioType), audioType, "Unsupported AudioType");
    }

    private void ApplyLegacyData()
    {
      if (_legacyData == null || _legacyData.Count == 0)
        return;

      SetLegacyVolumeIfPresent(AudioType.Sfx, "SfxVolume");
      SetLegacyVolumeIfPresent(AudioType.Music, "MusicVolume");
      SetLegacyVolumeIfPresent(AudioType.Ambience, "AmbienceVolume");

      SetLegacyMutedIfPresent(AudioType.Sfx, "MuteSfx");
      SetLegacyMutedIfPresent(AudioType.Music, "MuteMusic");
      SetLegacyMutedIfPresent(AudioType.Ambience, "MuteAmbience");

      _legacyData = null;
    }

    private void SetLegacyVolumeIfPresent(AudioType audioType, string key)
    {
      if (!_legacyData.TryGetValue(key, out JToken token))
        return;

      float? value = token.ToObject<float?>();

      if (value == null)
        return;

      SetVolume(audioType, value.Value);
    }

    private void SetLegacyMutedIfPresent(AudioType audioType, string key)
    {
      if (!_legacyData.TryGetValue(key, out JToken token))
        return;

      bool? value = token.ToObject<bool?>();

      if (value == null)
        return;

      SetMuted(audioType, value.Value);
    }
  }

  [Serializable]
  public class AudioSetting
  {
    public AudioType AudioType { get; set; }
    public float Volume { get; set; }
    public bool IsMuted { get; set; }
  }

  public enum AudioType
  {
    None = 0,
    Sfx = 1,
    Music = 2,
    Ambience = 3
  }
}
