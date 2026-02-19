using System;
using System.Collections.Generic;
using Project.Common.Extensions;
using Project.Infrastructure.Services;
using UnityEngine;

namespace Project.Common.Services
{
  public class Pool<T> where T : Behaviour, IPoolable
  {
    private readonly IAssets _assets;

    private readonly Transform _parent;
    private readonly Queue<T> _pool = new();
    private readonly List<T> _activeInstances = new();

    public List<T> ActiveInstances => _activeInstances;

    public Pool(IAssets assets, Transform parent = null, int initialSize = 0)
    {
      _assets = assets;
      _parent = parent;

      for (int i = 0; i < initialSize; i++)
        AddObjectToPool();
    }

    private T AddObjectToPool()
    {
      T instance = _assets.Instantiate<T>(typeof(T).Name, _parent);
      instance.SetActive(false);
      _pool.Enqueue(instance);
      return instance;
    }

    public T Get()
    {
      if (_pool.Count == 0)
        AddObjectToPool();

      T instance = _pool.Dequeue();
      instance.SetActive(true);
      instance.transform.SetAsLastSibling();

      _activeInstances.Add(instance);
      return instance;
    }

    public void ReturnToPool(T instance)
    {
      instance.SetActive(false);
      _pool.Enqueue(instance);
      bool removed = _activeInstances.Remove(instance);
      
      if (!removed)
        throw new("Instance not found in the active instances list.");
    }

    public void ReturnAllToPool()
    {
      for (int i = _activeInstances.Count - 1; i >= 0; i--)
        ReturnToPool(_activeInstances[i]);

      if (_activeInstances.Count > 0)
        throw new($"Some instances are not returned to pool: {_activeInstances.Count}");
    }
  }
}