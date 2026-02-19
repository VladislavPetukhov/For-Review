using Cysharp.Threading.Tasks;
using Project.Common.Extensions;
using R3;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Project.Infrastructure.Services.Audio
{
  public class ImageOnPointerClickAudioEventBehaviour : MonoBehaviour
  {
    [SerializeField] private Image _image;
    [SerializeField] private AudioClipPath _path;

    [Inject] private IOncePerFrameSfxPlayer _audioPlayer;

    private void Start()
    {
      _image
        .OnPointerClickAsObservable()
        .Subscribe(this, static (_, source) => source.Play())
        .AddTo(gameObject.GetCancellationTokenOnDestroy());
    }

    private void Play() =>
      _audioPlayer.PlayOneShot(_path);
  }
}