using System;
using Project.Common.Data;
using UnityEngine;
using Vector2 = System.Numerics.Vector2;

namespace Project.Common.Extensions
{
  public static class NumericExtensions
  {
    /// <summary>
    /// 1 - active ability, 2 - passive ability, 3 - item active ability, 4 - item passive ability
    /// </summary>
    /// <param name="packType"></param>
    /// <param name="itemIndex"></param>
    /// <param name="abilityType"></param>
    /// <returns></returns>
    public static int PackedWith(this int packType, int itemIndex, int abilityType)
    {
      if (packType < 1 || packType > 4)
        throw new ArgumentOutOfRangeException(nameof(packType), packType.ToString());
      if (itemIndex < 1 || itemIndex > 4)
        throw new ArgumentOutOfRangeException(nameof(itemIndex), itemIndex.ToString());
      if (abilityType < 0 || abilityType >= 1 << 28)
        throw new ArgumentOutOfRangeException(nameof(abilityType), abilityType.ToString());

      return (abilityType << 4) | ((itemIndex - 1) << 2) | ((packType - 1) & 0x3);
    }
    
    public static int PackedWith(this int packType, int abilityType) => 
      packType.PackedWith(1, abilityType);

    public static (int first, int second, int third) Unpack(this int packed)
    {
      int first = (packed & 0x3) + 1;
      int second = ((packed >> 2) & 0x3) + 1;
      int third = (int)((uint)packed >> 4);
      return (first, second, third);
    }

    public static bool IsClockwise(this int direction)
    {
      if (direction == 0)
        throw new ArgumentOutOfRangeException();

      return direction > 0;
    }

    public static int ToInt(this Enum @enum) =>
      Convert.ToInt32(@enum);
    
    public static int Sign(this int value) =>
      value == 0 ? 0 : value > 0 ? 1 : -1;

    public static Vector3 ToVector3(this float value) =>
      new(value, value, value);

    public static Vector3 ToVector3(this int value) =>
      new(value, value, value);

    public static int Clamp(this int value, int minValue, int maxValue) =>
      Mathf.Clamp(value, minValue, maxValue);
    
    public static byte ToByte(this int number) => 
      Convert.ToByte(number);

    public static decimal ToDecimal(this float number) =>
      Convert.ToDecimal(number);

    public static float ToFloat(this decimal number) =>
      Convert.ToSingle(number);

    public static float ToFloat(this int number) =>
      Convert.ToSingle(number);

    public static float RoundToGrid(this float number, int length)
    {
      if (length == 0)
        return 0;

      if (length % 2 == 0)
        return number.ToInt();

      return (number - 0.5f).ToInt() + 0.5f;
    }

    public static float DistanceSquaredTo(this Vector3 position, Vector3 otherPosition) =>
      (position - otherPosition).sqrMagnitude;

    public static Vector3 RoundToGrid(this Vector3 position, int width, int height, int depth = 0) =>
      new(position.x.RoundToGrid(width), position.y.RoundToGrid(height), position.z.RoundToGrid(depth));

    public static int ToInt(this double number) =>
      Convert.ToInt32(number);

    public static int ToInt(this float number) =>
      Convert.ToInt32(number);

    public static float Abs(this float number) =>
      Mathf.Abs(number);

    public static bool Approximately(this float number, float value) =>
      Mathf.Approximately(number, value);

    public static float Round(this float number, int decimals) =>
      Math.Round(number.ToDecimal(), decimals).ToFloat();

    public static int CeilToInt(this float number) =>
      Mathf.CeilToInt(number);

    public static float Squared(this float number) =>
      number * number;

    public static bool IsInCircle(this UnityEngine.Vector2 point, UnityEngine.Vector2 circleOrigin, float circleRadius) =>
      (point - circleOrigin).sqrMagnitude <= circleRadius.Squared();

    public static UnityEngine.Vector2 Round(this UnityEngine.Vector2 vector, int decimals) =>
      new(vector.x.Round(decimals), vector.y.Round(decimals));

