using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Common.Ui
{
  public class ToggleObjectsSwitcher : MonoBehaviour
  {
    [SerializeField] private Toggle _toggle;
    [SerializeField] private List<GameObject> _objectsToShow;
    [SerializeField] private List<GameObject> _objectsToHide;
    [SerializeField] private bool _workOnlyIfActive;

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
      if (!isActive && _workOnlyIfActive)
        return;

      foreach (GameObject additionalObject in _objectsToShow)
        additionalObject.SetActive(isActive);

      foreach (GameObject inactiveObject in _objectsToHide)
        inactiveObject.SetActive(!isActive);
    }
  }
}