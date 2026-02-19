using UnityEngine;

namespace Project.Infrastructure.Services.Audio
{
  public interface IOncePerFrameSfxPlayer
  {
    void PlayOneShot(AudioClipPath clipPath);
    void PlayOneShot(AudioClipPath clipPath, Vector3 position);
  }
}

