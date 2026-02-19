using System;
using System.Collections.Generic;
using System.Linq;
using Project.Infrastructure.Services;
using Random = UnityEngine.Random;

namespace Project.Common.Extensions
{
  public static class ArrayExtensions
  {
    public static TOutput[] ConvertNotNull<TInput, TOutput>(this TInput[] array, Converter<TInput, TOutput> converter)
    {
      if (array == null)
        throw new ArgumentNullException(nameof(array));

      if (converter == null)
        throw new ArgumentNullException(nameof(converter));

      TOutput[] outputArray = new TOutput[array.Count(x => x != null)];

      for (int i = 0, j = 0; i < array.Length; i++)
      {
        if (array[i] == null)
          continue;

        outputArray[j] = converter(array[i]);
        j++;
      }

      return outputArray;
    }

    public static string StringJoin<T>(this IEnumerable<T> source, string separator) =>
      string.Join(separator, source.Select(item => item?.ToString()));

    public static string StringJoin<T>(this IEnumerable<T> source, char separator) =>
      string.Join(separator, source.Select(item => item?.ToString()));

    public static void Sort<T>(this Span<T> span, Comparison<T> comparison)
    {
      if (span.Length < 2)
        return;

      QuickSort(span, 0, span.Length - 1, comparison);
    }

    private static void QuickSort<T>(Span<T> span, int left, int right, Comparison<T> comp)
    {
      int i = left, j = right;

      T pivot = span[left + (right - left) / 2];

      while (i <= j)
      {
        while (comp(span[i], pivot) < 0)
          i++;

        while (comp(span[j], pivot) > 0)
          j--;

        if (i <= j)
        {
          (span[i], span[j]) = (span[j], span[i]);
          i++;
          j--;
        }
      }

      if (left < j)
        QuickSort(span, left, j, comp);
      if (i < right)
        QuickSort(span, i, right, comp);
    }

    public static void MoveTail<T>(this List<T> list, int tailStartIndex, int insertIndex)
    {
      int tailLength = list.Count - tailStartIndex;
      int middleLength = tailStartIndex - insertIndex;
      int totalLength = tailLength + middleLength;

      Reverse(list, insertIndex, middleLength);
      Reverse(list, tailStartIndex, tailLength);
      Reverse(list, insertIndex, totalLength);
    }

    public static void Reverse<T>(List<T> list, int start, int length)
    {
      int end = start + length - 1;

      while (start < end)
      {
        (list[start], list[end]) = (list[end], list[start]);
        start++;
        end--;
      }
    }

    public static T[] GetEnumValues<T>() where T : Enum =>
      (T[])Enum.GetValues(typeof(T));

    public static T ElementAtOrFirst<T>(this T[] array, int index) =>
      index < array.Length ? array[index] : array[0];

    public static bool IsNullOrEmpty<T>(this IEnumerable<T> enumerable)
    {
      if (enumerable == null)
        return true;

      if (enumerable is ICollection<T> collection)
        return collection.Count == 0;

      return !enumerable.Any();
    }

    public static IEnumerable<T> Shuffle<T>(this IEnumerable<T> collection) =>
      collection.OrderBy(_ => Random.Range(int.MinValue, int.MaxValue));
    
    public static IEnumerable<T> Shuffle<T>(this IEnumerable<T> collection, IRandom random) =>
      collection.OrderBy(_ => random.Number(int.MinValue, int.MaxValue));

    public static T PickRandom<T>(this IEnumerable<T> collection)
    {
      if (collection == null)
        return default;

      if (collection is IList<T> list)
      {
        return list.Count != 0
          ? list[Random.Range(0, list.Count)]
          : default;
      }

      if (collection is HashSet<T> hashset)
      {
        return hashset.Count != 0
          ? hashset.ElementAt(Random.Range(0, hashset.Count))
          : default;
      }

      List<T> actual = collection.ToList();
      return actual.Count > 0
        ? actual[Random.Range(0, actual.Count)]
        : default;
    }

    public static T FindMin<T, TComp>(this IEnumerable<T> enumerable, Func<T, TComp> selector) where TComp : IComparable<TComp> =>
      Find(enumerable, selector, true);

    public static T FindMax<T, TComp>(this IEnumerable<T> enumerable, Func<T, TComp> selector) where TComp : IComparable<TComp> =>
      Find(enumerable, selector, false);

    private static T Find<T, TComp>(IEnumerable<T> enumerable, Func<T, TComp> selector, bool selectMin) where TComp : IComparable<TComp>
    {
      if (enumerable == null)
        return default;

      bool first = true;
      T selected = default(T);
      TComp selectedComp = default(TComp);

      foreach (T current in enumerable)
      {
        TComp comp = selector(current);
        if (first)
        {
          first = false;
          selected = current;
          selectedComp = comp;
          continue;
        }

        int res = selectMin
          ? comp.CompareTo(selectedComp)
          : selectedComp.CompareTo(comp);

        if (res < 0)
        {
          selected = current;
          selectedComp = comp;
        }
      }

      return selected;
    }

    public static float? SumOrNull(this IEnumerable<float> numbers)
    {
      float? sum = null;
      foreach (float f in numbers)
        sum = f + (sum ?? 0);

      return sum;
    }

    public static IEnumerable<T> Except<T>(this IEnumerable<T> enumerable, T toExcept) =>
      enumerable.Except(new[] { toExcept });

    public static IEnumerable<T> OrEmpty<T>(this IEnumerable<T> self) => self ?? Enumerable.Empty<T>();

    public static IEnumerable<T> NoNulls<T>(this IEnumerable<T> self) => self.Where(element => element != null);
  }
}