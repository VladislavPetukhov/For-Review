using Project.Common.StateMachine;

namespace Project.Infrastructure.ProjectStates
{
  public interface IProjectStateMachine : IStateMachine<IProjectState>
  { 
  }
}