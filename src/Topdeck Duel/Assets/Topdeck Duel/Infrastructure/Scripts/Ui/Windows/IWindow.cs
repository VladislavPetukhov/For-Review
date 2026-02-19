namespace Project.Infrastructure.Ui.Windows
{
  public interface IWindow<TArg>
  {
    void Initialize(TArg arg);
    void UpdateArg(TArg arg);
    TArg CurrentArg { get; }
  }
}