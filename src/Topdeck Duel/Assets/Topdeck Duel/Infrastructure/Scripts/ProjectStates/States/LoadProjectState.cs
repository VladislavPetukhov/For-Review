using Cysharp.Threading.Tasks;
using Project.Common.StateMachine;
using Project.Infrastructure.Services;
using Project.Infrastructure.Ui.Services;

namespace Project.Infrastructure.ProjectStates.States
{
  public class LoadProjectState : State, IProjectState
  {
    private readonly ILoadingScreenController _loadingScreenController;
    private readonly IProjectStateMachine _projectStateMachine;

    public LoadProjectState(
      ILoadingScreenController loadingScreenController,
      IProjectStateMachine projectStateMachine)
    {
      _loadingScreenController = loadingScreenController;
      _projectStateMachine = projectStateMachine;
    }

    public override UniTask EnterAsync()
    {
      _loadingScreenController.Show();
      return UniTask.CompletedTask;
    }

    public override void OnEntered()
    {
      _projectStateMachine.EnterAsync<LoadSceneState, string>(SceneName.MainMenu).Forget();
    }
  }
}