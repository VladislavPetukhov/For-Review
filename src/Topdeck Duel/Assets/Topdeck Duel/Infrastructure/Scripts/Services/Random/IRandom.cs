using System.Collections.Generic;
using UnityEngine;

namespace Project.Infrastructure.Services
{
  public interface IRandom
  {
    int Number(int minInclusive, int maxExclusive);
    int Number(int maxExclusive);
    float Number(float minInclusive, float maxInclusive);
    T ItemFromCollection<T>(IEnumerable<T> collection);
    IEnumerable<T> ItemFromCollection<T>(IEnumerable<T> collection, int count);
    Color ColorHSV();
    int Int();
    int Sign();
    int Percent();
    void Shuffle<T>(List<T> source);
  }
}