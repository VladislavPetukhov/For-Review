using System;
using FluentAssertions;
using NSubstitute;
using NUnit.Framework;
using Project.Infrastructure.Services.Log;
using Project.Infrastructure.Ui.Services;
using Project.Infrastructure.Ui.Windows;

namespace Tests.EditMode
{
  public class WindowStateHandlerTests
  {
    private IWindow _window;
    private WindowStateHandler _windowStateHandler;
    private ILogWriter _logWriter;

    [SetUp]
    public void SetUp()
    {
      _window = Substitute.For<IWindow>();
      _windowStateHandler = new WindowStateHandler(_window);
      _logWriter = Substitute.For<ILogWriter>();
      MessageBuilder.Initialize(_logWriter);
    }

    [Test]
    public void HandleStateTransition_ClosedToOpening_ActivatesAndSetsState()
    {
      Action action = () => _windowStateHandler.HandleStateTransition(WindowState.Closed, WindowState.Opening);

      action.Should().NotThrow();
      _window.Received(1).SetActive(true);
      _window.Received(1).SetState(WindowState.Opening);
    }

    [Test]
    public void HandleStateTransition_OpeningToOpened_SetsAsLastSiblingAndSetsState()
    {
      Action action = () => _windowStateHandler.HandleStateTransition(WindowState.Opening, WindowState.Opened);

      action.Should().NotThrow();
      _window.Received(1).SetAsLastSibling();
      _window.Received(1).SetState(WindowState.Opened);
    }

    [Test]
    public void HandleStateTransition_OpenedToFocused_FocusesAndSetsState()
    {
      Action action = () => _windowStateHandler.HandleStateTransition(WindowState.Opened, WindowState.Focused);

      action.Should().NotThrow();
      _window.Received(1).Focused();
      _window.Received(1).SetState(WindowState.Focused);
    }

    [Test]
    public void HandleStateTransition_FocusedToUnfocused_UnfocusesAndSetsState()
    {
      Action action = () => _windowStateHandler.HandleStateTransition(WindowState.Focused, WindowState.Unfocused);

      action.Should().NotThrow();
      _window.Received(1).Unfocused();
      _window.Received(1).SetState(WindowState.Unfocused);
    }

    [Test]
    public void HandleStateTransition_UnfocusedToHidden_DeactivatesAndSetsState()
    {
      Action action = () => _windowStateHandler.HandleStateTransition(WindowState.Unfocused, WindowState.Hidden);

      action.Should().NotThrow();
      _window.Received(1).SetActive(false);
      _window.Received(1).SetState(WindowState.Hidden);
    }

    [Test]
    public void HandleStateTransition_HiddenToUnfocused_ActivatesAndSetsState()
    {
      Action action = () => _windowStateHandler.HandleStateTransition(WindowState.Hidden, WindowState.Unfocused);

      action.Should().NotThrow();
      _window.Received(1).SetActive(true);
      _window.Received(1).SetState(WindowState.Unfocused);
    }

    [Test]
    public void HandleStateTransition_UnfocusedToFocused_FocusesAndSetsState()
    {
      Action action = () => _windowStateHandler.HandleStateTransition(WindowState.Unfocused, WindowState.Focused);

      action.Should().NotThrow();
      _window.Received(1).Focused();
      _window.Received(1).SetState(WindowState.Focused);
    }

    [Test]
    public void HandleStateTransition_FocusedToClosing_DeactivatesAndSetsState()
    {
      Action action = () => _windowStateHandler.HandleStateTransition(WindowState.Focused, WindowState.Closing);

      action.Should().NotThrow();
      _window.Received(1).SetActive(false);
      _window.Received(1).SetState(WindowState.Closing);
    }

    [Test]
    public void HandleStateTransition_ClosingToClosed_CleansUpAndSetsState()
    {
      Action action = () => _windowStateHandler.HandleStateTransition(WindowState.Closing, WindowState.Closed);

      action.Should().NotThrow();
      _window.Received(1).Cleanup();
      _window.Received(1).SetState(WindowState.Closed);
    }

    [Test]
    public void HandleStateTransition_InvalidTransition_Throws()
    {
      Action action = () => _windowStateHandler.HandleStateTransition(WindowState.Opened, WindowState.Opening);

      action.Should().Throw<InvalidOperationException>();
      _window.DidNotReceive().SetState(Arg.Any<WindowState>());
    }
  }
}
