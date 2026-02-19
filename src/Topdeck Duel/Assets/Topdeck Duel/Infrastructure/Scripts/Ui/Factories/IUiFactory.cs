using Project.Infrastructure.Ui.Windows;

namespace Project.Infrastructure.Ui.Factories
{
  public interface IUiFactory
  {
    TWindow CreateWindow<TWindow>() where TWindow : Window, new();
    TWindow CreateWindow<TWindow, TArg>(TArg arg) where TWindow : Window, IWindow<TArg>, new();
  }
}