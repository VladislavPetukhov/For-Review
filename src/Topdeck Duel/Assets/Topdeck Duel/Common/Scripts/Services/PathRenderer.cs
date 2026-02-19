using System;
using System.Collections.Generic;
using System.Globalization;
using Project.Common.Extensions;
using UnityEngine;

namespace Project.Common.Services
{
  public class PathRenderer : MonoBehaviour, IPathRenderer
  {
    [SerializeField] private LineRenderer _lineRenderer;

    public void SetColorGradient(Gradient colorGradient)
    {
      _lineRenderer.colorGradient = colorGradient;
    }
    
    public void Reset()
    {
      _lineRenderer.loop = false;
      _lineRenderer.positionCount = 0;
    }

    public void DrawLine(Vector3 startPoint, Vector3 endPoint, bool useWorldSpace)
    {
      _lineRenderer.loop = false;
      _lineRenderer.positionCount = 2;
      _lineRenderer.SetPosition(0, startPoint);
      _lineRenderer.SetPosition(1, endPoint);
      _lineRenderer.useWorldSpace = useWorldSpace;
    }
    
    public void DrawPoints(List<Vector3> points, bool useWorldSpace)
    {
      _lineRenderer.loop = false;
      _lineRenderer.positionCount = points.Count;
      for (int i = 0; i < points.Count; i++) 
        _lineRenderer.SetPosition(i, points[i]);
      _lineRenderer.useWorldSpace = useWorldSpace;
    }

    public void DrawTriangle(Vector3 p1, Vector3 p2, Vector3 p3, bool loop, bool useWorldSpace)
    {
      _lineRenderer.loop = loop;
      _lineRenderer.positionCount = 3;

      _lineRenderer.SetPosition(0, p1);
      _lineRenderer.SetPosition(1, p2);
      _lineRenderer.SetPosition(2, p3);
      _lineRenderer.useWorldSpace = useWorldSpace;
    }

    public void DrawArc(Vector3 point, float radius, int resolutionPerRadius, bool useWorldSpace, float arc)
    {
      if (arc > 360)
        throw new ArgumentOutOfRangeException(nameof(arc), arc.ToString(CultureInfo.InvariantCulture));

      int resolution = (radius * resolutionPerRadius * (arc / 360f)).ToInt();

      _lineRenderer.loop = true;
      _lineRenderer.positionCount = resolution + 1;
      _lineRenderer.useWorldSpace = useWorldSpace;

      float halfArc = arc / 2f;
      float startAngle = 180f - halfArc;

      float angle = startAngle;
      float additionalAngle = 2f * Mathf.PI * (arc / 360f) / resolution;

      _lineRenderer.SetPosition(0, point);

      for (int i = 1; i <= resolution; i++)
      {
        float x = radius * Mathf.Cos(angle);
        float y = radius * Mathf.Sin(angle);

        Vector3 circlePoint = point + new Vector3(x, y, 0f);
        _lineRenderer.SetPosition(i, circlePoint);

        angle += additionalAngle;
      }
    }

    public void DrawCube(Vector3 point, float side, bool useWorldSpace)
    {
      Vector3 p1 = point + new Vector3(-side / 2, -side / 2, 0f);
      Vector3 p2 = point + new Vector3(-side / 2, side / 2, 0f);
      Vector3 p3 = point + new Vector3(side / 2, side / 2, 0f);
      Vector3 p4 = point + new Vector3(side / 2, -side / 2, 0f);

      DrawRectangle(p1, p2, p3, p4, true, useWorldSpace);
    }

    public void DrawRectangle(Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, bool loop, bool useWorldSpace)
    {
      _lineRenderer.loop = loop;
      _lineRenderer.positionCount = 4;

      _lineRenderer.SetPosition(0, p1);
      _lineRenderer.SetPosition(1, p2);
      _lineRenderer.SetPosition(2, p3);
      _lineRenderer.SetPosition(3, p4);
      _lineRenderer.useWorldSpace = useWorldSpace;
    }

    public void DrawCircle(Vector3 point, float radius, int resolutionPerRadius, bool useWorldSpace)
    {
      int resolution = (radius * resolutionPerRadius).ToInt();

      _lineRenderer.loop = true;
      _lineRenderer.positionCount = resolution;
      _lineRenderer.useWorldSpace = useWorldSpace;

      float angle = 0f;
      float additionalAngle = 2f * Mathf.PI / resolution;

      for (int i = 0; i < resolution; i++)
      {
        float x = radius * Mathf.Cos(angle);
        float y = radius * Mathf.Sin(angle);

        Vector3 circlePoint = point + new Vector3(x, y, 0f);
        _lineRenderer.SetPosition(i, circlePoint);

        angle += additionalAngle;
      }
    }
  }
}