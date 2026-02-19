using System;
using UnityEngine;

namespace Project.Common.Data
{
  [Serializable]
  public struct SerializableVector2
  {
    public float X;
    public float Y;

    public SerializableVector2(float x, float y)
    {
      X = x;
      Y = y;
    }

    public static implicit operator Vector2(SerializableVector2 vector) =>
      new(vector.X, vector.Y);
    
    public static implicit operator SerializableVector2(Vector2 vector) =>
      new(vector.x, vector.y);
    
    public override string ToString() => 
      $"X: {X} Y: {Y}";
  }
}