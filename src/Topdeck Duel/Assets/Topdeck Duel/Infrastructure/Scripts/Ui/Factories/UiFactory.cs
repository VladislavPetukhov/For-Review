using Project.Infrastructure.Ui.Windows;

namespace Project.Infrastructure.Ui.Factories
{
  public class UiFactory : IUiFactory
  {
    private readonly IWindowBuilder _windowBuilder;

    public UiFactory(IWindowBuilder windowBuilder) =>
      _windowBuilder = windowBuilder;

    public TWindow CreateWindow<TWindow>() where TWindow : Window, new() => 
      _windowBuilder.Build<TWindow>();

    public TWindow CreateWindow<TWindow, TArg>(TArg arg)
      where TWindow : Window, IWindow<TArg>, new() =>
      _windowBuilder.Build<TWindow, TArg>(arg);
  }
}