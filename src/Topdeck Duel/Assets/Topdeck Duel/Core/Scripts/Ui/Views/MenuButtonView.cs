using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Project.Core.Ui
{
  public class MenuButtonView : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler
  {
    [SerializeField] private Image _shadow;
    [SerializeField] private Image _front;
    [SerializeField] private float _hoverAdditionalLift = 4f;
    [SerializeField] private float _frontMoveDurationSeconds = 0.08f;

    private RectTransform _shadowRectTransform;
    private RectTransform _frontRectTransform;
    private Vector2 _idleFrontOffsetFromShadow;
    private bool _isPointerOver;
    private bool _isPointerPressed;
    private InteractionState _interactionState;
    private Tween _frontMoveTween;

    private enum InteractionState
    {
      Idle = 0,
      Hover = 1,
      Pressed = 2
    }

    private void Awake()
    {
      if (_shadow == null)
        throw new ArgumentNullException(nameof(_shadow));

      if (_front == null)
        throw new ArgumentNullException(nameof(_front));

      _shadowRectTransform = _shadow.rectTransform;

      if (_shadowRectTransform == null)
        throw new ArgumentNullException(nameof(_shadowRectTransform));

      _frontRectTransform = _front.rectTransform;

      if (_frontRectTransform == null)
        throw new ArgumentNullException(nameof(_frontRectTransform));

      _idleFrontOffsetFromShadow = _frontRectTransform.anchoredPosition - _shadowRectTransform.anchoredPosition;
    }

    private void OnEnable()
    {
      _isPointerOver = false;
      _isPointerPressed = false;
      _interactionState = InteractionState.Idle;
      ApplyInteractionState(_interactionState, false, true);
    }

    private void OnDisable()
    {
      KillFrontMoveTween();
      _isPointerOver = false;
      _isPointerPressed = false;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
      _isPointerOver = true;

      if (_isPointerPressed)
      {
        ApplyInteractionState(InteractionState.Pressed, true, false);
        return;
      }

      ApplyInteractionState(InteractionState.Hover, true, false);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
      _isPointerOver = false;
      _isPointerPressed = false;
      ApplyInteractionState(InteractionState.Idle, true, false);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
      _isPointerPressed = true;
      ApplyInteractionState(InteractionState.Pressed, true, false);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
      _isPointerPressed = false;

      if (_isPointerOver)
      {
        ApplyInteractionState(InteractionState.Hover, true, false);
        return;
      }

      ApplyInteractionState(InteractionState.Idle, true, false);
    }

    private void ApplyInteractionState(InteractionState interactionState, bool shouldAnimate, bool shouldForce)
    {
      if (!shouldForce && _interactionState == interactionState)
        return;

      _interactionState = interactionState;

      if (_interactionState == InteractionState.Idle)
      {
        MoveFrontTo(GetIdleFrontAnchoredPosition(), shouldAnimate);
        return;
      }

      if (_interactionState == InteractionState.Hover)
      {
        MoveFrontTo(GetHoverFrontAnchoredPosition(), shouldAnimate);
        return;
      }

      MoveFrontTo(GetPressedFrontAnchoredPosition(), shouldAnimate);
    }

    private Vector2 GetIdleFrontAnchoredPosition() =>
      _shadowRectTransform.anchoredPosition + _idleFrontOffsetFromShadow;

    private Vector2 GetHoverFrontAnchoredPosition() =>
      _shadowRectTransform.anchoredPosition + _idleFrontOffsetFromShadow + new Vector2(0f, _hoverAdditionalLift);

    private Vector2 GetPressedFrontAnchoredPosition() =>
      _shadowRectTransform.anchoredPosition;

    private void MoveFrontTo(Vector2 targetAnchoredPosition, bool shouldAnimate)
    {
      KillFrontMoveTween();

      if (!shouldAnimate || _frontMoveDurationSeconds <= 0f)
      {
        _frontRectTransform.anchoredPosition = targetAnchoredPosition;
        return;
      }

      _frontMoveTween = _frontRectTransform
        .DOAnchorPos(targetAnchoredPosition, _frontMoveDurationSeconds)
        .SetEase(Ease.OutQuad)
        .SetTarget(_frontRectTransform)
        .SetLink(gameObject)
        .OnComplete(() => _frontMoveTween = null);
    }

    private void KillFrontMoveTween()
    {
      _frontMoveTween?.Kill();
      _frontMoveTween = null;
    }
  }
}