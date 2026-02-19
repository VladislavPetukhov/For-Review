using UnityEngine;
using VContainer;

namespace Project.Infrastructure.Services.Audio
{
  public class OnDestroySoundEvent : MonoBehaviour
  {
    [SerializeField] private AudioClipPath _path;

    [Inject] private IOncePerFrameSfxPlayer _audioPlayer;

    private void OnDestroy()
    {
      if (transform is RectTransform)
        _audioPlayer.PlayOneShot(_path);
      else
        _audioPlayer.PlayOneShot(_path, transform.position);
    }
  }
}