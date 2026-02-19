using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Project.Common.Ui
{
  public class PointerDownTextColorBehaviour : BasePointerBehaviour, IPointerDownHandler, IPointerExitHandler
  {
    [SerializeField] private TextMeshProUGUI _textTmp;
    [SerializeField] private Color _defaultColor;
    [SerializeField] private Color _activeColor;

    public void OnPointerDown(PointerEventData eventData)
    {
      if (!IsInteractable)
        return;

      _textTmp.color = _activeColor;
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