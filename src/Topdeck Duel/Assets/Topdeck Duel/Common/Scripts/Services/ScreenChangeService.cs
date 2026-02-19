using System;
using UnityEngine;
using VContainer.Unity;

namespace Project.Common.Services
{
  public sealed class ScreenChangeService : IInitializable, ITickable, IDisposable, IScreenChangeService
  {
    private const float PollInterval = 0.1f;

    private float _accum;

    public event Action OrientationChanged;
    public event Action ResolutionChanged;
    public event Action AnyChanged;

    public Vector2Int CurrentResolution { get; private set; }
    public ScreenOrientation CurrentOrientation { get; private set; }

    public void Initialize()
    {
      CurrentResolution = new(Screen.width, Screen.height);
      CurrentOrientation = GetEffectiveOrientation();
      _accum = 0f;
    }

    public void Tick()
    {
      if (PollInterval > 0f)
      {
        _accum += Time.unscaledDeltaTime;

        if (_accum < PollInterval)
          return;

        _accum = 0f;
      }

      CheckNow();
    }

    public void Dispose()
    {
      OrientationChanged = null;
      ResolutionChanged = null;
      AnyChanged = null;
    }

    private void CheckNow()
    {
      Vector2Int resNow = new(Screen.width, Screen.height);
      ScreenOrientation oriNow = GetEffectiveOrientation();

      bool resChanged = resNow != CurrentResolution;
      bool oriChanged = oriNow != CurrentOrientation;

      if (resChanged)
      {
        CurrentResolution = resNow;
        ResolutionChanged?.Invoke();
      }

      if (oriChanged)
      {
        CurrentOrientation = oriNow;
        OrientationChanged?.Invoke();
      }

      if (resChanged || oriChanged)
      {
        AnyChanged?.Invoke();
      }
    }

    private static ScreenOrientation GetEffectiveOrientation()
    {
      ScreenOrientation orientation = Screen.orientation;

      if (orientation == ScreenOrientation.AutoRotation)
      {
        switch (Input.deviceOrientation)
        {
          case DeviceOrientation.Portrait: 
            return ScreenOrientation.Portrait;
          case DeviceOrientation.PortraitUpsideDown:
            return ScreenOrientation.PortraitUpsideDown;
          case DeviceOrientation.LandscapeLeft: 
            return ScreenOrientation.LandscapeLeft;
          case DeviceOrientation.LandscapeRight:
            return ScreenOrientation.LandscapeRight;
          default:
            return Screen.width >= Screen.height ? ScreenOrientation.LandscapeLeft : ScreenOrientation.Portrait;
        }
      }

      return orientation;
    }
  }
}