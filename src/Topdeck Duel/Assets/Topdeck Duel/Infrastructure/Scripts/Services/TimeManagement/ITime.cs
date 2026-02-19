namespace Project.Infrastructure.Services
{
  public interface ITime
  {
    int FrameCount { get; }
    float DeltaTime { get; }
    float FixedDeltaTime { get; }
    float RealtimeSinceStartup { get; }
  }
}