using R3;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Project.Core.R3
{
  public class ClickObservable : MonoBehaviour, IPointerClickHandler, IPointerDownHandler, IDragHandler, IPointerUpHandler
  {
    private readonly Subject<PointerEventData> _onClick = new();
    private readonly Subject<PointerEventData> _onPointerDown = new();
    private readonly Subject<PointerEventData> _onDrag = new();
    private readonly Subject<PointerEventData> _onPointerUp = new();

    public Observable<PointerEventData> OnClickAsObservable() =>
      _onClick;

    public void OnPointerClick(PointerEventData eventData) => 
      _onClick.OnNext(eventData);

    public Observable<PointerEventData> OnPointerDownAsObservable() =>
      _onPointerDown;

    public Observable<PointerEventData> OnDragAsObservable() =>
      _onDrag;

    public Observable<PointerEventData> OnPointerUpAsObservable() =>
      _onPointerUp;

    public void OnPointerDown(PointerEventData eventData) =>
      _onPointerDown.OnNext(eventData);

    public void OnDrag(PointerEventData eventData) =>
      _onDrag.OnNext(eventData);

    public void OnPointerUp(PointerEventData eventData) =>
      _onPointerUp.OnNext(eventData);

    private void OnDestroy()
    {
      _onClick.Dispose();
      _onPointerDown.Dispose();
      _onDrag.Dispose();
      _onPointerUp.Dispose();
    }
  }
}
