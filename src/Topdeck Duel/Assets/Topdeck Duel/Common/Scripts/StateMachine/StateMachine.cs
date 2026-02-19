using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Project.Infrastructure.Services.Log;
using VContainer.Unity;

namespace Project.Common.StateMachine
{
  public abstract class StateMachine<TBaseState> : IStateMachine<TBaseState>,
    ITickable, IFixedTickable, ILateTickable
    where TBaseState : IBaseState
  {
    private readonly IStateFactory _stateFactory;
    private readonly Stack<Func<UniTask>> _transitionStack = new();

    public IBaseState ActiveState { get; private set; }
    protected bool IsTransitioning { get; private set; }

    protected StateMachine(IStateFactory stateFactory) =>
      _stateFactory = stateFactory;

    public UniTask EnterAsync<TState>() where TState : State, TBaseState =>
      EnqueueTransition(async () =>
      {
        TState state = await ChangeState<TState>();
        await state.EnterAsync();
        Activate(state);
      });

    public UniTask EnterAsync<TState, T>(T arg) where TState : State<T>, TBaseState =>
      EnqueueTransition(async () =>
      {
        TState state = await ChangeState<TState>();
        await state.EnterAsync(arg);
        Activate(state);
      });

    public UniTask EnterAsync<TState, T1, T2>(T1 arg1, T2 arg2) where TState : State<T1, T2>, TBaseState =>
      EnqueueTransition(async () =>
      {
        TState state = await ChangeState<TState>();
        await state.EnterAsync(arg1, arg2);
        Activate(state);
      });

    public UniTask EnterAsync<TState, T1, T2, T3>(T1 arg1, T2 arg2, T3 arg3) where TState : State<T1, T2, T3>, TBaseState =>
      EnqueueTransition(async () =>
      {
        TState state = await ChangeState<TState>();
        await state.EnterAsync(arg1, arg2, arg3);
        Activate(state);
      });
    
    public void Cleanup()
    {
      ActiveState?.Exit();
      ActiveState = null;
    }

    public void Tick()
    {
      if (IsTransitioning)
        return;

      ActiveState?.Update();
    }

    public void FixedTick()
    {
      if (IsTransitioning)
        return;

      ActiveState?.FixedUpdate();
    }

    public void LateTick()
    {
      if (IsTransitioning)
        return;

      ActiveState?.LateUpdate();
    }

    private UniTask EnqueueTransition(Func<UniTask> transition)
    {
      UniTaskCompletionSource completionSource = new();

      _transitionStack.Push(async () =>
      {
        try
        {
          await transition();
        }
        finally
        {
          completionSource.TrySetResult();
        }
      });

      if (!IsTransitioning)
        _ = ProcessTransitions();

      return completionSource.Task;
    }

    private async UniTaskVoid ProcessTransitions()
    {
      IsTransitioning = true;

      while (_transitionStack.Count > 0)
      {
        Func<UniTask> next = _transitionStack.Pop();
        await next();
      }

      IsTransitioning = false;
    }

    private void Activate(IBaseState state)
    {
      ActiveState = state;
      ActiveState.OnEntered();
      
      LogSender.StateMachine.Log($"State entered: {state.GetType().Name}");
    }

    private async UniTask<TState> ChangeState<TState>() where TState : BaseState
    {
      IBaseState previousState = ActiveState;
      ActiveState = null;

      if (previousState?.GetType() == GetType())
        throw new InvalidOperationException($"Cannot change state to the same type: {typeof(TState).Name}");

      LogSender.StateMachine.Log($"{previousState?.GetType().Name ?? "None"} -> {typeof(TState).Name}");

      await UniTask.WaitForEndOfFrame();

      previousState?.Exit();

      return _stateFactory.Create<TState>();
    }
  }
}