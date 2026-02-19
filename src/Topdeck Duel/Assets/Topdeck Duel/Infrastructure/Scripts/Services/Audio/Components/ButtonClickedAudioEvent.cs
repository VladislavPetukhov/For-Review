using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Project.Infrastructure.Services.Audio
{
  [RequireComponent(typeof(Button))]
  public class ButtonClickedAudioEvent : MonoBehaviour
  {
    [SerializeField] private AudioClipPath _path;

    [Inject] private IOncePerFrameSfxPlayer _audioPlayer;

    private Button _button;

    private void Awake() =>
      _button = GetComponent<Button>();

    private void OnEnable() => 
      _button.onClick.AddListener(PlaySound);

    private void OnDisable() => 
      _button.onClick.RemoveListener(PlaySound);

    private void PlaySound() =>
      _audioPlayer.PlayOneShot(_path);
  }
}