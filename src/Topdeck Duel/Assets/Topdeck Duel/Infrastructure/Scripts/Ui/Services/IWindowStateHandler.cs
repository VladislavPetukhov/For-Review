namespace Project.Infrastructure.Ui.Services
{
  public interface IWindowStateHandler
  {
    void HandleStateTransition(WindowState currentState, WindowState newState);
  }
}