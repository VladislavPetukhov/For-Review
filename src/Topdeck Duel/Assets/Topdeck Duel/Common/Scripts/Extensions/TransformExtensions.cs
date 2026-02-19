using UnityEngine;

namespace Project.Common.Extensions
{
  public static class TransformExtensions
  {
    public static T GetChild<T>(this Transform transform, int index) where T : Component
    {
      if (index < 0 || index >= transform.childCount)
        throw new System.ArgumentOutOfRangeException(nameof(index));

      Transform child = transform.GetChild(index);
      return child.GetComponent<T>();
    }

    public static void Clear(this Transform transform)
    {
      foreach (Transform child in transform)
        child.DestroyGameObject();
    }

    public static void Clear(this Transform transform, int fromIndex)
    {
      for (int i = fromIndex; i < transform.childCount; i++)
        transform.GetChild(i).DestroyGameObject();
    }

    public static int ActiveChildCount(this Transform transform)
    {
      int activeChildCount = 0;
      foreach (Transform child in transform)
        if (child.gameObject.activeSelf)
          activeChildCount++;
      return activeChildCount;
    }
    
    public static Transform SetLocalZ(this Transform transform, float z)
    {
      transform.localPosition = transform.localPosition.SetZ(z);
      return transform;
    }

    public static Transform SetWorldXY(this Transform transform, float x, float y)
    {
      transform.position = new(x, y, transform.position.z);
      return transform;
    }

    public static Transform SetWorldX(this Transform transform, float x)
    {
      transform.position = transform.position.SetX(x);
      return transform;
    }

    public static Transform AddWorldX(this Transform transform, float x)
    {
      transform.position = transform.position.AddX(x);
      return transform;
    }

    public static Transform SetLocalX(this Transform transform, float x)
    {
      transform.localPosition = transform.localPosition.SetX(x);
      return transform;
    }

    public static Transform LocalScaleX(this Transform transform, float x)
    {
      transform.localScale = transform.localScale.SetX(x);
      return transform;
    }

    public static Transform LocalScaleY(this Transform transform, float y)
    {
      transform.localScale = transform.localScale.SetY(y);
      return transform;
    }

    public static Transform AddLocalX(this Transform transform, float x)
    {
      transform.localPosition = transform.localPosition.AddX(x);
      return transform;
    }

    public static Transform SetWorldY(this Transform transform, float y)
    {
      transform.position = transform.position.SetY(y);
      return transform;
    }

    public static Transform AddWorldY(this Transform transform, float y)
    {
      transform.position = transform.position.AddY(y);
      return transform;
    }

    public static Transform SetLocalY(this Transform transform, float y)
    {
      transform.localPosition = transform.localPosition.SetY(y);
      return transform;
    }

    public static Transform AddLocalY(this Transform transform, float y)
    {
      transform.localPosition = transform.localPosition.AddX(y);
      return transform;
    }

    public static void SetScale(this Transform transform, float scale) =>
      transform.localScale = new(scale, scale, scale);

    public static void SetScaleX(this Transform transform, float scaleX)
    {
      Vector3 scale = transform.localScale;
      transform.localScale = new(scaleX, scale.y, scale.z);
    }

    public static void SetScaleY(this Transform transform, float scaleY)
    {
      Vector3 scale = transform.localScale;
      transform.localScale = new(scale.x, scaleY, scale.z);
    }

    public static void SetScaleXY(this Transform transform, float scale)
    {
      Vector3 localScale = transform.localScale;
      transform.localScale = new(scale, scale, localScale.z);
    }

    public static void DestroyGameObject(this Transform transform)
    {
      if (transform)
        Object.Destroy(transform.gameObject);
    }

    public static RectTransform ToRectTransform(this Transform transform) =>
      (RectTransform)transform;
  }
}