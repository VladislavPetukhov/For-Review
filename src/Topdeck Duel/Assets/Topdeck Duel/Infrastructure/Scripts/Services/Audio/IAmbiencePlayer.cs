namespace Project.Infrastructure.Services.Audio
{
  public interface IAmbiencePlayer
  {
    void SetAmbienceVolume(float volume);
    void MuteAmbience(bool value);
    void PlayAmbience(AudioClipPath eventPath);
    void StopAllAmbience();
    void StopAmbience(AudioClipPath eventPath);
    bool IsAmbiencePlaying(AudioClipPath eventPath);
  }
}