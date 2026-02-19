using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using CoreAudioType = Project.Core.Models.AudioType;
using Project.Core.Services;
using UnityEngine;
using VContainer;
using Random = UnityEngine.Random;

namespace Project.Infrastructure.Services.Audio
{
  public class UnityAudioPlayer : MonoBehaviour, IAudioPlayer
  {
    [SerializeField] private List<AudioClipData> _audioClips;
    [SerializeField] private float _minDistance = 1f;
    [SerializeField] private float _maxDistance = 100f;
    [SerializeField] private AudioRolloffMode _audioRolloffMode = AudioRolloffMode.Logarithmic;
    [SerializeField] private float _dopplerLevel;
    [SerializeField] private float _spread = 50f;

    [Inject] private ILocalDataProvider _localDataProvider;
    [Inject] private IAudioSourceFactory _audioSourceFactory;

    private readonly Dictionary<AudioClipPath, AudioSource> _musicSources = new();
    private readonly Dictionary<AudioClipPath, AudioSource> _ambienceSources = new();

    private void OnApplicationFocus(bool focus) => 
      AudioListener.pause = !focus;

    public bool IsMusicPlaying(AudioClipPath eventPath) =>
      IsLoopedClipPlaying(_musicSources, eventPath);

    public void PlayMusic(AudioClipPath eventPath) => 
      PlayLoopedClip(_musicSources, eventPath, CoreAudioType.Music);

    public void StopAllMusic() => 
      StopAllLoopedClips(_musicSources);

    public void StopMusic(AudioClipPath eventPath) => 
      StopLoopedClip(_musicSources, eventPath);
    
    public void MuteMusic(bool value)
    {
      SetMuteOnLoopedClips(_musicSources, value);
      _localDataProvider.SetAudioMuted(CoreAudioType.Music, value);
    }
    
    public void SetMusicVolume(float value)
    {
      SetVolumeOnLoopedClips(_musicSources, value);
      _localDataProvider.SetAudioVolume(CoreAudioType.Music, value);
    }

    public bool IsAmbiencePlaying(AudioClipPath eventPath) =>
      IsLoopedClipPlaying(_ambienceSources, eventPath);
    
    public void PlayAmbience(AudioClipPath eventPath) => 
      PlayLoopedClip(_ambienceSources, eventPath, CoreAudioType.Ambience);

    public void StopAllAmbience() => 
      StopAllLoopedClips(_ambienceSources);

    public void StopAmbience(AudioClipPath eventPath) => 
      StopLoopedClip(_ambienceSources, eventPath);
    
    public void MuteAmbience(bool value)
    {
      SetMuteOnLoopedClips(_ambienceSources, value);
      _localDataProvider.SetAudioMuted(CoreAudioType.Ambience, value);
    }

    public void SetAmbienceVolume(float value)
    {
      SetVolumeOnLoopedClips(_ambienceSources, value);
      _localDataProvider.SetAudioVolume(CoreAudioType.Ambience, value);
    }

    public void StopAllAudioEvents()
    {
      StopAllMusic();
      StopAllAmbience();
    }

    public void MuteSfx(bool value) =>
      _localDataProvider.SetAudioMuted(CoreAudioType.Sfx, value);

    public void SetSfxVolume(float value) =>
      _localDataProvider.SetAudioVolume(CoreAudioType.Sfx, value);

    public void PlayOneShot(AudioClipPath clipPath) =>
      PlayOneShot(clipPath, Vector3.zero, 0f);

