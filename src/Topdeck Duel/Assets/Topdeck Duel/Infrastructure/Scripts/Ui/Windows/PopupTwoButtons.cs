using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Project.Infrastructure.Ui.Windows
{
  public class PopupTwoButtons : PopupOneButton
  {
    [SerializeField] private Button _buttonTwo;
    [SerializeField] private TextMeshProUGUI _buttonTwoTmp;

    public Button ButtonTwo => _buttonTwo;

    public TextMeshProUGUI ButtonTwoTmp => _buttonTwoTmp;

    public override void Initialize()
    {
      ButtonOne.onClick.AddListener(() => WindowsController.Close(typeof(PopupTwoButtons)));
      ButtonTwo.onClick.AddListener(() => WindowsController.Close(typeof(PopupTwoButtons)));
    }

    public override void Cleanup()
    {
      ButtonOne.onClick.RemoveAllListeners();
      ButtonTwo.onClick.RemoveAllListeners();
    }
  }
}