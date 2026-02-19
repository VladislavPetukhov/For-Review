using Cysharp.Threading.Tasks;
using Project.Common.Extensions;
using R3;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Project.Infrastructure.Services.Audio
{
  public class ToggleIsOnAudioEventBehaviour : MonoBehaviour
  {
    [SerializeField] private Toggle _toggle;
    [SerializeField] private AudioClipPath _path;

    [Inject] private IOncePerFrameSfxPlayer _audioPlayer;

    private void Start()
    {
      _toggle
        .targetGraphic
        .OnPointerClickAsObservable()
        .Subscribe(this, static (_, source) => source.Play())
        .AddTo(gameObject.GetCancellationTokenOnDestroy());
    }
    
    private void Play()
    {
      if (_toggle.isOn)
        _audioPlayer.PlayOneShot(_path);
    }
  }
}