using System;
using Project.Infrastructure.Ui.Windows;

namespace Project.Infrastructure.Ui.Services
{
  public interface IWindowsController
  {
    TWindow OpenWindow<TWindow>() where TWindow : Window, new();
    TWindow OpenWindow<TWindow, TArg>(TArg arg) where TWindow : Window, IWindow<TArg>, new();
    void Cleanup();
    bool IsOpened<TWindow>() where TWindow : Window;
    void Close(Type window);
  }
}