using UnityEngine;
using System;
using DG.Tweening;
using Project.Common.Extensions;
using Project.Infrastructure.Ui;
using Project.Infrastructure.Ui.Windows;
using UnityEngine.UI;
using VContainer;

namespace Project.Common.Ui
{
  public sealed class OpenAnimator : MonoBehaviour, IFocusable, IUnfocusable
  {
    [SerializeField] private RectTransform _topContainerRectTransform;
    [SerializeField] private RectTransform _bottomContainerRectTransform;
    [SerializeField] private float _openDurationSeconds = 0.25f;

    [Inject] private IUiRoot _uiRoot;
    
    private Vector2 _topContainerTargetAnchoredPosition;
    private Vector2 _bottomContainerTargetAnchoredPosition;
    private bool _hasCachedTargetAnchoredPositions;
    private Sequence _animationSequence;
    private RectTransform _raycastBlockerRectTransform;

    private void Awake()
    {
      if (_topContainerRectTransform == null)
        throw new ArgumentNullException(nameof(_topContainerRectTransform));

      if (_bottomContainerRectTransform == null)
        throw new ArgumentNullException(nameof(_bottomContainerRectTransform));
    }
    
    public void OnFocus()
    {
      EnsureUiRootIsAssigned();
      CacheTargetAnchoredPositionsIfNeeded();
      KillAnimationSequence(complete: false);
      RemoveRaycastBlocker();
      CreateRaycastBlocker();
      SetStartAnchoredPositions();
      PlayOpenAnimation();
    }

    public void OnUnfocus()
    {
      EnsureUiRootIsAssigned();
      CacheTargetAnchoredPositionsIfNeeded();
      KillAnimationSequence(complete: false);
      RemoveRaycastBlocker();
      CreateRaycastBlocker();
      PlayCloseAnimation();
    }

    private void OnDisable()
    {
      CompleteAnimationsAndCleanup();
    }

    private void OnDestroy()
    {
      CompleteAnimationsAndCleanup();
    }

    private void CacheTargetAnchoredPositions()
    {
      _topContainerTargetAnchoredPosition = _topContainerRectTransform.anchoredPosition;
      _bottomContainerTargetAnchoredPosition = _bottomContainerRectTransform.anchoredPosition;
      _hasCachedTargetAnchoredPositions = true;
    }

    private void CacheTargetAnchoredPositionsIfNeeded()
    {
      if (_hasCachedTargetAnchoredPositions)
        return;

      CacheTargetAnchoredPositions();
    }

    private void SetStartAnchoredPositions()
    {
      Vector2 topStartAnchoredPosition;
      Vector2 bottomStartAnchoredPosition;
      GetStartAnchoredPositions(out topStartAnchoredPosition, out bottomStartAnchoredPosition);

      _topContainerRectTransform.anchoredPosition = topStartAnchoredPosition;
      _bottomContainerRectTransform.anchoredPosition = bottomStartAnchoredPosition;
    }

    private void GetStartAnchoredPositions(out Vector2 topStartAnchoredPosition, out Vector2 bottomStartAnchoredPosition)
    {
      float canvasMoveDistance = GetMoveDistance();
      float topMoveDistance = canvasMoveDistance + _topContainerRectTransform.rect.height;
      float bottomMoveDistance = canvasMoveDistance + _bottomContainerRectTransform.rect.height;

      topStartAnchoredPosition = _topContainerTargetAnchoredPosition + new Vector2(0f, topMoveDistance);
      bottomStartAnchoredPosition = _bottomContainerTargetAnchoredPosition + new Vector2(0f, -bottomMoveDistance);
    }

    private void PlayOpenAnimation()
    {
      if (_openDurationSeconds <= 0f)
      {
        _topContainerRectTransform.anchoredPosition = _topContainerTargetAnchoredPosition;
        _bottomContainerRectTransform.anchoredPosition = _bottomContainerTargetAnchoredPosition;
        RemoveRaycastBlocker();
        return;
      }

      _animationSequence = DOTween.Sequence()
        .SetTarget(this)
        .SetLink(gameObject)
        .OnComplete(OnAnimationComplete)
        .OnKill(OnAnimationKilled);

      _animationSequence.Join(
        _topContainerRectTransform
          .DOAnchorPos(_topContainerTargetAnchoredPosition, _openDurationSeconds)
          .SetEase(Ease.OutCubic)
          .SetTarget(_topContainerRectTransform)
          .SetLink(gameObject)
      );

      _animationSequence.Join(
        _bottomContainerRectTransform
          .DOAnchorPos(_bottomContainerTargetAnchoredPosition, _openDurationSeconds)
          .SetEase(Ease.OutCubic)
          .SetTarget(_bottomContainerRectTransform)
          .SetLink(gameObject)
      );
    }

