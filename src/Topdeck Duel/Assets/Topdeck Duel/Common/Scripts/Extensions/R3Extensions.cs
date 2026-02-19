using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using R3;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Project.Common.Extensions
{
  public static class R3Extensions
  {
    public static Observable<PointerEventData> OnPointerClickAsObservable(this Component component)
    {
      if (component == null || component.gameObject == null)
        return Observable.Empty<PointerEventData>();

      if (!component.TryGetComponent(out ObservablePointerClickTrigger trigger))
        trigger = component.gameObject.AddComponent<ObservablePointerClickTrigger>();

      return trigger.OnPointerClickAsObservable();
    }

    public static CancellationTokenRegistration AddTo(this IDisposable disposable, GameObject gameObject)
    {
      CancellationToken cancellationToken = gameObject.GetCancellationTokenOnDestroy();
      return cancellationToken.RegisterWithoutCaptureExecutionContext(DisposeCallback, disposable);

      void DisposeCallback(object state)
      {
        IDisposable disposableState = (IDisposable)state;
        disposableState.Dispose();
      }
    }
  }

  public class ObservablePointerClickTrigger : MonoBehaviour, IPointerClickHandler
  {
    private readonly Subject<PointerEventData> _onPointerClick = new();

    public Observable<PointerEventData> OnPointerClickAsObservable() =>
      _onPointerClick;

    public void OnPointerClick(PointerEventData eventData) =>
      _onPointerClick.OnNext(eventData);

    private void OnDestroy() =>
      _onPointerClick.Dispose();
  }
}