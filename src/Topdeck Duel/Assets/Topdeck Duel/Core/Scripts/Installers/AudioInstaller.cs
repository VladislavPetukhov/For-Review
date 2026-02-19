using Project.Infrastructure.Installers;
using Project.Infrastructure.Services.Audio;
using UnityEngine;
using VContainer;

namespace Project.Core.Installers
{
  public class AudioInstaller : Installer
  {
    [SerializeField] private UnityAudioPlayer _unityAudioPlayer;

    public override void Configure(IContainerBuilder builder)
    {
      builder.RegisterInstance(_unityAudioPlayer).AsImplementedInterfaces();

      builder.Register<AudioSourceFactory>(Lifetime.Singleton).AsImplementedInterfaces();
      builder.Register<OncePerFrameSfxPlayer>(Lifetime.Singleton).AsImplementedInterfaces();
    }
  }
}