    public static UnityEngine.Vector2 RoundToInt(this UnityEngine.Vector2 vector) =>
      new(vector.x.ToInt(), vector.y.ToInt());

    public static Vector2 ToSystemVector2(this UnityEngine.Vector2 vector) =>
      new(vector.x, vector.y);

    public static Vector2 ToSystemVector2(this Vector3 vector) =>
      new(vector.x, vector.y);

    public static SerializableVector2 ToSerializableVector2(this UnityEngine.Vector2 vector) =>
      new(vector.x, vector.y);

    public static SerializableVector3 ToSerializableVector3(this Vector3 vector) =>
      new(vector.x, vector.y, vector.z);

    public static Vector3 ToUnityVector3(this Vector2 vector) =>
      new(vector.X, vector.Y, 0);

    public static float Tolerance(this int zero) =>
      0.0001f;

    public static bool ApproximatelyEqual(this float a, float b) =>
      Mathf.Approximately(a, b);

    public static Vector3 ToUnityVector3(this SerializableVector2 vector) =>
      new(vector.X, vector.Y, 0);

    public static Vector3 ToUnityVector3(this SerializableVector3 vector) =>
      new(vector.X, vector.Y, 0);

    public static Vector3[] GetCirclePoints(this Vector3 point, float startAngle, float radius, int resolutionPerRadius)
    {
      int resolution = (radius * resolutionPerRadius).ToInt();
      Vector3[] positions = new Vector3[resolution];

      float angle = startAngle;

      for (int i = 0; i < resolution; i++)
      {
        float x = radius * Mathf.Cos(angle);
        float y = radius * Mathf.Sin(angle);

        positions[i] = point + new Vector3(x, y, 0f);

        angle += 2f * Mathf.PI / resolution;
      }

      return positions;
    }

    public static Vector3 ClosestTo(this Vector3[] points, Vector3 target)
    {
      Vector3? closestPoint = null;
      float closestDistanceSquared = 0;

      for (int index = 0; index < points.Length; index++)
      {
        Vector3 nextPoint = points[index];
        float distanceSquared = (nextPoint - target).sqrMagnitude;

        if (closestPoint.HasValue && distanceSquared >= closestDistanceSquared)
          continue;

        closestPoint = nextPoint;
        closestDistanceSquared = distanceSquared;
      }

      return closestPoint.Value;
    }

    public static int ClosestIndex(this Vector3[] points, Vector3 target)
    {
      Vector3? closestPoint = null;
      float closestDistanceSquared = 0;
      int closestIndex = 0;

      for (int index = 0; index < points.Length; index++)
      {
        Vector3 nextPoint = points[index];
        float distanceSquared = (nextPoint - target).sqrMagnitude;

        if (closestPoint.HasValue && distanceSquared >= closestDistanceSquared)
          continue;

        closestPoint = nextPoint;
        closestDistanceSquared = distanceSquared;
      }

      return closestIndex;
    }

    public static float ToRadians(this float degrees) =>
      Mathf.PI / 180 * degrees;

    public static int Sign(this float value) =>
      value == 0 ? 0 : value > 0 ? 1 : -1;

    public static double ToDegrees(this float radians) =>
      180 / Math.PI * radians;

    public static float ToSingle(this double value) =>
      Convert.ToSingle(value);

    public static int FloorToInt(this float value) =>
      (int)Math.Floor(value);

    public static Vector2 Left(this Vector2 value) =>
      -Right(value);

    public static Vector2 Right(this Vector2 value) => new(value.Y, -value.X);

    public static bool FromLeftTo(this Vector2 point, Vector2 vector) =>
      -vector.X * point.Y + vector.Y * point.X < 0;

    public static bool IsFromLeftToLine(this Vector3 c, Vector3 a, Vector3 b) =>
      (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x) > 0;

    public static bool IsFromRightToLine(this Vector3 c, Vector3 a, Vector3 b) =>
      !IsFromLeftToLine(c, a, b);

    public static bool FromLeftTo(this Vector3 point, Vector3 vector) =>
      -vector.x * point.y + vector.y * point.x < 0;

