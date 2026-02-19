using Project.Infrastructure.Ui.Windows;
using UnityEngine;
using UnityEngine.UI;

namespace Project.MainMenu.Ui
{
  public class SettingsWindow : Window, IPopup
  {
    [SerializeField] private Button _soundButton;
    [SerializeField] private Button _languageButton;
    [SerializeField] private Button _creditsButton;
    [SerializeField] private Button _backButton;

    public override void Initialize()
    {
      _backButton.onClick.AddListener(CloseWindow);
    }

    public override void Cleanup()
    {
      _backButton.onClick.RemoveListener(CloseWindow);
    }
  }
}