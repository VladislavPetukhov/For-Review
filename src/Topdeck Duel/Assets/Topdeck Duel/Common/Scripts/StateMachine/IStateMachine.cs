using Cysharp.Threading.Tasks;

namespace Project.Common.StateMachine
{
  public interface IStateMachine<in TBaseState> 
    where TBaseState : IBaseState
  {
    UniTask EnterAsync<TState>() where TState : State, TBaseState;
    UniTask EnterAsync<TState, T>(T arg) where TState : State<T>, TBaseState;
    UniTask EnterAsync<TState, T1, T2>(T1 arg1, T2 arg2) where TState : State<T1, T2>, TBaseState;
    UniTask EnterAsync<TState, T1, T2, T3>(T1 arg1, T2 arg2, T3 arg3) where TState : State<T1, T2, T3>, TBaseState;
    void Cleanup();
  }
}