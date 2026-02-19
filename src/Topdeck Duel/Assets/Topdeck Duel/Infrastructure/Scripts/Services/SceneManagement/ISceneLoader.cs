using Cysharp.Threading.Tasks;

namespace Project.Infrastructure.Services
{
  public interface ISceneLoader
  {
    UniTask LoadSceneAsync(string sceneName);
  }
}