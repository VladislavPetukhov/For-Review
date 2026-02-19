using Cysharp.Threading.Tasks;

namespace Project.Common.StateMachine
{
  public interface IState : IBaseState
  {
    UniTask EnterAsync();
  }

  public interface IState<in T> : IBaseState
  {
    UniTask EnterAsync(T args);
  }

  public interface IState<in T1, in T2> : IBaseState
  {
    UniTask EnterAsync(T1 arg1, T2 arg2);
  }

  public interface IState<in T1, in T2, in T3> : IBaseState
  {
    UniTask EnterAsync(T1 arg1, T2 arg2, T3 arg3);
  }

  public interface IBaseState
  {
    void Update();
    void LateUpdate();
    void FixedUpdate();
    void Exit();
    void OnEntered();
  }

  public abstract class State : BaseState, IState
  {
    public virtual UniTask EnterAsync() => 
      UniTask.CompletedTask;
  }

  public abstract class State<T> : BaseState, IState<T>
  {
    public abstract UniTask EnterAsync(T args);
  }

  public abstract class State<T1, T2> : BaseState, IState<T1, T2>
  {
    public abstract UniTask EnterAsync(T1 arg1, T2 arg2);
  }

  public abstract class State<T1, T2, T3> : BaseState, IState<T1, T2, T3>
  {
    public abstract UniTask EnterAsync(T1 arg1, T2 arg2, T3 arg3);
  }

  public abstract class BaseState : IBaseState
  {
    public virtual void Update()
    {
    }

    public virtual void LateUpdate()
    {
    }

    public virtual void FixedUpdate()
    {
    }

    public virtual void Exit()
    {
    }

    public virtual void OnEntered()
    {
      
    }
  }
}