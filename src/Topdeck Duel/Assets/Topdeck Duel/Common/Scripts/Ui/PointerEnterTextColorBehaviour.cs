using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Project.Common.Ui
{
  public class PointerEnterTextColorBehaviour : BasePointerBehaviour, IPointerEnterHandler, IPointerExitHandler
  {
    [SerializeField] private TextMeshProUGUI _textTmp;
    [SerializeField] private Color _defaultColor;
    [SerializeField] private Color _mouseOverColor;

    public void OnPointerEnter(PointerEventData eventData)
    {
      if (!IsInteractable)
        return;

      _textTmp.color = _mouseOverColor;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
      if (!IsInteractable)
        return;

      _textTmp.color = _defaultColor;
    }

    protected override void ResetState()
    {
      if (!IsInteractable)
        return;

      _textTmp.color = _defaultColor;
    }
  }
}