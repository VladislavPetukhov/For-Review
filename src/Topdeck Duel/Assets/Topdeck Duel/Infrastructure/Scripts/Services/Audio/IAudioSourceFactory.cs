using UnityEngine;

namespace Project.Infrastructure.Services.Audio
{
  public interface IAudioSourceFactory
  {
    AudioSource Get();
    void Release(AudioSource audioSource);
  }
}