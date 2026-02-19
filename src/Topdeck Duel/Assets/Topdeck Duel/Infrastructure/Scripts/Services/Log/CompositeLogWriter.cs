using System;
using System.Collections.Generic;

namespace Project.Infrastructure.Services.Log
{
  public class CompositeLogWriter : ILogWriter
  {
    private readonly IReadOnlyList<ILogWriter> _logWriters;

    public CompositeLogWriter(IReadOnlyList<ILogWriter> logWriters)
    {
      _logWriters = logWriters;
    }

    public void WriteLog(string message)
    {
      foreach (ILogWriter logWriter in _logWriters)
      {
        logWriter.WriteLog(message);
      }
    }

    public void WriteWarning(string message)
    {
      foreach (ILogWriter logWriter in _logWriters)
      {
        logWriter.WriteWarning(message);
      }
    }

    public void WriteError(string message)
    {
      foreach (ILogWriter logWriter in _logWriters)
      {
        logWriter.WriteError(message);
      }
    }

    public void WriteAssertion(string message)
    {
      foreach (ILogWriter logWriter in _logWriters)
      {
        logWriter.WriteAssertion(message);
      }
    }

    public void WriteException(Exception exception)
    {
      foreach (ILogWriter logWriter in _logWriters)
      {
        logWriter.WriteException(exception);
      }
    }
  }
}
