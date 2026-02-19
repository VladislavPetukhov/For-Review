using System;
using System.Collections.Generic;

namespace Project.Infrastructure.Services.Audio
{
  public class ObjectPool<T>
  {
    private readonly Func<T> _factoryMethod;
    private readonly Action<T> _resetMethod;
    private readonly Stack<T> _objectPool;

    public ObjectPool(Func<T> factoryMethod, Action<T> resetMethod = null)
    {
      _factoryMethod = factoryMethod;
      _resetMethod = resetMethod;
      _objectPool = new();
    }

    public T Get() => _objectPool.Count != 0 ? _objectPool.Pop() : _factoryMethod();

    public void Push(T obj)
    {
      if (_resetMethod != null)
        _resetMethod(obj);

      _objectPool.Push(obj);
    }
  }
}