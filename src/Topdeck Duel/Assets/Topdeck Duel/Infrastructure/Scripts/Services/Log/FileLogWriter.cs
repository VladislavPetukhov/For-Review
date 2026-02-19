using System;
using System.IO;
using System.Text.RegularExpressions;
using UnityEngine;

namespace Project.Infrastructure.Services.Log
{
  public class FileLogWriter : ILogWriter, IDisposable
  {
    private readonly StreamWriter _streamWriter;
    private readonly object _lockObject = new();

    public FileLogWriter()
    {
      string logsDirectory = Path.Combine(Application.dataPath, "..", "Logs");

      if (!Directory.Exists(logsDirectory))
      {
        Directory.CreateDirectory(logsDirectory);
      }

      string logFileName = "game.log";

      _streamWriter = new(Path.Combine(logsDirectory, logFileName), false)
      {
        AutoFlush = true
      };

      WriteLogInternal($"Log session started at {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
      WriteLogInternal($"Unity version: {Application.unityVersion}");
      WriteLogInternal($"Platform: {Application.platform}");
      WriteLogInternal(new('-', 80));
    }

    public void WriteLog(string message)
    {
      WriteLogInternal($"[LOG] {message}");
    }

    public void WriteWarning(string message)
    {
      WriteLogInternal($"[WARNING] {message}");
    }

    public void WriteError(string message)
    {
      WriteLogInternal($"[ERROR] {message}");
    }

    public void WriteAssertion(string message)
    {
      WriteLogInternal($"[ASSERTION] {message}");
    }

    public void WriteException(Exception exception)
    {
      WriteLogInternal($"[EXCEPTION] {exception.GetType().Name}: {exception.Message}");
      WriteLogInternal($"StackTrace: {exception.StackTrace}");
    }

    private void WriteLogInternal(string message)
    {
      lock (_lockObject)
      {
        try
        {
          string timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
          string cleanMessage = RemoveColorTags(message);
          _streamWriter.WriteLine($"[{timestamp}] {cleanMessage}");
        }
        catch (Exception exception)
        {
          Debug.LogError($"Failed to write to log file: {exception.Message}");
        }
      }
    }

    private static string RemoveColorTags(string message)
    {
      return Regex.Replace(message, @"<color[^>]*>|</color>", string.Empty);
    }

    public void Dispose()
    {
      WriteLogInternal(new('-', 80));
      WriteLogInternal($"Log session ended at {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
      _streamWriter?.Dispose();
    }
  }
}