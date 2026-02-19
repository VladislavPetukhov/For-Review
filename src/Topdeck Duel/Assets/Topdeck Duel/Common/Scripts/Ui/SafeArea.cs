using System;
using Project.Common.Services;
using Project.Infrastructure.Ui;
using UnityEngine;
using VContainer;

namespace Project.Common.Ui
{
  [DisallowMultipleComponent]
  [RequireComponent(typeof(RectTransform))]
  public class SafeArea : MonoBehaviour
  {
    [Flags]
    public enum ApplySides
    {
      None = 0,
      Left = 1 << 0,
      Right = 1 << 1,
      Top = 1 << 2,
      Bottom = 1 << 3,
      All = Left | Right | Top | Bottom
    }

    [Header("What sides of the safe area to apply")]
    public ApplySides applySides = ApplySides.All;

    [Header("Extra padding (in pixels) to add inside safe area")]
    public Vector4 extraPadding = Vector4.zero; // x=L, y=R, z=T, w=B

    [Inject] private IUiRoot _uiRoot;
    [Inject] private IScreenChangeService _screenChangeService;

    private RectTransform _rectTransform;

    private void Awake()
    {
      _rectTransform = GetComponent<RectTransform>();
    }

    private void OnEnable()
    {
      ApplySafeArea();
      _screenChangeService.AnyChanged += ApplySafeArea;
    }
    
    private void OnDisable()
    {
      _screenChangeService.AnyChanged -= ApplySafeArea;
    }

    private Rect GetCurrentSafeArea() => 
      Screen.safeArea;

    private void ApplySafeArea()
    {
      Rect safe = GetCurrentSafeArea();
      Vector2 screen = new(Screen.width, Screen.height);

      Vector2 anchorMin = safe.position;
      Vector2 anchorMax = safe.position + safe.size;

      float padL = extraPadding.x;
      float padR = extraPadding.y;
      float padT = extraPadding.z;
      float padB = extraPadding.w;

      if ((applySides & ApplySides.Left) != 0) anchorMin.x += padL;
      if ((applySides & ApplySides.Right) != 0) anchorMax.x -= padR;
      if ((applySides & ApplySides.Top) != 0) anchorMax.y -= padT;
      if ((applySides & ApplySides.Bottom) != 0) anchorMin.y += padB;

      if ((applySides & ApplySides.Left) == 0) anchorMin.x = 0f;
      if ((applySides & ApplySides.Bottom) == 0) anchorMin.y = 0f;
      if ((applySides & ApplySides.Right) == 0) anchorMax.x = screen.x;
      if ((applySides & ApplySides.Top) == 0) anchorMax.y = screen.y;

      anchorMin.x /= screen.x;
      anchorMin.y /= screen.y;
      anchorMax.x /= screen.x;
      anchorMax.y /= screen.y;

      _rectTransform.anchorMin = anchorMin;
      _rectTransform.anchorMax = anchorMax;
      _rectTransform.offsetMin = Vector2.zero;
      _rectTransform.offsetMax = Vector2.zero;
    }

    private void OnRectTransformDimensionsChange()
    {
      if (enabled && gameObject.activeInHierarchy)
        ApplySafeArea();
    }
  }
}