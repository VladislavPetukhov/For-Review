using Project.Infrastructure.Ui.Services;
using UnityEngine;
using VContainer;

namespace Project.Infrastructure.Ui.Windows
{
  public abstract class Window<TArg> : Window, IWindow<TArg>
  {
    private TArg _currentArg;

    public TArg CurrentArg => _currentArg;

    public virtual void Initialize(TArg arg)
    {
      _currentArg = arg;
      base.Initialize();
    }

    public virtual void UpdateArg(TArg arg)
    {
      _currentArg = arg;
      OnArgUpdated(arg);
    }

    protected virtual void OnArgUpdated(TArg arg)
    {
    }
  }

  public interface IWindow
  {
    void SetState(WindowState state);
    void SetActive(bool isActive);
    void SetAsLastSibling();
    void Focused();
    void Unfocused();
    void Cleanup();
  }

  public abstract class Window : MonoBehaviour, IWindow
  {
    [Inject] protected IWindowsController WindowsController;

    private WindowState _currentState = WindowState.Closed;
    private IWindowStateHandler _stateHandler;

    public bool IsActive => gameObject.activeSelf;
    public WindowState State => _currentState;

    protected virtual void Awake()
    {
      _stateHandler = new WindowStateHandler(this);
    }

    public virtual void Initialize()
    {
    }

    public virtual void OnFocus()
    {
    }

    public virtual void OnUnfocus()
    {
    }

    public virtual void Cleanup()
    {
    }

    public void Focused()
    {
      OnFocus();

      foreach (IFocusable focusable in gameObject.GetComponentsInChildren<IFocusable>())
        focusable.OnFocus();
    }

    public void Unfocused()
    {
      OnUnfocus();

      foreach (IUnfocusable unfocusable in gameObject.GetComponentsInChildren<IUnfocusable>())
        unfocusable.OnUnfocus();
    }

    public void TransitionTo(WindowState newState) =>
      _stateHandler.HandleStateTransition(_currentState, newState);

    public void SetState(WindowState newState) =>
      _currentState = newState;

    public void SetActive(bool isActive) => 
      gameObject.SetActive(isActive);

    public void SetAsLastSibling() => 
      transform.SetAsLastSibling();

    protected void CloseWindow() =>
      WindowsController.Close(GetType());
  }
}