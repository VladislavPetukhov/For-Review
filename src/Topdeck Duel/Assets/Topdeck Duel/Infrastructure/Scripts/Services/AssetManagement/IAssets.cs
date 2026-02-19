using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Project.Infrastructure.Services
{
  public interface IAssets
  {
    UniTask<T> LoadAssetAsync<T>(string address) where T : Object;
    T GetAsset<T>(string address) where T : Object;
    T Instantiate<T>(string address) where T : Component;
    T Instantiate<T>(string address, Transform parent) where T : Component;
    T Instantiate<T>(string address, Vector3 position, Transform parent) where T : Component;
    void Unload(string address);
    void Cleanup();

    T Instantiate<T>(string address, Vector3 position, Quaternion rotation, Transform parent)
      where T : Component;
  }
}