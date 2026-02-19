using Project.Infrastructure.SceneStates;
using Project.Infrastructure.Services;
using Project.Infrastructure.Services.Lifecycle;

namespace Project.Infrastructure.Ui.Services
{
  public class CleanupService : ICleanupService
  {
    private readonly ISceneStateMachine _sceneStateMachine;
    private readonly IWindowsController _windowsController;
    private readonly IApplicationQuitService _applicationQuitService;
    private readonly IAssets _assets;

    public CleanupService(
      ISceneStateMachine sceneStateMachine,
      IWindowsController windowsController,
      IApplicationQuitService applicationQuitService,
      IAssets assets)
    {
      _sceneStateMachine = sceneStateMachine;
      _windowsController = windowsController;
      _applicationQuitService = applicationQuitService;
      _assets = assets;
    }

    public void Cleanup()
    {
      if (_applicationQuitService.IsApplicationQuit)
        return;

      _sceneStateMachine.Cleanup();
      _windowsController.Cleanup();
      _assets.Cleanup();
    }
  }
}