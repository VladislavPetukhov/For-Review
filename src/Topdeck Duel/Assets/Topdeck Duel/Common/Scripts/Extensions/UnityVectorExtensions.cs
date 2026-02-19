using Project.Common.Data;
using UnityEngine;

namespace Project.Common.Extensions
{
  public static class UnityVectorExtensions
  {
    public static Quaternion ToQuaternion(this Vector3 vector3) =>
      Quaternion.Euler(vector3);
    
    public static Quaternion ToQuaternion(this SerializableVector3 vector3) =>
      Quaternion.Euler(vector3);
    
    public static Vector3 SetX(this Vector3 v, float x)
    {
      Vector3 tmp = v;
      tmp.x = x;
      v = tmp;
      return v;
    }

    public static Vector3 SetY(this Vector3 v, float y)
    {
      Vector3 tmp = v;
      tmp.y = y;
      v = tmp;
      return v;
    }

    public static Vector3 SetZ(this Vector3 v, float z)
    {
      Vector3 tmp = v;
      tmp.z = z;
      v = tmp;
      return v;
    }

    public static Vector2 SetX(this Vector2 v, float x)
    {
      Vector2 tmp = v;
      tmp.x = x;
      v = tmp;
      return v;
    }

    public static Vector2 SetY(this Vector2 v, float y)
    {
      Vector2 tmp = v;
      tmp.y = y;
      v = tmp;
      return v;
    }
    
    public static Vector3 MultiplyXY(this Vector3 v, float xFactor)
    {
      Vector3 tmp = v;
      tmp.x *= xFactor;
      tmp.y *= xFactor;
      v = tmp;
      return v;
    }

    public static Vector3 AddX(this Vector3 v, float xDelta)
    {
      Vector3 tmp = v;
      tmp.x += xDelta;
      v = tmp;
      return v;
    }

    public static Vector3 AddY(this Vector3 v, float yDelta)
    {
      Vector3 tmp = v;
      tmp.y += yDelta;
      v = tmp;
      return v;
    }

    public static Vector2 AddX(this Vector2 v, float xDelta)
    {
      Vector2 tmp = v;
      tmp.x += xDelta;
      v = tmp;
      return v;
    }

    public static Vector2 AddY(this Vector2 v, float yDelta)
    {
      Vector2 tmp = v;
      tmp.y += yDelta;
      v = tmp;
      return v;
    }
  }
}