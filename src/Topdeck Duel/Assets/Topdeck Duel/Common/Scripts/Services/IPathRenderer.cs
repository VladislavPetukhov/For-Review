using System.Collections.Generic;
using UnityEngine;

namespace Project.Common.Services
{
  public interface IPathRenderer
  {
    void DrawLine(Vector3 startPoint, Vector3 endPoint, bool useWorldSpace);
    void DrawCircle(Vector3 point, float radius, int resolutionPerRadius, bool useWorldSpace);
    void Reset();
    void DrawPoints(List<Vector3> points, bool useWorldSpace);
    void SetColorGradient(Gradient colorGradient);
  }
}