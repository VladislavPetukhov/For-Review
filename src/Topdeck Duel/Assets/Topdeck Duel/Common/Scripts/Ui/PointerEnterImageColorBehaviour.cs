using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Project.Common.Ui
{
  public class PointerEnterImageColorBehaviour : BasePointerBehaviour, IPointerEnterHandler, IPointerExitHandler
  {
    [SerializeField] private Image _image;
    [SerializeField] private Color _defaultColor;
    [SerializeField] private Color _mouseOverColor;

    public void OnPointerEnter(PointerEventData eventData)
    {
      if (!IsInteractable)
        return;

      _image.color = _mouseOverColor;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
      if (!IsInteractable)
        return;

      _image.color = _defaultColor;
    }

    protected override void ResetState()
    {
      if (!IsInteractable)
        return;

      _image.color = _defaultColor;
    }
  }
}