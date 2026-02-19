namespace Project.Infrastructure.Services.Audio
{
  public interface IMusicPlayer
  {
    bool IsMusicPlaying(AudioClipPath eventPath);
    void PlayMusic(AudioClipPath eventPath);
    void StopMusic(AudioClipPath eventPath);
    void StopAllMusic();
    void MuteMusic(bool value);
    void SetMusicVolume(float value);
  }
}

