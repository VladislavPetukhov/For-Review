using System;
using Project.Common.Extensions;
using UnityEngine;

namespace Project.Infrastructure.Services.Log
{
  public class MessageBuilder
  {
    private static ILogWriter _logWriter;

    private string _text;
    private LogSender _logSender;
    private LogType _logType = LogType.Log;
    private Exception _exception;

    public MessageBuilder(LogSender logSender)
    {
      _logSender = logSender;
      _text += GetLogSenderText(logSender);
    }

    public static void Initialize(ILogWriter logWriter)
    {
      _logWriter = logWriter;
    }

    public MessageBuilder WithText(string text)
    {
      _text = string.Join(" ", _text, text);
      return this;
    }

    public MessageBuilder WithTypeContext(object typeContext)
    {
      _text = string.Join(" ", _text, $"[{typeContext.GetType().Name}]");
      return this;
    }

    public MessageBuilder WithWarning()
    {
      _logType = LogType.Warning;
      return this;
    }

    public MessageBuilder WithError()
    {
      _logType = LogType.Error;
      return this;
    }

    public MessageBuilder WithAssertion()
    {
      _logType = LogType.Assertion;
      return this;
    }

    public MessageBuilder WithException(Exception exception)
    {
      _exception = exception;
      _logType = LogType.Exception;
      return this;
    }

    public void Send()
    {
      switch (_logType)
      {
        case LogType.Log:
          _logWriter.WriteLog(_text);
          break;
        case LogType.Warning:
          _logWriter.WriteWarning(_text);
          break;
        case LogType.Error:
          _logWriter.WriteError(_text);
          break;
        case LogType.Assertion:
          _logWriter.WriteAssertion(_text);
          break;
        case LogType.Exception:
          _logWriter.WriteException(_exception);
          break;
        default:
          throw new ArgumentOutOfRangeException();
      }
    }

    private string GetLogSenderText(LogSender logSender)
    {
      string logeSender = $"[{logSender}]";

      switch (logSender)
      {
        case LogSender.Window:
          return logeSender.WithColorTag(Color.chocolate);
        case LogSender.Save:
          return logeSender.WithColorTag(Color.chartreuse);
        case LogSender.Board:
          return logeSender.WithColorTag(Color.cadetBlue);
        case LogSender.Shop:
          return logeSender.WithColorTag(Color.cadetBlue);
        case LogSender.Network:
          return logeSender.WithColorTag(Color.cyan);
        case LogSender.StateMachine:
          return logeSender.WithColorTag(Color.sienna);
        case LogSender.NetworkGameNavigationService:
          return logeSender.WithColorTag(Color.darkCyan);
        case LogSender.Ai:
          return logeSender.WithColorTag(Color.darkRed);
        default:
          return logeSender;
      }
    }
  }
}