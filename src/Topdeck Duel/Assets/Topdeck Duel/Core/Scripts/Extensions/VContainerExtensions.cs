using System;
using VContainer;

namespace Project.Core.Extensions
{
  public static class VContainerExtensions
  {
    public static NonLazyBuilder<T> WithNonLazy<T>(this IContainerBuilder builder)
      => new(builder);

    public static LazyBuilder<TInterface> WithLazy<TInterface>(this IContainerBuilder builder)
      => new(builder);

    public readonly struct LazyBuilder<TInterface>
    {
      private readonly IContainerBuilder _builder;

      public LazyBuilder(IContainerBuilder builder) => 
        _builder = builder;

      public RegistrationBuilder Register<T>(Lifetime lifetime) where T : class, TInterface
      {
        _builder.Register(resolver => new Lazy<TInterface>(() => resolver.Resolve<TInterface>()), Lifetime.Transient);
        return _builder.Register<T>(lifetime);
      }
    }
    
    public readonly struct NonLazyBuilder<TInterface>
    {
      private readonly IContainerBuilder _builder;

      public NonLazyBuilder(IContainerBuilder builder) => 
        _builder = builder;

      public RegistrationBuilder Register<T>(Lifetime lifetime) where T : class, TInterface
      {
        _builder.RegisterBuildCallback(resolver => resolver.Resolve<TInterface>());
        return _builder.Register<T>(lifetime);
      }
    }
  }
}