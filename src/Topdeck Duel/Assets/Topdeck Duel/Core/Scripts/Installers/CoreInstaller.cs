using Project.Common.Services;
using Project.Core.Services;
using Project.Infrastructure.Installers;
using VContainer;

namespace Project.Core.Installers
{
  public class CoreInstaller : Installer
  {
    public override void Configure(IContainerBuilder builder)
    {
      BindServices(builder);
      BindConfigs(builder);
    }

    private void BindConfigs(IContainerBuilder builder)
    {
    }

    private void BindServices(IContainerBuilder builder)
    {
      builder.Register<LocalDataProvider>(Lifetime.Singleton).AsImplementedInterfaces();
      builder.Register<SaveFileFactory>(Lifetime.Singleton).AsImplementedInterfaces();
      builder.Register<ScreenChangeService>(Lifetime.Singleton).AsImplementedInterfaces();
    }
  }
}
