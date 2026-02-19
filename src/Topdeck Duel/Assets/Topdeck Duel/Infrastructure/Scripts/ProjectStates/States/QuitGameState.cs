using Cysharp.Threading.Tasks;
using Project.Common.StateMachine;

namespace Project.Infrastructure.ProjectStates.States
{
  public class QuitGameState : State, IProjectState
  {
    public QuitGameState()
    {
    }

    public override UniTask EnterAsync()
    {
      return UniTask.CompletedTask;
    }
  }
}