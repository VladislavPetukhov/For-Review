using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Project.Common.Ui
{
  public class PointerEnterScaleBehaviour : BasePointerBehaviour, IPointerEnterHandler, IPointerExitHandler
  {
    [SerializeField] private Transform _transform;
    [SerializeField] private float _scale;
    [SerializeField] private float _duration;

    public void OnPointerEnter(PointerEventData eventData)
    {
      if (!IsInteractable)
        return;

      _transform.DOScale(_scale, _duration).SetLink(gameObject);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
      if (!IsInteractable)
        return;

      _transform.DOScale(1, _duration).SetLink(gameObject);
    }

    protected override void ResetState()
    {
      if (!IsInteractable)
        return;

      _transform.localScale = Vector3.one;
    }
  }
}