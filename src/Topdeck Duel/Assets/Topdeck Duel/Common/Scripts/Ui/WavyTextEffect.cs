using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Common.Ui
{
  [RequireComponent(typeof(TMP_Text))]
  public sealed class WavyTextEffect : MonoBehaviour
  { 
// @formatter:off
    [Header("Wave Shape")] 
    [SerializeField] private float _amplitude = 5f;
    [SerializeField] private float _frequency = 2f;
    [SerializeField] private float _phaseOffsetPerChar = 0.5f;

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
    [SerializeField] private float _scaleAmplitude = 0.1f;
    [SerializeField] private float _scaleFrequency = 2f;
    [SerializeField] private float _scalePhaseOffset = 0.5f;

    [Header("Color")] 
    [SerializeField] private bool _enableRainbow;
    [SerializeField] private float _rainbowSpeed = 1f;
    [SerializeField] private float _rainbowPhaseOffset = 0.1f;
    [SerializeField] [Range(0f, 1f)] private float _rainbowSaturation = 0.7f;
    [SerializeField] [Range(0f, 1f)] private float _rainbowValue = 1f;

    [Header("Shadow")]
    [SerializeField] private bool _enableShadow = true;
    [SerializeField] private Color _shadowColor = new(0f, 0f, 0f, 0.5f);
    [SerializeField] private Vector2 _shadowOffset = new(0f, -3f);

    [Header("Timing")] 
    [SerializeField] private bool _useUnscaledTime = true;
// @formatter:on

    private TMP_Text _textComponent;
    private TMP_Text _shadowTextComponent;
    private GameObject _shadowObject;
    private RectTransform _shadowRectTransform;
    private bool _isShadowSibling;
    private bool _isAnimating = true;
    private bool _hasTextChanged = true;
    private string _lastText = string.Empty;
    private TMP_MeshInfo[] _cachedMeshInfo;
    private bool _wasRainbowEnabled;

    public void SetIsAnimating(bool isAnimating)
    {
      if (_isAnimating == isAnimating)
        return;

      _isAnimating = isAnimating;

      if (!_isAnimating)
        ResetMeshState();
    }

    private void Awake()
    {
      _textComponent = GetComponent<TMP_Text>();

      if (_textComponent == null)
        throw new ArgumentNullException(nameof(_textComponent));

      RebuildShadow();
    }

    private void OnEnable()
    {
      TMPro_EventManager.TEXT_CHANGED_EVENT.Add(OnTextChanged);

      if (_shadowObject != null)
        _shadowObject.SetActive(_enableShadow);

      _hasTextChanged = true;
    }

    private void OnDisable()
    {
      TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(OnTextChanged);

      if (_textComponent != null)
        _textComponent.ForceMeshUpdate();

      if (_shadowObject != null)
        _shadowObject.SetActive(false);
    }

    private void OnDestroy()
    {
      if (_shadowObject != null)
        Destroy(_shadowObject);
    }

    private void OnTextChanged(UnityEngine.Object obj)
    {
      if (ReferenceEquals(obj, _textComponent))
        _hasTextChanged = true;
    }

    private void LateUpdate()
    {
      if (_textComponent == null)
        return;

      if (_textComponent.havePropertiesChanged)
        _hasTextChanged = true;

      if (_hasTextChanged)
      {
        _textComponent.ForceMeshUpdate();
        SyncShadowText();
        CacheMeshInfo();
        _hasTextChanged = false;
      }

      SyncShadowTransform();

      if (!_isAnimating)
        return;

      ApplyWave();
    }

    private void ResetMeshState()
    {
      if (_textComponent == null)
        return;

      _textComponent.ForceMeshUpdate();
      SyncShadowText();
      CacheMeshInfo();
      _hasTextChanged = false;
      _wasRainbowEnabled = false;
    }

    private void RebuildShadow()
    {
      if (_shadowObject != null)
        Destroy(_shadowObject);

      _shadowObject = new GameObject("WavyTextShadow", typeof(RectTransform));
      _shadowObject.layer = gameObject.layer;
      _shadowRectTransform = _shadowObject.GetComponent<RectTransform>();
      RectTransform sourceRect = _textComponent.rectTransform;

      bool isUserInterfaceText = _textComponent is TextMeshProUGUI;

      if (isUserInterfaceText)
      {
        Transform parentTransform = transform.parent;

        if (parentTransform == null)
          throw new InvalidOperationException("WavyTextEffect requires a parent transform for UI text shadow.");

        _shadowRectTransform.SetParent(parentTransform, false);

        int sourceSiblingIndex = transform.GetSiblingIndex();
        _shadowRectTransform.SetSiblingIndex(sourceSiblingIndex);
        _isShadowSibling = true;

        LayoutElement layoutElement = _shadowObject.AddComponent<LayoutElement>();
        layoutElement.ignoreLayout = true;
      }
      else
      {
        _shadowRectTransform.SetParent(transform, false);
        _isShadowSibling = false;
      }

      CopyRectTransformProperties(sourceRect, _shadowRectTransform);
      UpdateShadowRectPosition(sourceRect, _shadowRectTransform);

      if (_textComponent is TextMeshProUGUI)
        _shadowTextComponent = _shadowObject.AddComponent<TextMeshProUGUI>();
      else
        _shadowTextComponent = _shadowObject.AddComponent<TextMeshPro>();

      CopyTextProperties(_textComponent, _shadowTextComponent);
      _shadowTextComponent.color = _shadowColor;
      _shadowTextComponent.raycastTarget = false;

      _shadowObject.SetActive(_enableShadow);
    }

    private void SyncShadowTransform()
    {
      if (_shadowRectTransform == null || _shadowObject == null)
        return;

      RectTransform sourceRect = _textComponent.rectTransform;

      if (sourceRect == null)
        throw new InvalidOperationException("WavyTextEffect requires a RectTransform.");

      CopyRectTransformProperties(sourceRect, _shadowRectTransform);
      UpdateShadowRectPosition(sourceRect, _shadowRectTransform);

      if (_isShadowSibling)
      {
        Transform parentTransform = transform.parent;

        if (parentTransform == null)
          throw new InvalidOperationException("WavyTextEffect requires a parent transform for UI text shadow.");

        if (_shadowRectTransform.parent != parentTransform)
          _shadowRectTransform.SetParent(parentTransform, false);

        int textSiblingIndex = transform.GetSiblingIndex();
        int shadowSiblingIndex = _shadowRectTransform.GetSiblingIndex();
        int desiredShadowSiblingIndex = shadowSiblingIndex > textSiblingIndex ? textSiblingIndex : Math.Max(0, textSiblingIndex - 1);

        if (shadowSiblingIndex != desiredShadowSiblingIndex)
          _shadowRectTransform.SetSiblingIndex(desiredShadowSiblingIndex);
      }
    }

    private void UpdateShadowRectPosition(RectTransform sourceRect, RectTransform shadowRect)
    {
      Vector3 anchoredPosition = _isShadowSibling ? sourceRect.anchoredPosition3D : Vector3.zero;
      anchoredPosition.x += _shadowOffset.x;
      anchoredPosition.y += _shadowOffset.y;
      shadowRect.anchoredPosition3D = anchoredPosition;
    }

    private static void CopyRectTransformProperties(RectTransform source, RectTransform target)
    {
      target.anchorMin = source.anchorMin;
      target.anchorMax = source.anchorMax;
      target.pivot = source.pivot;
      target.sizeDelta = source.sizeDelta;
      target.localRotation = source.localRotation;
      target.localScale = source.localScale;
    }

    private void SyncShadowText()
    {
      if (_shadowTextComponent == null || !_enableShadow)
        return;

      string currentText = _textComponent.text;

      if (string.Equals(_lastText, currentText, StringComparison.Ordinal))
        return;

      _lastText = currentText;
      _shadowTextComponent.text = currentText;
      CopyTextProperties(_textComponent, _shadowTextComponent);
      _shadowTextComponent.color = _shadowColor;
      _shadowTextComponent.raycastTarget = false;
      _shadowTextComponent.ForceMeshUpdate();
    }

    private static void CopyTextProperties(TMP_Text source, TMP_Text target)
    {
      target.font = source.font;
      target.fontSize = source.fontSize;
      target.fontStyle = source.fontStyle;
      target.alignment = source.alignment;
      target.characterSpacing = source.characterSpacing;
      target.wordSpacing = source.wordSpacing;
      target.lineSpacing = source.lineSpacing;
      target.textWrappingMode = source.textWrappingMode;
      target.overflowMode = source.overflowMode;
    }

    private void CacheMeshInfo()
    {
      _cachedMeshInfo = _textComponent.textInfo.CopyMeshInfoVertexData();
    }

    private void ApplyWave()
    {
      TMP_TextInfo textInfo = _textComponent.textInfo;
      int characterCount = textInfo.characterCount;

      if (characterCount == 0)
        return;

      if (_cachedMeshInfo == null || _cachedMeshInfo.Length != textInfo.meshInfo.Length)
      {
        _textComponent.ForceMeshUpdate();

        textInfo = _textComponent.textInfo;
        CacheMeshInfo();
      }

      if (!_enableRainbow && _wasRainbowEnabled)
      {
        _textComponent.ForceMeshUpdate();

        textInfo = _textComponent.textInfo;
        CacheMeshInfo();
        _wasRainbowEnabled = false;
      }

      float time = _useUnscaledTime ? Time.unscaledTime : Time.time;

      if (_enableRainbow)
        _wasRainbowEnabled = true;

      for (int i = 0; i < characterCount; i++)
      {
        TMP_CharacterInfo charInfo = textInfo.characterInfo[i];

        if (!charInfo.isVisible)
          continue;

        int materialIndex = charInfo.materialReferenceIndex;
        int vertexIndex = charInfo.vertexIndex;

        Vector3[] vertices = textInfo.meshInfo[materialIndex].vertices;
        Color32[] colors = textInfo.meshInfo[materialIndex].colors32;
        Vector3[] cachedVertices = _cachedMeshInfo[materialIndex].vertices;

        for (int j = 0; j < 4; j++)
          vertices[vertexIndex + j] = cachedVertices[vertexIndex + j];

        Vector3 offset = Vector3.zero;
        offset.y = Mathf.Sin(time * _frequency * Mathf.PI * 2f + i * _phaseOffsetPerChar) * _amplitude;

        if (_enableHorizontalWave)
          offset.x = Mathf.Sin(time * _horizontalFrequency * Mathf.PI * 2f + i * _horizontalPhaseOffset) * _horizontalAmplitude;

        if (_enableRotation || _enableScalePulse)
        {
          Vector3 center = (vertices[vertexIndex] + vertices[vertexIndex + 2]) * 0.5f;

          for (int j = 0; j < 4; j++)
            vertices[vertexIndex + j] -= center;

          if (_enableScalePulse)
          {
            float scale = 1f + Mathf.Sin(time * _scaleFrequency * Mathf.PI * 2f + i * _scalePhaseOffset) * _scaleAmplitude;

            for (int j = 0; j < 4; j++)
              vertices[vertexIndex + j] *= scale;
          }

          if (_enableRotation)
          {
            float angle = Mathf.Sin(time * _rotationFrequency * Mathf.PI * 2f + i * _rotationPhaseOffset) * _rotationAmplitude;
            float rad = angle * Mathf.Deg2Rad;
            float cos = Mathf.Cos(rad);
            float sin = Mathf.Sin(rad);

            for (int j = 0; j < 4; j++)
            {
              Vector3 v = vertices[vertexIndex + j];
              vertices[vertexIndex + j] = new Vector3(
                v.x * cos - v.y * sin,
                v.x * sin + v.y * cos,
                v.z);
            }
          }

          for (int j = 0; j < 4; j++)
            vertices[vertexIndex + j] += center;
        }

        for (int j = 0; j < 4; j++)
          vertices[vertexIndex + j] += offset;

        if (_enableRainbow)
        {
          float hue = Mathf.Repeat(time * _rainbowSpeed + i * _rainbowPhaseOffset, 1f);
          Color32 color = Color.HSVToRGB(hue, _rainbowSaturation, _rainbowValue);

          for (int j = 0; j < 4; j++)
            colors[vertexIndex + j] = color;
        }
      }

      for (int i = 0; i < textInfo.meshInfo.Length; i++)
      {
        TMP_MeshInfo meshInfo = textInfo.meshInfo[i];
        meshInfo.mesh.vertices = meshInfo.vertices;
        meshInfo.mesh.colors32 = meshInfo.colors32;
        _textComponent.UpdateGeometry(meshInfo.mesh, i);
      }
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
      if (!Application.isPlaying || _textComponent == null)
        return;

      if (_shadowObject != null)
      {
        _shadowObject.SetActive(_enableShadow);

        if (_shadowRectTransform == null)
          _shadowRectTransform = _shadowObject.GetComponent<RectTransform>();

        if (_shadowRectTransform != null)
          SyncShadowTransform();

        if (_shadowTextComponent != null)
          _shadowTextComponent.color = _shadowColor;
      }
    }
#endif
  }
}
