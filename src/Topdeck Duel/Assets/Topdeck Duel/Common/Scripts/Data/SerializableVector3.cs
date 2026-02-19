using System;
using UnityEngine;

namespace Project.Common.Data
{
  [Serializable]
  public struct SerializableVector3
  {
    public static SerializableVector3 Zero => new(0, 0, 0);
    
    public float X;
    public float Y;
    public float Z;

    public SerializableVector3(float x, float y, float z = 0)
    {
      X = x;
      Y = y;
      Z = z;
    }

    public static implicit operator Vector3(SerializableVector3 vector) =>
      new(vector.X, vector.Y, vector.Z);
    
    public static implicit operator SerializableVector3(Vector3 vector) =>
      new(vector.x, vector.y, vector.z);

    public override string ToString() => 
      $"X: {X} Y: {Y} Z: {Z}";
  }
}