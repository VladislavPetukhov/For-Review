using Project.Common.StateMachine;
using VContainer;

namespace Project.Infrastructure.ProjectStates
{
  public class ProjectStateFactory : StateFactory, IProjectStateFactory
  {
    protected ProjectStateFactory(IObjectResolver resolver) : base(resolver)
    {
    }
  }
}