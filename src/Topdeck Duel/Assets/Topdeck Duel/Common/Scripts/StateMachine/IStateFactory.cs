namespace Project.Common.StateMachine
{
  public interface IStateFactory
  {
    TState Create<TState>() where TState : IBaseState;
  }
}