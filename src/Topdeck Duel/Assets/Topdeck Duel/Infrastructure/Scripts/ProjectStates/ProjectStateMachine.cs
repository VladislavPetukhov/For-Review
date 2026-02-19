using Project.Common.StateMachine;

namespace Project.Infrastructure.ProjectStates
{
  public class ProjectStateMachine : StateMachine<IProjectState>, IProjectStateMachine
  {
    public ProjectStateMachine(IProjectStateFactory stateFactory) : base(stateFactory)
    {
    }
  }
}