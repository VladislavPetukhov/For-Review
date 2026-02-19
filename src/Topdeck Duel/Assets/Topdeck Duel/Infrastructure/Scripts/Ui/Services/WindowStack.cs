using System;
using System.Collections.Generic;
using Project.Infrastructure.Ui.Windows;

namespace Project.Infrastructure.Ui.Services
{
  public class WindowStack : IWindowStack
  {
    private readonly List<Window> _windows = new();

    public int Count => _windows.Count;

    public void Push(Window window)
    {
      if (window == null)
        throw new ArgumentNullException(nameof(window));

      if (_windows.Count > 0)
      {
        Window topWindow = _windows[^1];
        topWindow.TransitionTo(WindowState.Unfocused);

        if (window is not IPopup)
          topWindow.TransitionTo(WindowState.Hidden);
      }

      _windows.Add(window);
      window.TransitionTo(WindowState.Opening);
      window.TransitionTo(WindowState.Opened);
      window.TransitionTo(WindowState.Focused);
    }

    public Window Pop()
    {
      if (_windows.Count == 0)
        throw new InvalidOperationException("Window stack is empty");

      Window window = _windows[^1];
      _windows.RemoveAt(_windows.Count - 1);

      if (_windows.Count > 0)
      {
        Window topWindow = _windows[^1];

        if (topWindow.State == WindowState.Hidden)
          topWindow.TransitionTo(WindowState.Unfocused);

        topWindow.TransitionTo(WindowState.Focused);
      }

      return window;
    }

    public Window Peek() =>
      _windows.Count > 0 ? _windows[^1] : null;

    public bool Contains(Window window) =>
      _windows.Contains(window);

    public void Clear()
    {
      while (_windows.Count > 0)
        Pop();
    }
  }
}