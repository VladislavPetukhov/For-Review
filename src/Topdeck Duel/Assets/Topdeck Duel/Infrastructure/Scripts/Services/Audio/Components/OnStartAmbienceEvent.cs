using UnityEngine;
using VContainer;

namespace Project.Infrastructure.Services.Audio
{
  public class OnStartAmbienceEvent : MonoBehaviour
  {
    [SerializeField] private AudioClipPath _path;

    [Inject] private IAudioPlayer _audioPlayer;

    private void Start() =>
      _audioPlayer.PlayAmbience(_path);

    private void OnDestroy() =>
      _audioPlayer.StopAmbience(_path);
  }
}