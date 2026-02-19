using UnityEngine;

namespace Project.Infrastructure.Services.Audio
{
  public class AudioSourceFactory : IAudioSourceFactory
  {
    private readonly ObjectPool<AudioSource> _audioSources = new(CreateMethod, ResetMethod);

    public AudioSource Get() =>
      _audioSources.Get();

    public void Release(AudioSource audioSource)
    {
      if (audioSource)
        _audioSources.Push(audioSource);
    }

    private static void ResetMethod(AudioSource audioSource)
    {
      audioSource.name = "ReleasedAudioSource";
      audioSource.Stop();
      audioSource.clip = null;
      audioSource.transform.position = Vector3.zero;
      audioSource.transform.rotation = Quaternion.identity;
    }

    private static AudioSource CreateMethod()
    {
      GameObject instance = new();
      AudioSource audioSource = instance.AddComponent<AudioSource>();
      return audioSource;
    }
  }
}