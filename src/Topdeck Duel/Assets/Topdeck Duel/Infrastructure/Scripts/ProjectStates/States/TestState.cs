using Cysharp.Threading.Tasks;
using Project.Common.StateMachine;

namespace Project.Infrastructure.ProjectStates.States
{
  public class TestState : State, IProjectState
  {
    public override UniTask EnterAsync()
    {
      return UniTask.CompletedTask;
    }
  }
}