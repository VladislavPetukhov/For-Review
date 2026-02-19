using Project.Infrastructure.ProjectStates;
using Project.Infrastructure.ProjectStates.States;
using Project.Infrastructure.Services;
using Project.Infrastructure.Services.Audio;
using Project.Infrastructure.Services.Json;
using Project.Infrastructure.Services.Lifecycle;
using Project.Infrastructure.Ui;
using Project.Infrastructure.Ui.Services;
using Project.Infrastructure.Ui.Windows;
using UnityEngine;
using VContainer;

namespace Project.Infrastructure.Installers
{
  public class ProjectInstaller : Installer
  {
    [SerializeField] private UiRoot _uiRoot;
    [SerializeField] private Camera _camera;
    [SerializeField] private LoadingScreenWindow _loadingScreenWindow;
    
    public override void Configure(IContainerBuilder builder)
    {
      BindServices(builder);
      BindProject(builder);
      BindOther(builder);
    }

    private void BindProject(IContainerBuilder builder)
    {
      builder.Register<ProjectStateFactory>(Lifetime.Singleton).AsImplementedInterfaces();
      builder.Register<ProjectStateMachine>(Lifetime.Singleton).AsImplementedInterfaces();

      builder.Register<LoadProjectState>(Lifetime.Singleton).AsSelf();
      builder.Register<LoadSceneState>(Lifetime.Singleton).AsSelf();
      builder.Register<QuitGameState>(Lifetime.Singleton).AsSelf();
      builder.Register<TestState>(Lifetime.Singleton).AsSelf();
    }

    private void BindServices(IContainerBuilder builder)
    {
      builder.Register<SceneLoader>(Lifetime.Singleton).AsImplementedInterfaces();
      builder.Register<UnityInput>(Lifetime.Singleton).AsImplementedInterfaces();
      builder.Register<UnityRandom>(Lifetime.Singleton).AsImplementedInterfaces();
      builder.Register<UnityTime>(Lifetime.Singleton).AsImplementedInterfaces();
      builder.Register<FileSaveLoadService>(Lifetime.Singleton).AsImplementedInterfaces();
      builder.Register<NewtonsoftJsonSerializer>(Lifetime.Singleton).AsImplementedInterfaces();
      builder.Register<LocalizationProvider>(Lifetime.Singleton).AsImplementedInterfaces();
      builder.Register<CursorController>(Lifetime.Singleton).AsImplementedInterfaces();
      builder.Register<UnityPhysics2D>(Lifetime.Singleton).AsImplementedInterfaces();
      builder.Register<IdentifierService>(Lifetime.Singleton).AsImplementedInterfaces();
      builder.Register<LoadingScreenController>(Lifetime.Singleton).AsImplementedInterfaces();
      builder.Register<VolumeValidator>(Lifetime.Singleton).AsImplementedInterfaces();
      builder.Register<ApplicationQuitService>(Lifetime.Singleton).AsImplementedInterfaces();
    }

    private void BindOther(IContainerBuilder builder)
    {
      builder.RegisterInstance(_camera).AsSelf();
      builder.RegisterInstance(_loadingScreenWindow).AsSelf();
      builder.RegisterInstance(_uiRoot).AsImplementedInterfaces();
    }
  }
}