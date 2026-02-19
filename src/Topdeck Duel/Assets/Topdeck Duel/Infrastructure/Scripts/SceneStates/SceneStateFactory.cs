using Project.Common.StateMachine;
using VContainer;

namespace Project.Infrastructure.SceneStates
{
  public class SceneStateFactory : StateFactory, ISceneStateFactory
  {
    protected SceneStateFactory(IObjectResolver resolver) : base(resolver)
    {
    }
  }
}