    private void PlayCloseAnimation()
    {
      Vector2 topStartAnchoredPosition;
      Vector2 bottomStartAnchoredPosition;
      GetStartAnchoredPositions(out topStartAnchoredPosition, out bottomStartAnchoredPosition);

      if (_openDurationSeconds <= 0f)
      {
        _topContainerRectTransform.anchoredPosition = topStartAnchoredPosition;
        _bottomContainerRectTransform.anchoredPosition = bottomStartAnchoredPosition;
        RemoveRaycastBlocker();
        return;
      }

      _animationSequence = DOTween.Sequence()
        .SetTarget(this)
        .SetLink(gameObject)
        .OnComplete(OnAnimationComplete)
        .OnKill(OnAnimationKilled);

      _animationSequence.Join(
        _topContainerRectTransform
          .DOAnchorPos(topStartAnchoredPosition, _openDurationSeconds)
          .SetEase(Ease.InCubic)
          .SetTarget(_topContainerRectTransform)
          .SetLink(gameObject)
      );

      _animationSequence.Join(
        _bottomContainerRectTransform
          .DOAnchorPos(bottomStartAnchoredPosition, _openDurationSeconds)
          .SetEase(Ease.InCubic)
          .SetTarget(_bottomContainerRectTransform)
          .SetLink(gameObject)
      );
    }

    private void OnAnimationComplete()
    {
      RemoveRaycastBlocker();
    }

    private void OnAnimationKilled()
    {
      _animationSequence = null;
      RemoveRaycastBlocker();
    }

    private float GetMoveDistance()
    {
      float canvasHeight = _uiRoot.Canvas.transform.ToRectTransform().rect.height;

      if (canvasHeight <= 0f)
        canvasHeight = Screen.height;

      return canvasHeight;
    }

    private void EnsureUiRootIsAssigned()
    {
      if (_uiRoot == null)
        throw new InvalidOperationException("OpenAnimator requires IUiRoot to be injected before focus events.");
    }

    private void CreateRaycastBlocker()
    {
      Transform parentTransform = transform.parent;

      if (parentTransform == null)
        throw new InvalidOperationException("OpenAnimator requires a parent transform to create a raycast blocker.");

      RectTransform parentRectTransform = parentTransform as RectTransform;

      if (parentRectTransform == null)
        throw new InvalidOperationException("OpenAnimator requires the parent transform to be a RectTransform.");

      GameObject blockerGameObject = new GameObject("OpenAnimator Raycast Blocker", typeof(RectTransform), typeof(Image));
      blockerGameObject.layer = gameObject.layer;
      blockerGameObject.transform.SetParent(parentRectTransform, false);

      int blockerSiblingIndex = transform.GetSiblingIndex() + 1;

      if (blockerSiblingIndex > parentRectTransform.childCount)
        blockerSiblingIndex = parentRectTransform.childCount;

      blockerGameObject.transform.SetSiblingIndex(blockerSiblingIndex);

      _raycastBlockerRectTransform = blockerGameObject.GetComponent<RectTransform>();

      if (_raycastBlockerRectTransform == null)
        throw new InvalidOperationException("Raycast blocker requires a RectTransform.");

      _raycastBlockerRectTransform.anchorMin = Vector2.zero;
      _raycastBlockerRectTransform.anchorMax = Vector2.one;
      _raycastBlockerRectTransform.offsetMin = Vector2.zero;
      _raycastBlockerRectTransform.offsetMax = Vector2.zero;

      Image raycastBlockerImage = blockerGameObject.GetComponent<Image>();
      raycastBlockerImage.color = new Color(0f, 0f, 0f, 0f);
      raycastBlockerImage.raycastTarget = true;
    }

    private void RemoveRaycastBlocker()
    {
      if (_raycastBlockerRectTransform == null)
        return;

      _raycastBlockerRectTransform.DestroyGameObject();
      _raycastBlockerRectTransform = null;
    }

    private void KillAnimationSequence(bool complete)
    {
      if (_animationSequence == null)
        return;

      _animationSequence.Kill(complete);
      _animationSequence = null;
    }

    private void CompleteAnimationsAndCleanup()
    {
      KillAnimationSequence(complete: true);
      RemoveRaycastBlocker();
    }
  }
}
