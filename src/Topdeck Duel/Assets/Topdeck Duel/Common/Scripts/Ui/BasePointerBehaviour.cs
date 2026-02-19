using UnityEngine;
using UnityEngine.UI;

namespace Project.Common.Ui
{
  public abstract class BasePointerBehaviour : MonoBehaviour
  {
    [SerializeField] protected Button _button;

    protected bool IsInteractable => _button == null || _button.interactable;

    protected virtual void OnEnable()
    {
      if (_button != null)
        _button.onClick.AddListener(ResetState);
    }

    protected virtual void OnDisable()
    {
      if (_button != null)
        _button.onClick.RemoveListener(ResetState);

      ResetState();
    }

    protected abstract void ResetState();
  }
}
