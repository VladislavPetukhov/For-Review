using Cysharp.Threading.Tasks;
using Project.Common.StateMachine;
using Project.Infrastructure.Services;
using Project.Infrastructure.Ui.Services;

namespace Project.Infrastructure.ProjectStates.States
{
  public class LoadSceneState : State<string>, IProjectState
  {
    private readonly ISceneLoader _sceneLoader;
    private readonly ILoadingScreenController _loadingScreenController;

    public LoadSceneState(
      ISceneLoader sceneLoader,
      ILoadingScreenController loadingScreenController)
    {
      _sceneLoader = sceneLoader;
      _loadingScreenController = loadingScreenController;
    }
    
    public override async UniTask EnterAsync(string sceneName)
    {
      _loadingScreenController.Show();
      await _sceneLoader.LoadSceneAsync(sceneName);
    }
  }
}