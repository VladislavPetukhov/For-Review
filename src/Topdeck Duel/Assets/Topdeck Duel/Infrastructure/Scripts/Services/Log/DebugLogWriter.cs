using System;
using UnityEngine;

namespace Project.Infrastructure.Services.Log
{
  public class DebugLogWriter : ILogWriter
  {
    public void WriteLog(string message)
    {
      Debug.Log(message);
    }

    public void WriteWarning(string message)
    {
      Debug.LogWarning(message);
    }

    public void WriteError(string message)
    {
      Debug.LogError(message);
    }

    public void WriteAssertion(string message)
    {
      Debug.LogAssertion(message);
    }

    public void WriteException(Exception exception)
    {
      Debug.LogException(exception);
    }
  }
}
