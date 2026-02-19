using Project.Common.Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Common.Ui
{
  public class ToggleAdditionalImageBehaviour : MonoBehaviour
  {
    [SerializeField] private Toggle _toggle;
    [SerializeField] private Image _additionalImage;

    private void OnEnable()
    {
      SetActive(_toggle.isOn);

      _toggle.onValueChanged.AddListener(SetActive);
    }

    private void OnDisable() =>
      _toggle.onValueChanged.RemoveListener(SetActive);

    private void SetActive(bool isActive) =>
      _additionalImage.SetActive(isActive);
  }
}