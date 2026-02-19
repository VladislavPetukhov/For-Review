using System.Text;
using UnityEngine;

namespace Project.Common.Extensions
{
  public static class StringBuilderExtensions
  {
    public static void AppendOpenColorTag(this StringBuilder stringBuilder, Color color)
    {
      stringBuilder.Append("<color=#");
      stringBuilder.Append(ColorUtility.ToHtmlStringRGBA(color));
      stringBuilder.Append(">");
    }
    
    public static void AppendCloseColorTag(this StringBuilder stringBuilder)
    {
      stringBuilder.Append("</color>");
    }

    public static StringBuilder AppendSpriteTag(this StringBuilder stringBuilder, string spriteName)
    {
      stringBuilder.Append("<sprite name=\"");
      stringBuilder.Append(spriteName);
      stringBuilder.Append("\">");
      return stringBuilder;
    }
  }
}