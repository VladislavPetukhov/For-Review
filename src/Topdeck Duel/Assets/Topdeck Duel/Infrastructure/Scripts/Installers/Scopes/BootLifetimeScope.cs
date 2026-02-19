using Project.Infrastructure.ProjectStates;
using Project.Infrastructure.ProjectStates.States;
using VContainer;
using VContainer.Unity;

namespace Project.Infrastructure.Installers
{
  public class BootLifetimeScope : LifetimeScope
  {
    [Inject] private IProjectStateMachine _projectStateMachine;

    private void Start()
    {
      _projectStateMachine.EnterAsync<LoadProjectState>();
    }
  }
}