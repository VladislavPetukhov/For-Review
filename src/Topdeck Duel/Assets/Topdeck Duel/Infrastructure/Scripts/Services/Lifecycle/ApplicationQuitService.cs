using System;
using UnityEngine;
using VContainer.Unity;

namespace Project.Infrastructure.Services.Lifecycle
{
  public interface IApplicationQuitService
  {
    bool IsApplicationQuit { get; }
  }

  public class ApplicationQuitService : IApplicationQuitService, IInitializable, IDisposable
  {
    public bool IsApplicationQuit { get; private set; }

    public void Initialize() =>
      Application.quitting += OnApplicationQuitting;

    public void Dispose() =>
      Application.quitting -= OnApplicationQuitting;

    private void OnApplicationQuitting() =>
      IsApplicationQuit = true;
  }
}