using Project.Infrastructure.Ui.Windows;

namespace Project.Infrastructure.Ui.Factories
{
  public interface IWindowBuilder
  {
    TWindow Build<TWindow>() where TWindow : Window;
    TWindow Build<TWindow, TArg>(TArg arg) where TWindow : Window, IWindow<TArg>;
  }
}