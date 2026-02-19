using System.Collections;
using NUnit.Framework;
using UnityEngine.TestTools;

namespace Tests.PlayMode
{
  public class AlwaysPassTest
  {
    [UnityTest]
    public IEnumerator AlwaysPasses()
    {
      yield return null;
      Assert.Pass();
    }
  }
}