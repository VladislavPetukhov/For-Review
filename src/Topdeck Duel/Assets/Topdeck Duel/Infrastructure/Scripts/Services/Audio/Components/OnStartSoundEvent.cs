using UnityEngine;
using VContainer;

namespace Project.Infrastructure.Services.Audio
{
  public class OnStartSoundEvent : MonoBehaviour
  {
    [SerializeField] private AudioClipPath _path;

    [Inject] private IOncePerFrameSfxPlayer _audioPlayer;

    private void Start() => 
      _audioPlayer.PlayOneShot(_path);
  }
}