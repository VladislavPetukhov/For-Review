using Project.Infrastructure.Installers;
using Project.MainMenu.States;
using VContainer;

namespace Project.MainMenu
{
  public class MainMenuLifetimeScope : SceneLifetimeScope<LoadMainMenuState>
  {
    protected override void BindScene(IContainerBuilder builder)
    {
      builder.Register<LoadMainMenuState>(Lifetime.Singleton).AsSelf();
      builder.Register<IdleMainMenuState>(Lifetime.Singleton).AsSelf();
    }
  }
}
