using System;
using Project.Common.Extensions;
using Project.Infrastructure.Services.Log;
using Project.Infrastructure.Ui.Factories;
using Project.Infrastructure.Ui.Windows;

namespace Project.Infrastructure.Ui.Services
{
  public class WindowsController : IWindowsController
  {
    private readonly IWindowStack _windowStack;
    private readonly IUiFactory _uiFactory;

    public WindowsController(IUiFactory uiFactory, IWindowStack windowStack)
    {
      _uiFactory = uiFactory;
      _windowStack = windowStack;

      LogSender.Window.Log("[WindowsController] created");
    }

    public TWindow OpenWindow<TWindow>() where TWindow : Window, new()
    {
      LogSender.Window.Log($"[WindowsController] Open window {typeof(TWindow).Name}");

      if (_windowStack.Count > 0 && _windowStack.Peek() is TWindow)
        throw new InvalidOperationException($"Window {typeof(TWindow)} is already opened");

      TWindow result = _uiFactory.CreateWindow<TWindow>();
      _windowStack.Push(result);
      return result;
    }

    public TWindow OpenWindow<TWindow, TArg>(TArg arg) where TWindow : Window, IWindow<TArg>, new()
    {
      LogSender.Window.Log($"[WindowsController] Open window {typeof(TWindow).Name} with arg {typeof(TArg).Name}");

      if (_windowStack.Count > 0 && _windowStack.Peek() is TWindow)
        throw new InvalidOperationException($"Window {typeof(TWindow)} is already opened");

      TWindow result = _uiFactory.CreateWindow<TWindow, TArg>(arg);
      _windowStack.Push(result);
      return result;
    }

    public bool IsOpened<TWindow>() where TWindow : Window
    {
      return _windowStack.Count > 0 && _windowStack.Peek() is TWindow;
    }

    public void Close(Type window)
    {
      LogSender.Window.Log($"[WindowsController] Close window {window.Name}");
      
      if (window != _windowStack.Peek().GetType())
        throw new InvalidOperationException($"Window {window.Name} is not opened");

      BackWindow();
    }

    public void Cleanup()
    {
      LogSender.Window.Log("Cleanup all windows");

      while (_windowStack.Count > 0)
        BackWindow();

      _windowStack.Clear();
    }

    private void BackWindow()
    {
      Window window = _windowStack.Pop();

      if (window == null)
        return;

      window.TransitionTo(WindowState.Closing);
      window.TransitionTo(WindowState.Closed);
      window.DestroyGameObject();
    }
  }
}