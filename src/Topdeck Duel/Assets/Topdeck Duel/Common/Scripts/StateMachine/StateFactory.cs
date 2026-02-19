using VContainer;

namespace Project.Common.StateMachine
{
  public class StateFactory : IStateFactory
  {
    private readonly IObjectResolver _resolver;

    protected StateFactory(IObjectResolver resolver) => 
      _resolver = resolver;

    public TState Create<TState>() where TState : IBaseState => 
      _resolver.Resolve<TState>();
  }
}