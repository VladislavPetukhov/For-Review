using R3;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Project.Infrastructure.Installers
{
  public class RootLifetimeScope : LifetimeScope
  {
    protected override void Configure(IContainerBuilder builder)
    {
      ObservableSystem.RegisterUnhandledExceptionHandler(Debug.LogException);

      foreach (Installer installer in gameObject.GetComponents<Installer>()) 
        installer.Configure(builder);
    }
  }
}
