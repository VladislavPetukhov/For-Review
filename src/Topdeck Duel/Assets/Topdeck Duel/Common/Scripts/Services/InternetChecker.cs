using Cysharp.Threading.Tasks;
using UnityEngine.Networking;

namespace Project.Common.Services
{
  public class InternetChecker : IInternetChecker
  {
    public async UniTask<bool> CheckInternetConnectionAsync()
    {
      using UnityWebRequest request = new("https://www.google.com", UnityWebRequest.kHttpVerbHEAD);
      UnityWebRequest operation = await request.SendWebRequest().ToUniTask();
      return request.result == UnityWebRequest.Result.Success;
    }
  }
}