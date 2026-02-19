using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using FluentAssertions;
using Moq;
using NSubstitute;
using Project.Core.Services;
using Project.Infrastructure.Services.Audio;
using UnityEngine;
using UnityEngine.TestTools;
using AudioSettings = Project.Core.Models.AudioSettings;
using CoreAudioType = Project.Core.Models.AudioType;
using Object = UnityEngine.Object;

namespace Tests.PlayMode
{
  public class UnityAudioPlayerPlayOneShotReleaseTests
  {
    [UnityTest]
    public IEnumerator PlayOneShot_ReleasesAudioSourceAfterClipLength()
    {
      GameObject audioPlayerGameObject = new GameObject("UnityAudioPlayerTest");
      UnityAudioPlayer unityAudioPlayer = audioPlayerGameObject.AddComponent<UnityAudioPlayer>();

      int getCallCount = 0;
      int releaseCallCount = 0;

      Mock<IAudioSourceFactory> audioSourceFactory = new Mock<IAudioSourceFactory>();
      audioSourceFactory
        .Setup(factory => factory.Get())
        .Returns(() =>
        {
          getCallCount++;

          GameObject audioSourceGameObject = new GameObject("TestAudioSource");
          AudioSource audioSource = audioSourceGameObject.AddComponent<AudioSource>();
          return audioSource;
        });
      audioSourceFactory
        .Setup(factory => factory.Release(It.IsAny<AudioSource>()))
        .Callback<AudioSource>(audioSource =>
        {
          releaseCallCount++;

          if (audioSource)
            Object.Destroy(audioSource.gameObject);
        });

      ILocalDataProvider localDataProvider = Substitute.For<ILocalDataProvider>();
      AudioSettings audioSettings = new AudioSettings();
      audioSettings.SetVolume(CoreAudioType.Sfx, 0.5f);
      audioSettings.SetVolume(CoreAudioType.Music, 0.5f);
      audioSettings.SetVolume(CoreAudioType.Ambience, 0.25f);
      localDataProvider.AudioSettings.Returns(audioSettings);

      AudioClip audioClip = AudioClip.Create("TestClip", 4410, 1, 44100, false);

      AudioClipData audioClipData = new AudioClipData();
      audioClipData.Path = AudioClipPath.ButtonClick;
      audioClipData.Clips = new List<AudioClip>();
      audioClipData.Clips.Add(audioClip);

      List<AudioClipData> audioClips = new List<AudioClipData>();
      audioClips.Add(audioClipData);

      SetPrivateField(unityAudioPlayer, "_audioClips", audioClips);
      SetPrivateField(unityAudioPlayer, "_audioSourceFactory", audioSourceFactory.Object);
      SetPrivateField(unityAudioPlayer, "_localDataProvider", localDataProvider);

      unityAudioPlayer.PlayOneShot(AudioClipPath.ButtonClick);

      yield return new WaitForSecondsRealtime(0.2f);

      getCallCount.Should().Be(1);
      releaseCallCount.Should().Be(1);

      Object.Destroy(audioPlayerGameObject);
    }

    private static void SetPrivateField<TField>(object instance, string fieldName, TField value)
    {
      FieldInfo fieldInfo = instance
        .GetType()
        .GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);

      if (fieldInfo == null)
        throw new MissingFieldException(instance.GetType().FullName, fieldName);

      fieldInfo.SetValue(instance, value);
    }
  }
}
