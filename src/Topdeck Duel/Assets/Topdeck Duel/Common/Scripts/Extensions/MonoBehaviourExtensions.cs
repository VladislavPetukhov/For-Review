using UnityEngine;

namespace Project.Common.Extensions
{
  public static class MonoBehaviourExtensions
  {
    public static void DestroyGameObject(this MonoBehaviour instance)
    {
      if (instance)
        Object.Destroy(instance.gameObject);
    }
    
    public static RectTransform ParentRectTransform(this MonoBehaviour instance) =>
      instance.transform.parent.ToRectTransform();
    
    public static void SetAnchoredPosition(this MonoBehaviour instance, Vector2 anchoredPosition) =>
      instance.RectTransform().anchoredPosition = anchoredPosition;
    
    public static void SetActive(this Component instance, bool isActive) =>
      instance.gameObject.SetActive(isActive);

    public static void SetParent(this Component instance, Transform parent) =>
      instance.transform.SetParent(parent);

    public static bool ActiveSelf(this MonoBehaviour instance) =>
      instance.gameObject.activeSelf;
    
    public static RectTransform RectTransform(this MonoBehaviour instance) =>
      instance.transform.ToRectTransform();
    
    public static Vector3 Position(this MonoBehaviour instance) =>
      instance.transform.position;
    
    public static void SetLocalZ(this Component instance, float z) => 
      instance.transform.localPosition = instance.transform.localPosition.SetZ(z);
  }
}