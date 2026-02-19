using Cysharp.Threading.Tasks;
using Project.Common.StateMachine;
using Project.Infrastructure.SceneStates;
using Project.Infrastructure.Services;
using Project.Infrastructure.Ui.Services;
using Project.MainMenu.Ui;
using UnityEngine;

namespace Project.MainMenu.States
{
  public class LoadMainMenuState : State, ISceneState
  {
    private readonly ISceneStateMachine _sceneStateMachine;
    private readonly IAssets _assets;
    private readonly IWindowsController _windowsController;

    public LoadMainMenuState(
      ISceneStateMachine sceneStateMachine,
      IAssets assets,
      IWindowsController windowsController)
    {
      _sceneStateMachine = sceneStateMachine;
      _assets = assets;
      _windowsController = windowsController;
    }

    public override async UniTask EnterAsync()
    {
      await LoadAssetsAsync();
      _windowsController.OpenWindow<MainMenuWindow>();
    }

    public override void OnEntered()
    {
      _sceneStateMachine.EnterAsync<IdleMainMenuState>().Forget();
    }

    private async UniTask LoadAssetsAsync()
    {
      await _assets.LoadAssetAsync<GameObject>(nameof(MainMenuWindow));
      await _assets.LoadAssetAsync<GameObject>(nameof(SettingsWindow));
    }
  }
}