using System;
using System.Text.RegularExpressions;
using JetBrains.Annotations;
using UnityEngine;

namespace Project.Common.Extensions
{
  public static class StringExtensions
  {
    public const string PlusSign = "+"; 
    public const string MinusSign = "-";
    
    public static T ToEnum<T>(this string value) where T : Enum =>
      (T) Enum.Parse(typeof(T), value, true);

    public static T ToEnumOrDefault<T>(this string value) where T : Enum
    {
      if (Enum.TryParse(typeof(T), value, true, out object result))
        return (T) result;
      
      return default;
    }

    public static string WithArg(this string format, object arg) => 
      string.Format(format, arg);
    
    public static string WithArg(this string format, object arg, object arg2) => 
      string.Format(format, arg, arg2);

    public static int ParseToInt(this string number) =>
      int.Parse(number);

    public static string ToStringWithSign(this int number) =>
      number < 0 ? number.ToString() : $"{PlusSign}{number}";

    public static string FirstCharToLowerCase([CanBeNull] this string text)
    {
      if (string.IsNullOrEmpty(text) || char.IsLower(text[0]))
        return text;

      return char.ToLower(text[0]) + text.Substring(1);
    }

    public static string WithFilePaths([CanBeNull] this string text)
    {
      if (string.IsNullOrEmpty(text))
        return text;

      string assets = "Assets";
      string pattern = @$"{Application.dataPath.Replace("/", "\\\\").Replace(assets, String.Empty)}(({assets}\\[\w|\\]*.cs):([\d]*))";

      foreach (Match match in Regex.Matches(text, pattern))
        text = text.Replace(match.Value, $"<a href=\"{match.Groups[2].Value}\" line=\"{match.Groups[3].Value}\">\n{match.Groups[1].Value}</a>");

      return text;
    }

    public static bool IsNullOrEmpty(this string text) =>
      string.IsNullOrEmpty(text);
  }
}