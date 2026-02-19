using Project.Infrastructure.Ui.Services;
using TMPro;
using UnityEngine;

namespace Project.Infrastructure.Ui.Windows
{
  public class Popup : Window, IPopup
  {
    [SerializeField] private TextMeshProUGUI _textTmp;

    public TextMeshProUGUI TextTmp => _textTmp;
  }
}