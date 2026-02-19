using System.Collections.Generic;
using Project.Infrastructure.Installers;
using VContainer;
using VContainer.Unity;

namespace Project.Infrastructure.Services.Log
{
  public class LogInstaller : Installer
  {
    public override void Configure(IContainerBuilder builder)
    {
#if UNITY_EDITOR
      builder.Register<FileLogWriter>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
      builder.Register<DebugLogWriter>(Lifetime.Singleton).AsSelf();
      builder.Register(GetCompositeLogWriter, Lifetime.Singleton).AsImplementedInterfaces();
#else
      builder.Register<DebugLogWriter>(Lifetime.Singleton).AsImplementedInterfaces();
#endif

      builder.RegisterEntryPoint<LogInitializer>();
    }
    
    private CompositeLogWriter GetCompositeLogWriter(IObjectResolver container)
    {
      FileLogWriter fileLogWriter = container.Resolve<FileLogWriter>();
      DebugLogWriter debugLogWriter = container.Resolve<DebugLogWriter>();

      IReadOnlyList<ILogWriter> logWriters = new List<ILogWriter>
      {
        debugLogWriter,
        fileLogWriter
      };

      return new(logWriters);
    }

    private class LogInitializer : IInitializable
    {
      private readonly ILogWriter _logWriter;

      public LogInitializer(ILogWriter logWriter) => 
        _logWriter = logWriter;

      public void Initialize() => 
        MessageBuilder.Initialize(_logWriter);
    }
  }
}