    public static bool FromRightTo(this Vector2 point, Vector2 vector) =>
      !FromLeftTo(point, vector);

    public static T Clamp<T>(this T value, T min, T max) where T : IComparable<T>
    {
      if (value.CompareTo(min) < 0)
        return min;

      if (value.CompareTo(max) > 0)
        return max;

      return value;
    }

    public static int ClampPositive(this int value) =>
      value <= 0 ? 0 : value;

    public static int Abs(this int value) =>
      Mathf.Abs(value);

    public static float ClampPositive(this float value) =>
      value <= 0 ? 0 : value;

    public static float Clamp01(this float value) =>
      Mathf.Clamp01(value);

    public static Vector3 Clamp(this Vector3 vector3, float minValue, float maxValue)
    {
      return new(
        vector3.x.Clamp(minValue, maxValue),
        vector3.y.Clamp(minValue, maxValue),
        vector3.z.Clamp(minValue, maxValue));
    }

    public static float ClampAngle(this float current, float min, float max)
    {
      float dtAngle = Mathf.Abs(((min - max) + 180) % 360 - 180);
      float hdtAngle = dtAngle * 0.5f;
      float midAngle = min + hdtAngle;

      float offset = Mathf.Abs(Mathf.DeltaAngle(current, midAngle)) - hdtAngle;

      if (offset > 0)
        current = Mathf.MoveTowardsAngle(current, midAngle, offset);

      return current;
    }

    public static Quaternion ClampEulerZ(this Quaternion rotation, float min, float max)
    {
      Vector3 eulerAngles = rotation.eulerAngles;
      float clampedZ = eulerAngles.z.ClampAngle(min, max);
      return Quaternion.Euler(0, 0, clampedZ);
    }

    public static bool LineLineIntersection(Vector3 linePoint1, Vector3 lineVec1,
      Vector3 linePoint2, Vector3 lineVec2, out Vector3 intersection)
    {
      Vector3 lineVec3 = linePoint2 - linePoint1;
      Vector3 crossVec1and2 = Vector3.Cross(lineVec1, lineVec2);
      Vector3 crossVec3and2 = Vector3.Cross(lineVec3, lineVec2);

      float planarFactor = Vector3.Dot(lineVec3, crossVec1and2);

      //is coplanar, and not parallel
      if (Mathf.Abs(planarFactor) < 0.Tolerance()
          && crossVec1and2.sqrMagnitude > 0.Tolerance())
      {
        float s = Vector3.Dot(crossVec3and2, crossVec1and2)
                  / crossVec1and2.sqrMagnitude;
        intersection = linePoint1 + (lineVec1 * s);
        return true;
      }
      else
      {
        intersection = Vector3.zero;
        return false;
      }
    }

    public static T ClampMax<T>(this T value, T max) where T : IComparable<T>
    {
      if (value.CompareTo(max) > 0)
        return max;

      return value;
    }

    public static T ClampMin<T>(this T value, T min) where T : IComparable<T>
    {
      if (value.CompareTo(min) < 0)
        return min;

      return value;
    }

    public static Vector2 Truncate(this Vector2 original, float max)
    {
      if (original.LengthSquared() > max.Squared())
        return Vector2.Normalize(original) * max;

      return original;
    }

