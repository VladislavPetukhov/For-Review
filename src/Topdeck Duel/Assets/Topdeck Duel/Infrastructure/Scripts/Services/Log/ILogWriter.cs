using System;

namespace Project.Infrastructure.Services.Log
{
  public interface ILogWriter
  {
    void WriteLog(string message);
    void WriteWarning(string message);
    void WriteError(string message);
    void WriteAssertion(string message);
    void WriteException(Exception exception);
  }
}
