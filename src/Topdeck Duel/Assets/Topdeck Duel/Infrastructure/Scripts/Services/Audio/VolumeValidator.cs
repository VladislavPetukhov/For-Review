using System;

namespace Project.Infrastructure.Services.Audio
{
  public sealed class VolumeValidator : IVolumeValidator
  {
    private const float MinVolume = 0f;
    private const float MaxVolume = 1f;

    public void Validate(float volume)
    {
      if (volume < MinVolume || volume > MaxVolume)
        throw new ArgumentOutOfRangeException(nameof(volume), $"Volume must be between {MinVolume} and {MaxVolume}.");
    }
  }
}