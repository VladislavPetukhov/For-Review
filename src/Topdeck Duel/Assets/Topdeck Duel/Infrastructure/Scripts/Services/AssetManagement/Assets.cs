using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer;
using VContainer.Unity;
using Object = UnityEngine.Object;

namespace Project.Infrastructure.Services
{
  public class Assets : IAssets
  {
    private readonly IObjectResolver _container;
    private readonly Dictionary<string, ResourceRequest> _cachedResourceRequests = new();

    public Assets(IObjectResolver container) => 
      _container = container;

    public T GetAsset<T>(string address) where T : Object
    {
      if (!_cachedResourceRequests.TryGetValue(address, out ResourceRequest request) || !request.isDone)
        throw new($"Asset with address: {address} is not preloaded. Asset type: {typeof(T)}.");

      return request.asset as T;
    }

    public async UniTask<T> LoadAssetAsync<T>(string address) where T : Object
    {
      if (_cachedResourceRequests.TryGetValue(address, out ResourceRequest request))
      {
        if (request.isDone)
          return request.asset as T;

        return await request as T;
      }

      ResourceRequest resourceRequest = Resources.LoadAsync<T>(address);
      _cachedResourceRequests.Add(address, resourceRequest);
      T asset = await resourceRequest as T;

      if (asset == null)
        throw new($"Cant find asset with address: {address}. Asset type: {typeof(T)}");

      return asset;
    }

    public T[] LoadAssets<T>(string address) where T : Object =>
      Resources.LoadAll<T>(address);

    public T Instantiate<T>(string address)
      where T : Component
    {
      GameObject prefab = GetAsset<GameObject>(address);
      GameObject instance = _container.Instantiate(prefab);

      if (instance.TryGetComponent(out T component))
        return component;

      throw new($"Can't find component: {typeof(T)} on object with address: {address}");
    }

    public T Instantiate<T>(string address, Transform parent)
      where T : Component
    {
      GameObject prefab = GetAsset<GameObject>(address);
      GameObject instance = _container.Instantiate(prefab, parent);

      if (instance.TryGetComponent(out T component))
        return component;

      throw new($"Can't find component: {typeof(T)} on object with address: {address}");
    }
    
    public T Instantiate<T>(string address, Vector3 position, Quaternion rotation, Transform parent)
      where T : Component
    {
      GameObject prefab = GetAsset<GameObject>(address);
      GameObject instance = _container.Instantiate(prefab, position, rotation, parent);

      if (instance.TryGetComponent(out T component))
        return component;

      throw new($"Can't find component: {typeof(T)} on object with address: {address}");
    }

    public T Instantiate<T>(string address, Vector3 position, Transform parent)
      where T : Component =>
      Instantiate<T>(address, position, Quaternion.identity, parent);

    public void Unload(string address)
    {
      if (_cachedResourceRequests.TryGetValue(address, out ResourceRequest resourceRequest) && resourceRequest.isDone)
      {
        _cachedResourceRequests.Remove(address);
        Resources.UnloadAsset(resourceRequest.asset);
      }
    }

    public void Cleanup()
    {
      _cachedResourceRequests.Clear();
      Resources.UnloadUnusedAssets();
    }
  }
}