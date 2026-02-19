using System.Collections.Generic;

namespace Project.Common.Extensions
{
  public static class StableHash
  {
    private const ulong Offset = 14695981039346656037ul;
    private const ulong Prime = 1099511628211ul;

    public static ulong Combine(ulong h1) => 
      Step(Offset, h1);

    public static ulong Combine(ulong h1, ulong h2)
    {
      ulong h = Offset;
      h = Step(h, h1);
      h = Step(h, h2);
      return h;
    }

    public static ulong Combine(ulong h1, ulong h2, ulong h3)
    {
      ulong h = Offset;
      h = Step(h, h1);
      h = Step(h, h2);
      h = Step(h, h3);
      return h;
    }

    public static ulong Combine(ulong h1, ulong h2, ulong h3, ulong h4)
    {
      ulong h = Offset;
      h = Step(h, h1);
      h = Step(h, h2);
      h = Step(h, h3);
      h = Step(h, h4);
      return h;
    }

    public static ulong Combine(ulong h1, ulong h2, ulong h3, ulong h4, ulong h5)
    {
      ulong h = Offset;
      h = Step(h, h1);
      h = Step(h, h2);
      h = Step(h, h3);
      h = Step(h, h4);
      h = Step(h, h5);
      return h;
    }

    public static ulong Combine(ulong h1, ulong h2, ulong h3, ulong h4, ulong h5, ulong h6)
    {
      ulong h = Offset;
      h = Step(h, h1);
      h = Step(h, h2);
      h = Step(h, h3);
      h = Step(h, h4);
      h = Step(h, h5);
      h = Step(h, h6);
      return h;
    }

    public static ulong Combine(ulong h1, ulong h2, ulong h3, ulong h4, ulong h5, ulong h6, ulong h7)
    {
      ulong h = Offset;
      h = Step(h, h1);
      h = Step(h, h2);
      h = Step(h, h3);
      h = Step(h, h4);
      h = Step(h, h5);
      h = Step(h, h6);
      h = Step(h, h7);
      return h;
    }

    public static ulong Combine(ulong h1, ulong h2, ulong h3, ulong h4, ulong h5, ulong h6, ulong h7, ulong h8)
    {
      ulong h = Offset;
      h = Step(h, h1);
      h = Step(h, h2);
      h = Step(h, h3);
      h = Step(h, h4);
      h = Step(h, h5);
      h = Step(h, h6);
      h = Step(h, h7);
      h = Step(h, h8);
      return h;
    }

    public static ulong Unordered(IEnumerable<ulong> hashes)
    {
      ulong a = 0, b = 0, count = 0;
      foreach (ulong hash in hashes)
      {
        ulong mix = Mix(hash);
        a = unchecked(a + mix);
        b ^= RotL(mix, 23);
        count++;
      }
      return Combine(a, b, count);
    }
    
    private static ulong Step(ulong h, ulong d) =>
      unchecked((h ^ Mix(d)) * Prime);

    private static ulong Mix(ulong x)
    {
      x += 0x9E3779B97F4A7C15ul;
      x = (x ^ (x >> 30)) * 0xBF58476D1CE4E5B9ul;
      x = (x ^ (x >> 27)) * 0x94D049BB133111EBul;
      return x ^ (x >> 31);
    }

    private static ulong RotL(ulong v, int r) => 
      (v << r) | (v >> (64 - r));
  }
}