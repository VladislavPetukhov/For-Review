using Project.Common.Extensions;
using Project.Infrastructure.Ui.Windows;

namespace Project.Infrastructure.Ui.Services
{
  public class LoadingScreenController : ILoadingScreenController
  {
    private readonly LoadingScreenWindow _loadingScreenWindow;

    public LoadingScreenController(LoadingScreenWindow loadingScreenWindow)
    {
      _loadingScreenWindow = loadingScreenWindow;
    }

    public void Show()
    {
      _loadingScreenWindow.SetActive(true);
    }

    public void Hide()
    {
      _loadingScreenWindow.SetActive(false);
    }
  }
}