    public static Vector2[] GetCircleIntersections(Vector2 center1, Vector2 center2, double radius1, double? radius2 = null)
    {
      (double r1, double r2) = (radius1, radius2 ?? radius1);
      (double x1, double y1, double x2, double y2) = (center1.X, center1.Y, center2.X, center2.Y);
      // d = distance from center1 to center2
      double d = Math.Sqrt(Math.Pow(x1 - x2, 2) + Math.Pow(y1 - y2, 2));
      // Return an empty array if there are no intersections
      if (!(Math.Abs(r1 - r2) <= d && d <= r1 + r2))
      {
        return Array.Empty<Vector2>();
      }

      // Intersections i1 and possibly i2 exist
      double dsq = d * d;
      (double r1Sq, double r2Sq) = (r1 * r1, r2 * r2);
      double r1SqR2Sq = r1Sq - r2Sq;
      double a = r1SqR2Sq / (2 * dsq);
      double c = Math.Sqrt(2 * (r1Sq + r2Sq) / dsq - (r1SqR2Sq * r1SqR2Sq) / (dsq * dsq) - 1);

      double fx = (x1 + x2) / 2 + a * (x2 - x1);
      double gx = c * (y2 - y1) / 2;

      double fy = (y1 + y2) / 2 + a * (y2 - y1);
      double gy = c * (x1 - x2) / 2;

      Vector2 i1 = new((float)(fx + gx), (float)(fy + gy));
      Vector2 i2 = new((float)(fx - gx), (float)(fy - gy));

      return i1 == i2 ? new[] { i1 } : new[] { i1, i2 };
    }

    public static Vector2 ClosestPointOnEdge(this Vector2 point, Vector2 edgeP1, Vector2 edgeP2)
    {
      float x = point.X;
      float y = point.Y;

      float x1 = edgeP1.X;
      float y1 = edgeP1.Y;

      float x2 = edgeP2.X;
      float y2 = edgeP2.Y;

      float a = x - x1;
      float b = y - y1;
      float c = x2 - x1;
      float d = y2 - y1;

      float dot = a * c + b * d;
      float lenSq = c * c + d * d;

      float param = -1;

      if (lenSq != 0) //in case of 0 length line
        param = dot / lenSq;

      float xx, yy;

      if (param < 0)
      {
        xx = x1;
        yy = y1;
      }
      else if (param > 1)
      {
        xx = x2;
        yy = y2;
      }
      else
      {
        xx = x1 + param * c;
        yy = y1 + param * d;
      }

      return new(xx, yy);
    }

    private static Boolean OnSegment(Vector2 p, Vector2 q, Vector2 r)
    {
      if (q.X <= Math.Max(p.X, r.X) && q.X >= Math.Min(p.X, r.X) &&
          q.Y <= Math.Max(p.Y, r.Y) && q.Y >= Math.Min(p.Y, r.Y))
        return true;

      return false;
    }

    // To find orientation of ordered triplet (p, q, r).
    // The function returns following values
    // 0 --> p, q and r are collinear
    // 1 --> Clockwise
    // 2 --> Counterclockwise
    private static int Orientation(Vector2 p, Vector2 q, Vector2 r)
    {
      // See https://www.geeksforgeeks.org/orientation-3-ordered-points/
      // for details of below formula.
      float val = (q.Y - p.Y) * (r.X - q.X) -
                  (q.X - p.X) * (r.Y - q.Y);

      if (val == 0) return 0; // collinear

      return (val > 0) ? 1 : 2; // clock or counterclockwise
    }

    // The main function that returns true if line segment 'p1q1'
    // and 'p2q2' intersect.
    public static Boolean DoIntersect(Vector2 p1, Vector2 q1, Vector2 p2, Vector2 q2)
    {
      // Find the four orientations needed for general and
      // special cases
      int o1 = Orientation(p1, q1, p2);
      int o2 = Orientation(p1, q1, q2);
      int o3 = Orientation(p2, q2, p1);
      int o4 = Orientation(p2, q2, q1);

      // General case
      if (o1 != o2 && o3 != o4)
        return true;

      // Special Cases
      // p1, q1 and p2 are collinear and p2 lies on segment p1q1
      if (o1 == 0 && OnSegment(p1, p2, q1)) return true;

      // p1, q1 and q2 are collinear and q2 lies on segment p1q1
      if (o2 == 0 && OnSegment(p1, q2, q1)) return true;

      // p2, q2 and p1 are collinear and p1 lies on segment p2q2
      if (o3 == 0 && OnSegment(p2, p1, q2)) return true;

      // p2, q2 and q1 are collinear and q1 lies on segment p2q2
      if (o4 == 0 && OnSegment(p2, q1, q2)) return true;

      return false; // Doesn't fall in any of the above cases
    }
  }
}