    public void PlayOneShot(AudioClipPath clipPath, Vector3 position, float spatialBlend = 1f)
    {
      bool isSfxMuted = _localDataProvider.AudioSettings.GetIsMuted(CoreAudioType.Sfx);

      if (isSfxMuted || AudioListener.pause)
        return;

      float sfxVolume = _localDataProvider.AudioSettings.GetVolume(CoreAudioType.Sfx);
      AudioClip randomClip = GetRandomClip(clipPath);

      AudioSource audioSource = _audioSourceFactory.Get();
      audioSource.name = clipPath.ToString();
      audioSource.transform.SetParent(transform);
      audioSource.transform.position = position;
      audioSource.clip = randomClip;
      audioSource.loop = false;
      audioSource.mute = false;
      audioSource.volume = 1f;
      audioSource.spatialBlend = spatialBlend;
      audioSource.minDistance = _minDistance;
      audioSource.maxDistance = _maxDistance;
      audioSource.rolloffMode = _audioRolloffMode;
      audioSource.dopplerLevel = _dopplerLevel;
      audioSource.spread = _spread;

      audioSource.PlayOneShot(randomClip, sfxVolume);

      int clipLengthMilliseconds = Mathf.CeilToInt((randomClip.length + 1f) * 1000f);
      CancellationToken cancellationToken = this.GetCancellationTokenOnDestroy();
      ReleaseOneShotAudioSourceAfterDelayAsync(audioSource, clipLengthMilliseconds, cancellationToken).Forget();
    }

    private bool IsLoopedClipPlaying(Dictionary<AudioClipPath, AudioSource> loopedSources, AudioClipPath clipPath) =>
      loopedSources.ContainsKey(clipPath);

    private void PlayLoopedClip(Dictionary<AudioClipPath, AudioSource> loopedSources, AudioClipPath clipPath, CoreAudioType audioType)
    {
      if (IsLoopedClipPlaying(loopedSources, clipPath))
        return;

      AudioClip randomClip = GetRandomClip(clipPath);

      AudioSource audioSource = _audioSourceFactory.Get();
      audioSource.name = clipPath.ToString();
      audioSource.transform.SetParent(transform);
      audioSource.clip = randomClip;
      audioSource.loop = true;
      audioSource.mute = _localDataProvider.AudioSettings.GetIsMuted(audioType);
      audioSource.volume = _localDataProvider.AudioSettings.GetVolume(audioType);
      audioSource.spatialBlend = 0f;
      audioSource.Play();

      loopedSources[clipPath] = audioSource;
    }

    private void StopAllLoopedClips(Dictionary<AudioClipPath, AudioSource> loopedSources)
    {
      foreach (AudioSource audioSource in loopedSources.Values)
        _audioSourceFactory.Release(audioSource);

      loopedSources.Clear();
    }

    private void StopLoopedClip(Dictionary<AudioClipPath, AudioSource> loopedSources, AudioClipPath clipPath)
    {
      if (!loopedSources.TryGetValue(clipPath, out AudioSource audioSource))
        throw new KeyNotFoundException($"AudioSource for {clipPath} not found");

      _audioSourceFactory.Release(audioSource);
      loopedSources.Remove(clipPath);
    }

    private static void SetMuteOnLoopedClips(Dictionary<AudioClipPath, AudioSource> loopedSources, bool isMuted)
    {
      foreach (AudioSource audioSource in loopedSources.Values)
        audioSource.mute = isMuted;
    }

    private static void SetVolumeOnLoopedClips(Dictionary<AudioClipPath, AudioSource> loopedSources, float volume)
    {
      foreach (AudioSource audioSource in loopedSources.Values)
        audioSource.volume = volume;
    }

    private async UniTask ReleaseOneShotAudioSourceAfterDelayAsync(
      AudioSource audioSource,
      int delayMilliseconds,
      CancellationToken cancellationToken)
    {
      if (delayMilliseconds > 0)
        await UniTask.Delay(delayMilliseconds, true, PlayerLoopTiming.Update, cancellationToken);
      else
        await UniTask.Yield(PlayerLoopTiming.Update);

      _audioSourceFactory.Release(audioSource);
    }

    private AudioClip GetRandomClip(AudioClipPath clipPath)
    {
      AudioClipData audioClip = _audioClips.Find(x => x.Path == clipPath);

      if (audioClip == null)
        throw new KeyNotFoundException($"AudioClip with path {clipPath} not found");

      if (audioClip.Clips == null || audioClip.Clips.Count == 0)
        throw new KeyNotFoundException($"No audio clips found for path {clipPath}");

      return audioClip.Clips[Random.Range(0, audioClip.Clips.Count)];
    }
  }
}
