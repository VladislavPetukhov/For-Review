using System;
using UnityEngine;

namespace Project.Common.Services
{
  public interface IScreenChangeService
  {
    event Action OrientationChanged;
    event Action ResolutionChanged;
    event Action AnyChanged;
    Vector2Int CurrentResolution { get; }
    ScreenOrientation CurrentOrientation { get; }
  }
}