using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Project.Infrastructure.Services
{
  public class UnityRandom : IRandom
  {
    public int Sign() =>
      Number(0, 2) == 0 ? -1 : 1;

    public int Int() =>
      Number(int.MinValue, int.MaxValue);

    public int Percent() =>
      Number(1, 101);

    public void Shuffle<T>(List<T> source)
    {
      for (int i = source.Count - 1; i > 0; i--)
      {
        int j = Random.Range(0, i + 1);
        (source[i], source[j]) = (source[j], source[i]);
      }
    }

    public int Number(int minInclusive, int maxExclusive) =>
      Random.Range(minInclusive, maxExclusive);
    
    public int Number(int maxExclusive) =>
      Random.Range(0, maxExclusive);

    public float Number(float minInclusive, float maxInclusive) =>
      Random.Range(minInclusive, maxInclusive);

    public T ItemFromCollection<T>(IEnumerable<T> collection) =>
      ItemFromCollection(collection, 1).Single();

    public IEnumerable<T> ItemFromCollection<T>(IEnumerable<T> collection, int count) =>
      Shuffle(collection).Take(count);

    private IEnumerable<T> Shuffle<T>(IEnumerable<T> collection) =>
      collection.OrderBy(_ => Number(int.MinValue, int.MaxValue));

    public Color ColorHSV() =>
      Random.ColorHSV();
  }
}