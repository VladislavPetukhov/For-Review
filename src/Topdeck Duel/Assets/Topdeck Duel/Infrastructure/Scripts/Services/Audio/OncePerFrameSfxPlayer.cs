using System;
using System.Collections.Generic;
using UnityEngine;

namespace Project.Infrastructure.Services.Audio
{
  public class OncePerFrameSfxPlayer : IOncePerFrameSfxPlayer
  {
    private readonly IAudioPlayer _audioPlayer;
    private readonly ITime _time;
    private readonly Dictionary<AudioClipPath, int> _lastFrameByClipPath;

    public OncePerFrameSfxPlayer(IAudioPlayer audioPlayer, ITime time)
    {
      _audioPlayer = audioPlayer ?? throw new ArgumentNullException(nameof(audioPlayer));
      _time = time ?? throw new ArgumentNullException(nameof(time));
      _lastFrameByClipPath = new();
    }

    public void PlayOneShot(AudioClipPath clipPath)
    {
      int currentFrame = _time.FrameCount;
      bool hasLastFrame = _lastFrameByClipPath.TryGetValue(clipPath, out int lastFrame);

      if (!hasLastFrame || lastFrame != currentFrame)
      {
        _lastFrameByClipPath[clipPath] = currentFrame;
        _audioPlayer.PlayOneShot(clipPath);
      }
    }

    public void PlayOneShot(AudioClipPath clipPath, Vector3 position)
    {
      int currentFrame = _time.FrameCount;
      bool hasLastFrame = _lastFrameByClipPath.TryGetValue(clipPath, out int lastFrame);

      if (!hasLastFrame || lastFrame != currentFrame)
      {
        _lastFrameByClipPath[clipPath] = currentFrame;
        _audioPlayer.PlayOneShot(clipPath, position);
      }
    }
  }
}
