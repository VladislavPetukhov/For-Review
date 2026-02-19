using UnityEngine;
using UnityEngine.EventSystems;
using VContainer;

namespace Project.Infrastructure.Services.Audio
{
  public class ComponentPointerEnterAudioEvent : MonoBehaviour, IPointerEnterHandler
  {
    [SerializeField] private AudioClipPath _path;

    [Inject] private IOncePerFrameSfxPlayer _audioPlayer;
    
    public void OnPointerEnter(PointerEventData eventData) => 
      _audioPlayer.PlayOneShot(_path);
  }
}