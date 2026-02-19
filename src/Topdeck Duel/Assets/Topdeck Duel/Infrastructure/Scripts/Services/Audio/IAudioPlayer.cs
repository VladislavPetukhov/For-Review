namespace Project.Infrastructure.Services.Audio
{
  public interface IAudioPlayer : IMusicPlayer, ISfxPlayer, IAmbiencePlayer
  {
    void StopAllAudioEvents();
  }
}