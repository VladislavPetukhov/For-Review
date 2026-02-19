using System;
using System.Globalization;
using UnityEngine;

namespace Project.Common.Extensions
{
  public static class StringExtensionsForTextMeshPro
  {
    public static string WithBoldTag(this string text) =>
      $"<b>{text}</b>";
    
    public static string WithItalicTag(this string text) =>
      $"<i>{text}</i>";
    
    public static string WithSpriteTag(this string spriteName) => 
      $"<sprite name=\"{spriteName}\">";

    public static string WithColorTag(this string text, string hexNumber) =>
      $"<color=#{hexNumber}>{text}</color>";

    public static string WithColorTag(this string text, Color color) =>
      WithColorTag(text, ColorUtility.ToHtmlStringRGB(color));

    public static string WithFontTag(this string text, string fontName) =>
      $"<font=\"{fontName}\">{text}</font>";

    public static string WithFontSizeTag(this string text, int fontSize) =>
      $"<size={fontSize}%>{text}<size=100%>";
    
    public static string WithVerticalOffsetTag(this string text, float offset) =>
      $"<voffset={offset.ToString(CultureInfo.InvariantCulture)}em>{text}</voffset>";
    
    public static string WithLineHeightTag(this string text, int height) =>
      $"<line-height={height}%>{text}<line-height=100%>";

    public static Color ToColor(this string hex)
    {
      if (ColorUtility.TryParseHtmlString($"#{hex}", out Color color))
        return color;

      throw new InvalidOperationException($"Can't parse {hex} to color");
    }

    public static string ToStringWithSign(this long value)
    {
      string sign = value > 0 ? "+" : String.Empty;
      return $"{sign}{value}";
    }
  }

  public static class CustomColor
  {
    public const string LightYellow = "EBECCF";
    public const string LightGreen = "BFFF7B";
    public const string LightRed = "FF7B7D";
  }
  
  public static class TextSprite
  {
    public const string PieceCreated = "PieceCreated";
    public const string PieceRemoved = "PieceRemoved";
    public const string Circle = "Circle";
    public const string CircleHollow = "CircleHollow";
    public const string Capture = "Capture";
    public const string Charge = "Charge";
    public const string Timer = "Timer";
    public const string Cooldown = "Cooldown";
    public const string Crown = "Crown";
    public const string Wound = "Wound";
  }
}