using Project.Infrastructure.Ui.Windows;

namespace Project.Infrastructure.Ui.Services
{
  public interface IWindowStack
  {
    void Push(Window window);
    Window Pop();
    Window Peek();
    bool Contains(Window window);
    int Count { get; }
    void Clear();
  }
}