using Project.Common.StateMachine;

namespace Project.Infrastructure.SceneStates
{
  public class SceneStateMachine : StateMachine<ISceneState>, ISceneStateMachine
  {
    public SceneStateMachine(ISceneStateFactory stateFactory) : base(stateFactory)
    {
    }
  }
}