using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;

namespace Project.Common.Extensions
{
  public static class DoTweenUniTaskExtensions
  {
    public static UniTask WaitForCompletionAsync(this Tween tween, CancellationToken cancellationToken = default)
    {
      if (tween == null || !tween.active)
        return UniTask.CompletedTask;

      if (tween.IsComplete())
        return UniTask.CompletedTask;

      UniTaskCompletionSource tcs = new();

      tween.onComplete += Complete;
      tween.onKill += Cancel;

      if (cancellationToken.CanBeCanceled)
      {
        cancellationToken.Register(() =>
        {
          if (tween.active)
            tween.Kill();
        });
      }

      return tcs.Task;

      void Complete()
      {
        tween.onComplete -= Complete;
        tween.onKill -= Cancel;
        tcs.TrySetResult();
      }

      void Cancel()
      {
        tween.onComplete -= Complete;
        tween.onKill -= Cancel;
        tcs.TrySetCanceled();
      }
    }
  }
}