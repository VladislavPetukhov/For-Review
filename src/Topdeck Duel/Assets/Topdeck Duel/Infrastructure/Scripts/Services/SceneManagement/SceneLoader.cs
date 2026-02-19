using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Project.Infrastructure.Services
{
  public class SceneLoader : ISceneLoader
  {
    public async UniTask LoadSceneAsync(string sceneName)
    {
      if (SceneManager.GetActiveScene().name == sceneName)
        return;

      AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
      await UniTask.WaitUntil(() => operation.isDone);
    }
  }
}