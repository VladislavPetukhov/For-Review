using Cysharp.Threading.Tasks;
using Project.Common.StateMachine;
using Project.Infrastructure.SceneStates;
using Project.Infrastructure.Services;
using Project.Infrastructure.Ui.Factories;
using Project.Infrastructure.Ui.Services;
using VContainer;
using VContainer.Unity;

namespace Project.Infrastructure.Installers
{
  public abstract class SceneLifetimeScope<TEntryState> : LifetimeScope where TEntryState : State, ISceneState
  {
    [Inject] private ISceneStateMachine _sceneStateMachine;
    [Inject] private ICleanupService _cleanupService;

    private void Start()
    {
      _sceneStateMachine.EnterAsync<TEntryState>().Forget();
    }

    protected override void OnDestroy()
    {
      _cleanupService.Cleanup();
      base.OnDestroy();
    }

    protected override void Configure(IContainerBuilder builder)
    {
      BindUi(builder);
      BindStateMachine(builder);
      BindScene(builder);
    }

    protected abstract void BindScene(IContainerBuilder builder);

    private void BindStateMachine(IContainerBuilder builder)
    {
      builder.Register<SceneStateMachine>(Lifetime.Singleton).AsImplementedInterfaces();
      builder.Register<SceneStateFactory>(Lifetime.Singleton).AsImplementedInterfaces();
    }

    private static void BindUi(IContainerBuilder builder)
    {
      builder.Register<WindowStack>(Lifetime.Singleton).AsImplementedInterfaces();
      builder.Register<WindowsController>(Lifetime.Singleton).AsImplementedInterfaces();
      builder.Register<UiFactory>(Lifetime.Singleton).AsImplementedInterfaces();
      builder.Register<Assets>(Lifetime.Singleton).AsImplementedInterfaces();
      builder.Register<WindowBuilder>(Lifetime.Singleton).AsImplementedInterfaces();
      builder.Register<WindowStateHandler>(Lifetime.Singleton).AsImplementedInterfaces();
      builder.Register<CleanupService>(Lifetime.Singleton).AsImplementedInterfaces();
    }
  }
}