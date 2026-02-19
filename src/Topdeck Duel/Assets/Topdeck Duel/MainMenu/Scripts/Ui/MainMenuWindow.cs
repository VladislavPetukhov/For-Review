using Project.Infrastructure.Ui.Services;
using Project.Infrastructure.Ui.Windows;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Project.MainMenu.Ui
{
  public class MainMenuWindow : Window
  {
    [SerializeField] private Button _startGameButton;
    [SerializeField] private Button _continueGameButton;
    [SerializeField] private Button _settingsButton;
    [SerializeField] private Button _quitButton;

    [Inject] private IWindowsController _windowsController;

    public override void Initialize()
    {
      _settingsButton.onClick.AddListener(OpenSettings);
      _quitButton.onClick.AddListener(Application.Quit);
    }

    public override void Cleanup()
    {
      _settingsButton.onClick.RemoveListener(OpenSettings);
      _quitButton.onClick.RemoveListener(Application.Quit);
    }

    private void OpenSettings() =>
      _windowsController.OpenWindow<SettingsWindow>();
  }
}
