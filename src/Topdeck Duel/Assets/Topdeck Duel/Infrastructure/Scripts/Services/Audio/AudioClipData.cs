using System;
using System.Collections.Generic;
using UnityEngine;

namespace Project.Infrastructure.Services.Audio
{
  [Serializable]
  public class AudioClipData
  {
    public AudioClipPath Path;
    public List<AudioClip> Clips;
  }
}