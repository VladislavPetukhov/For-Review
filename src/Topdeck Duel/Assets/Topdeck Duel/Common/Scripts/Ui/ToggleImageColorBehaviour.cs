using UnityEngine;
using UnityEngine.UI;

namespace Project.Common.Ui
{
  public class ToggleImageColorBehaviour : MonoBehaviour
  {
    [SerializeField] private Toggle _toggle;
    [SerializeField] private Color _activeColor;
    [SerializeField] private Color _inactiveColor;
    [SerializeField] private Image _image;

    private void OnEnable()
    {
      SetActive(_toggle.isOn);

      _toggle.onValueChanged.AddListener(SetActive);
    }

    private void OnDisable()
    {
      _toggle.onValueChanged.RemoveListener(SetActive);
    }

    private void SetActive(bool isActive)
    {
      Color color = isActive ? _activeColor : _inactiveColor;
      _image.color = color;
    }
  }
}