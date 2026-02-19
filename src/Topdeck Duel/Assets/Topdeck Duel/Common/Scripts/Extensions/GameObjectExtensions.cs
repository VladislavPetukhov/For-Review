using UnityEngine;

namespace Project.Common.Extensions
{
  public static class GameObjectExtensions
  {
    public static void Destroy(this GameObject gameObject)
    {
      if (gameObject)
        Object.Destroy(gameObject);
    }
    
    public static void SetAsLastSibling(this GameObject gameObject)
    {
      if (gameObject) 
        gameObject.transform.SetAsLastSibling();
    }
  }
}