using UnityEngine;

namespace Project.Infrastructure.Services.Audio
{
  public interface ISfxPlayer
  {
    void PlayOneShot(AudioClipPath clipPath);
    void PlayOneShot(AudioClipPath clipPath, Vector3 position, float spatialBlend = 1f);
    void MuteSfx(bool value);
    void SetSfxVolume(float value);
  }
}

