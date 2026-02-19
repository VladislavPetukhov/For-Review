using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;

namespace Project.Common.Extensions
{
  public static class ObjectExtensions
  {
    public static T Cast<T>(this object data) =>
      (T)data;

    public static T DeepCopy<T>(this T data)
    {
      if (data == null)
        throw new ArgumentNullException(nameof(data));

      using MemoryStream memoryStream = new();
      BinaryFormatter formatter = new();
      formatter.Serialize(memoryStream, data);
      memoryStream.Seek(0, SeekOrigin.Begin);
      return (T)formatter.Deserialize(memoryStream);
    }
  }
}