using UnityEngine;

namespace Project.Infrastructure.Services
{
  public class UnityTime : ITime
  {
    public int FrameCount => 
      Time.frameCount;
    
    public float DeltaTime => 
      Time.deltaTime;
    
    public float FixedDeltaTime => 
      Time.fixedDeltaTime;

    public float RealtimeSinceStartup =>
      Time.realtimeSinceStartup;
  }
}