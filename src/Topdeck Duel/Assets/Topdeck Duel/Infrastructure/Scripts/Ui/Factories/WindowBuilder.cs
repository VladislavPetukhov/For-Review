using Project.Infrastructure.Services;
using Project.Infrastructure.Ui.Windows;
using UnityEngine;

namespace Project.Infrastructure.Ui.Factories
{
  public class WindowBuilder : IWindowBuilder
  {
    private readonly IAssets _assets;
    private readonly Transform _uiRoot;

    public WindowBuilder(IAssets assets, IUiRoot uiRoot)
    {
      _assets = assets;
      _uiRoot = uiRoot.Transform;
    }

    public TWindow Build<TWindow>() where TWindow : Window
    {
      TWindow instance = _assets.Instantiate<TWindow>(typeof(TWindow).Name, _uiRoot);
      instance.Initialize();
      return instance;
    }

    public TWindow Build<TWindow, TArg>(TArg arg) where TWindow : Window, IWindow<TArg>
    {
      TWindow instance = _assets.Instantiate<TWindow>(typeof(TWindow).Name, _uiRoot);
      instance.Initialize(arg);
      return instance;
    }
  }
}