using System;
using System.Collections.Generic;
using Project.Infrastructure.Services.Log;
using Project.Infrastructure.Ui.Windows;

namespace Project.Infrastructure.Ui.Services
{
  public class WindowStateHandler : IWindowStateHandler
  {
    private readonly IWindow _window;
    private readonly Dictionary<(WindowState, WindowState), Action> _transitions;

    public WindowStateHandler(IWindow window)
    {
      _window = window;
      _transitions = new()
      {
        { (WindowState.Closed, WindowState.Opening), StartOpening },
        { (WindowState.Opening, WindowState.Opened), CompleteOpening },
        { (WindowState.Opened, WindowState.Focused), Focus },
        { (WindowState.Focused, WindowState.Unfocused), Unfocus },
        { (WindowState.Unfocused, WindowState.Hidden), Hide },
        { (WindowState.Hidden, WindowState.Unfocused), Show },
        { (WindowState.Unfocused, WindowState.Focused), Focus },
        { (WindowState.Focused, WindowState.Closing), StartClosing },
        { (WindowState.Closing, WindowState.Closed), CompleteClosing }
      };
    }

    public void HandleStateTransition(WindowState currentState, WindowState newState)
    {
      if (_transitions.TryGetValue((currentState, newState), out Action transition))
      {
        transition();
        _window.SetState(newState);
        LogSender.Window.Log($"[{_window.GetType().Name}] Change state from {currentState} to {newState}");
      }
      else
        throw new InvalidOperationException($"Invalid transition from {currentState} to {newState}");
    }

    private void StartOpening() =>
      _window.SetActive(true);

    private void CompleteOpening() =>
      _window.SetAsLastSibling();

    private void Focus() => 
      _window.Focused();

    private void Unfocus() => 
      _window.Unfocused();

    private void Hide() =>
      _window.SetActive(false);

    private void Show() =>
      _window.SetActive(true);

    private void StartClosing() =>
      _window.SetActive(false);

    private void CompleteClosing() =>
      _window.Cleanup();
  }
}