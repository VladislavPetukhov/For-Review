using System;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Common.Ui
{
  [RequireComponent(typeof(Image))]
  public sealed class WavyImageEffect : MonoBehaviour
  {
// @formatter:off
    [Header("Hover")]
    [SerializeField] private float _verticalAmplitude = 6f;
    [SerializeField] private float _verticalFrequency = 2f;
    [SerializeField] private float _verticalPhaseOffset;

    [Header("Horizontal Wave")]
    [SerializeField] private bool _enableHorizontalWave;
    [SerializeField] private float _horizontalAmplitude = 2f;
    [SerializeField] private float _horizontalFrequency = 1.5f;
    [SerializeField] private float _horizontalPhaseOffset = 0.3f;

    [Header("Rotation")]
    [SerializeField] private bool _enableRotation;
    [SerializeField] private float _rotationAmplitude = 5f;
    [SerializeField] private float _rotationFrequency = 2f;
    [SerializeField] private float _rotationPhaseOffset = 0.4f;

    [Header("Scale Pulse")]
    [SerializeField] private bool _enableScalePulse;
    [SerializeField] private float _scaleAmplitude = 0.05f;
    [SerializeField] private float _scaleFrequency = 2f;
    [SerializeField] private float _scalePhaseOffset = 0.5f;

    [Header("Shadow")]
    [SerializeField] private bool _enableShadow = true;
    [SerializeField] private bool _animateShadowByHeight = true;
    [SerializeField] private Color _shadowColor = new(0f, 0f, 0f, 0.5f);
    [SerializeField] private Vector2 _shadowOffset = new(0f, -6f);
    [SerializeField] [Range(0f, 1f)] private float _shadowScaleAtMaxHeight = 0.85f;
    [SerializeField] [Range(0f, 1f)] private float _shadowAlphaMultiplierAtMaxHeight = 0.6f;

    [Header("Timing")]
    [SerializeField] private bool _useUnscaledTime = true;
// @formatter:on

    private Image _image;
    private RectTransform _rectTransform;
    private Image _shadowImage;
    private RectTransform _shadowRectTransform;
    private GameObject _shadowObject;
    private bool _isAnimating = true;

    private Vector3 _lastAppliedAnchoredOffset = Vector3.zero;
    private Quaternion _lastAppliedRotation = Quaternion.identity;
    private float _lastAppliedUniformScaleFactor = 1f;

    private Vector3 _baseAnchoredPosition3D;
    private Quaternion _baseLocalRotation;
    private Vector3 _baseLocalScale;

    private Sprite _lastSprite;
    private Material _lastMaterial;
    private Sprite _lastOverrideSprite;
    private Image.Type _lastImageType;
    private bool _lastPreserveAspect;
    private bool _lastUseSpriteMesh;
    private float _lastPixelsPerUnitMultiplier;

    public void SetIsAnimating(bool isAnimating)
    {
      if (_isAnimating == isAnimating)
        return;

      _isAnimating = isAnimating;

      if (!_isAnimating)
        ResetTransformState();
    }

    private void Awake()
    {
      _image = GetComponent<Image>();

      if (_image == null)
        throw new ArgumentNullException(nameof(_image));

      _rectTransform = _image.rectTransform;

      if (_rectTransform == null)
        throw new InvalidOperationException("WavyImageEffect requires a RectTransform.");

      _baseAnchoredPosition3D = _rectTransform.anchoredPosition3D;
      _baseLocalRotation = _rectTransform.localRotation;
      _baseLocalScale = _rectTransform.localScale;

      RebuildShadow();
      CacheShadowSyncState();
    }

    private void OnEnable()
    {
      if (_shadowObject != null)
        _shadowObject.SetActive(_enableShadow);

      ResetTransformState();
    }

    private void OnDisable()
    {
      if (_shadowObject != null)
        _shadowObject.SetActive(false);

      ResetTransformState();
    }

    private void OnDestroy()
    {
      if (_shadowObject != null)
        Destroy(_shadowObject);
    }

    private void LateUpdate()
    {
      if (_image == null || _rectTransform == null)
        return;

      RefreshBaseTransformFromExternalChanges();
      SyncShadowImageIfNeeded();

      if (_isAnimating)
        ApplyHover();

      SyncShadowTransform();
    }

    private void RefreshBaseTransformFromExternalChanges()
    {
      Vector3 currentAnchoredPosition3D = _rectTransform.anchoredPosition3D;
      _baseAnchoredPosition3D = currentAnchoredPosition3D - _lastAppliedAnchoredOffset;

      Quaternion currentLocalRotation = _rectTransform.localRotation;
      _baseLocalRotation = currentLocalRotation * Quaternion.Inverse(_lastAppliedRotation);

      Vector3 currentLocalScale = _rectTransform.localScale;
      float safeLastAppliedUniformScaleFactor = _lastAppliedUniformScaleFactor <= 0f ? 1f : _lastAppliedUniformScaleFactor;
      _baseLocalScale = currentLocalScale / safeLastAppliedUniformScaleFactor;
    }

    private void ResetTransformState()
    {
      if (_rectTransform == null)
        return;

      _lastAppliedAnchoredOffset = Vector3.zero;
      _lastAppliedRotation = Quaternion.identity;
      _lastAppliedUniformScaleFactor = 1f;

      _rectTransform.anchoredPosition3D = _baseAnchoredPosition3D;
      _rectTransform.localRotation = _baseLocalRotation;
      _rectTransform.localScale = _baseLocalScale;
    }

    private void ApplyHover()
    {
      float time = _useUnscaledTime ? Time.unscaledTime : Time.time;
      float verticalOffset = Mathf.Sin(time * _verticalFrequency * Mathf.PI * 2f + _verticalPhaseOffset) * _verticalAmplitude;
      float horizontalOffset = 0f;

      if (_enableHorizontalWave)
        horizontalOffset = Mathf.Sin(time * _horizontalFrequency * Mathf.PI * 2f + _horizontalPhaseOffset) * _horizontalAmplitude;

      Vector3 anchoredOffset = new Vector3(horizontalOffset, verticalOffset, 0f);
      _rectTransform.anchoredPosition3D = _baseAnchoredPosition3D + anchoredOffset;
      _lastAppliedAnchoredOffset = anchoredOffset;

      Quaternion rotation = Quaternion.identity;

      if (_enableRotation)
      {
        float angle = Mathf.Sin(time * _rotationFrequency * Mathf.PI * 2f + _rotationPhaseOffset) * _rotationAmplitude;
        rotation = Quaternion.Euler(0f, 0f, angle);
      }

      _rectTransform.localRotation = _baseLocalRotation * rotation;
      _lastAppliedRotation = rotation;

      float uniformScaleFactor = 1f;

      if (_enableScalePulse)
      {
        uniformScaleFactor = 1f + Mathf.Sin(time * _scaleFrequency * Mathf.PI * 2f + _scalePhaseOffset) * _scaleAmplitude;

        if (uniformScaleFactor <= 0.01f)
          uniformScaleFactor = 0.01f;
      }

      _rectTransform.localScale = _baseLocalScale * uniformScaleFactor;
      _lastAppliedUniformScaleFactor = uniformScaleFactor;
    }

    private void RebuildShadow()
    {
      if (_shadowObject != null)
        Destroy(_shadowObject);

      Transform parentTransform = transform.parent;

      if (parentTransform == null)
        throw new InvalidOperationException("WavyImageEffect requires a parent transform for UI image shadow.");

      _shadowObject = new GameObject("WavyImageShadow", typeof(RectTransform));
      _shadowObject.layer = gameObject.layer;
      _shadowRectTransform = _shadowObject.GetComponent<RectTransform>();
      _shadowRectTransform.SetParent(parentTransform, false);
      _shadowRectTransform.SetSiblingIndex(transform.GetSiblingIndex());

      LayoutElement layoutElement = _shadowObject.AddComponent<LayoutElement>();
      layoutElement.ignoreLayout = true;

      _shadowImage = _shadowObject.AddComponent<Image>();
      _shadowImage.raycastTarget = false;
      _shadowImage.color = _shadowColor;

      CopyImageProperties(_image, _shadowImage);
      SyncShadowTransform();

      _shadowObject.SetActive(_enableShadow);
    }

    private void SyncShadowTransform()
    {
      if (_shadowRectTransform == null || _shadowObject == null)
        return;

      Transform parentTransform = transform.parent;

      if (parentTransform == null)
        throw new InvalidOperationException("WavyImageEffect requires a parent transform for UI image shadow.");

      if (_shadowRectTransform.parent != parentTransform)
        _shadowRectTransform.SetParent(parentTransform, false);

      int desiredSiblingIndex = Math.Max(0, transform.GetSiblingIndex() - 1);
      int currentSiblingIndex = _shadowRectTransform.GetSiblingIndex();

      if (currentSiblingIndex != desiredSiblingIndex)
        _shadowRectTransform.SetSiblingIndex(desiredSiblingIndex);

      CopyRectTransformProperties(_rectTransform, _shadowRectTransform);

      Vector3 shadowAnchoredPosition3D = _baseAnchoredPosition3D;
      shadowAnchoredPosition3D.x += _shadowOffset.x;
      shadowAnchoredPosition3D.y += _shadowOffset.y;
      _shadowRectTransform.anchoredPosition3D = shadowAnchoredPosition3D;

      Quaternion shadowRotation = _baseLocalRotation;
      _shadowRectTransform.localRotation = shadowRotation;

      Vector3 shadowScale = _baseLocalScale;
      float heightNormalized = _animateShadowByHeight ? GetHeightNormalized() : 0f;

      if (_animateShadowByHeight)
        shadowScale *= Mathf.Lerp(1f, _shadowScaleAtMaxHeight, heightNormalized);

      _shadowRectTransform.localScale = shadowScale;

      if (_shadowImage != null)
      {
        Color shadowColor = _shadowColor;

        if (_animateShadowByHeight)
          shadowColor.a *= Mathf.Lerp(1f, _shadowAlphaMultiplierAtMaxHeight, heightNormalized);

        _shadowImage.color = shadowColor;
      }

      if (_shadowObject.activeSelf != _enableShadow)
        _shadowObject.SetActive(_enableShadow);
    }

    private float GetHeightNormalized()
    {
      if (_verticalAmplitude <= 0f)
        return 0f;

      float currentHeight = Mathf.Abs(_lastAppliedAnchoredOffset.y);
      float normalizedHeight = Mathf.Clamp01(currentHeight / _verticalAmplitude);
      return normalizedHeight;
    }

    private static void CopyRectTransformProperties(RectTransform source, RectTransform target)
    {
      target.anchorMin = source.anchorMin;
      target.anchorMax = source.anchorMax;
      target.pivot = source.pivot;
      target.sizeDelta = source.sizeDelta;
    }

    private static void CopyImageProperties(Image source, Image target)
    {
      target.sprite = source.sprite;
      target.overrideSprite = source.overrideSprite;
      target.type = source.type;
      target.preserveAspect = source.preserveAspect;
      target.fillCenter = source.fillCenter;
      target.fillMethod = source.fillMethod;
      target.fillOrigin = source.fillOrigin;
      target.fillAmount = source.fillAmount;
      target.fillClockwise = source.fillClockwise;
      target.material = source.material;
      target.maskable = source.maskable;
      target.useSpriteMesh = source.useSpriteMesh;
      target.pixelsPerUnitMultiplier = source.pixelsPerUnitMultiplier;
    }

    private void CacheShadowSyncState()
    {
      _lastSprite = _image.sprite;
      _lastMaterial = _image.material;
      _lastOverrideSprite = _image.overrideSprite;
      _lastImageType = _image.type;
      _lastPreserveAspect = _image.preserveAspect;
      _lastUseSpriteMesh = _image.useSpriteMesh;
      _lastPixelsPerUnitMultiplier = _image.pixelsPerUnitMultiplier;
    }

    private void SyncShadowImageIfNeeded()
    {
      if (_shadowImage == null || _image == null)
        return;

      bool shouldSync = false;

      if (!ReferenceEquals(_lastSprite, _image.sprite))
        shouldSync = true;

      if (!ReferenceEquals(_lastOverrideSprite, _image.overrideSprite))
        shouldSync = true;

      if (!ReferenceEquals(_lastMaterial, _image.material))
        shouldSync = true;

      if (_lastImageType != _image.type)
        shouldSync = true;

      if (_lastPreserveAspect != _image.preserveAspect)
        shouldSync = true;

      if (_lastUseSpriteMesh != _image.useSpriteMesh)
        shouldSync = true;

      if (!Mathf.Approximately(_lastPixelsPerUnitMultiplier, _image.pixelsPerUnitMultiplier))
        shouldSync = true;

      if (!shouldSync)
        return;

      CopyImageProperties(_image, _shadowImage);
      _shadowImage.raycastTarget = false;
      CacheShadowSyncState();
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
      if (!Application.isPlaying || _image == null)
        return;

      _shadowColor = new Color(_shadowColor.r, _shadowColor.g, _shadowColor.b, _shadowColor.a);

      if (_shadowObject != null)
        _shadowObject.SetActive(_enableShadow);
    }
#endif
  }
}
