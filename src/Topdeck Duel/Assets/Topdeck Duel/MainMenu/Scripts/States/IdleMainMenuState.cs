using Cysharp.Threading.Tasks;
using Project.Common.StateMachine;
using Project.Infrastructure.SceneStates;
using Project.Infrastructure.Ui.Services;

namespace Project.MainMenu.States
{
  public class IdleMainMenuState : State, ISceneState
  {
    private readonly ILoadingScreenController _loadingScreenController;

    public IdleMainMenuState(ILoadingScreenController loadingScreenController)
    {
      _loadingScreenController = loadingScreenController;
    }

    public override UniTask EnterAsync() => 
      UniTask.CompletedTask;

    public override void OnEntered() => 
      _loadingScreenController.Hide();
  }
}