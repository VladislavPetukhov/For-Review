using System;
using System.Diagnostics;
using Debug = UnityEngine.Debug;

namespace Project.Common.Services
{
  public class Profiler
  {
    public static void Profile(Action action)
    {
      GC.Collect();
      GC.WaitForPendingFinalizers();
      GC.Collect();

      long memoryBefore = GC.GetTotalMemory(true);
      Stopwatch sw = Stopwatch.StartNew();

      action();

      sw.Stop();
      long memoryAfter = GC.GetTotalMemory(false);

      Debug.Log($"Время выполнения: {sw.ElapsedMilliseconds} мс");
      Debug.Log($"Память: {memoryAfter - memoryBefore} байт");
    }
  }
}