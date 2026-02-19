using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Infrastructure.Ui.Windows
{
  public class PopupOneButton : Popup
  {
    [SerializeField] private Button _buttonOne;
    [SerializeField] private TextMeshProUGUI _buttonOneTmp;

    public Button ButtonOne => _buttonOne;

    public TextMeshProUGUI ButtonOneTmp => _buttonOneTmp;

    public override void Initialize()
    {
      _buttonOne.onClick.AddListener(() => WindowsController.Close(typeof(PopupOneButton)));
    }

    public override void Cleanup()
    {
      _buttonOne.onClick.RemoveAllListeners();
    }
  }
}