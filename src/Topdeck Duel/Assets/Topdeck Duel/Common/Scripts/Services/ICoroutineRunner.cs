using System.Collections;
using UnityEngine;

namespace Project.Common.Services
{
  public interface ICoroutineRunner
  {
    Coroutine StartCoroutine(string methodName);
    Coroutine StartCoroutine(IEnumerator routine);
    void StopCoroutine(Coroutine routine);
    void StopCoroutine(IEnumerator routine);
    void StopCoroutine(string methodName);
  }
}