using System;
using System.Collections.Generic;

namespace Project.Core.Extensions
{
  public static class EnumStringCache<T> where T : struct, Enum
  {
    private static readonly Dictionary<T, string> Cache;

    static EnumStringCache()
    {
      Array values = Enum.GetValues(typeof(T));
      Cache = new(values.Length);

      foreach (object value in values)
      {
        T typedValue = (T)value;
        Cache[typedValue] = typedValue.ToString();
      }
    }

    public static string Get(T value) => 
      Cache.TryGetValue(value, out string result) ? result : value.ToString();
  }
}