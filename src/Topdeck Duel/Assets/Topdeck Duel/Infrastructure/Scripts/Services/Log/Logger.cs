using System;

namespace Project.Infrastructure.Services.Log
{
  public static class Logger
  {
    public static MessageBuilder Log(this LogSender logSender) =>
      new(logSender);

    public static void Log(this LogSender logSender, string text)
    {
      logSender
        .Log()
        .WithText(text)
        .Send();
    }

    public static void LogWarning(this LogSender logSender, string text)
    {
      logSender
        .Log()
        .WithWarning()
        .WithText(text)
        .Send();
    }

    public static void LogError(this LogSender logSender, string text)
    {
      logSender
        .Log()
        .WithError()
        .WithText(text)
        .Send();
    }
    
    public static void LogException(this LogSender logSender, Exception exception)
    {
      logSender
        .Log()
        .WithException(exception)
        .Send();
    }
  }
}