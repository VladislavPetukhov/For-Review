using Cysharp.Threading.Tasks;

namespace Project.Common.Services
{
  public interface IInternetChecker
  {
    UniTask<bool> CheckInternetConnectionAsync();
  }
}