using UnityEngine;
using VContainer;

namespace Project.Infrastructure.Services.Audio
{
  public class OnStartMusicEvent : MonoBehaviour
  {
    [SerializeField] private AudioClipPath _path;

    [Inject] private IAudioPlayer _audioPlayer;

    private void Start() =>
      _audioPlayer.PlayMusic(_path);

    private void OnDestroy() =>
      _audioPlayer.StopMusic(_path);
  }
}