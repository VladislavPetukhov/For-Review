using System;
using UnityEngine;
using VContainer;

namespace Project.Infrastructure.Services.Audio
{
  public class OnEnableSoundEvent : MonoBehaviour
  {
    [SerializeField] private AudioClipPath _path;

    [Inject] private IOncePerFrameSfxPlayer _audioPlayer;

    [Inject]
    public void Construct(IOncePerFrameSfxPlayer audioPlayer) =>
      _audioPlayer = audioPlayer ?? throw new ArgumentNullException(nameof(audioPlayer));

    private void OnEnable() => 
      _audioPlayer?.PlayOneShot(_path);

    private void Start() => 
      _audioPlayer.PlayOneShot(_path);
  }
}