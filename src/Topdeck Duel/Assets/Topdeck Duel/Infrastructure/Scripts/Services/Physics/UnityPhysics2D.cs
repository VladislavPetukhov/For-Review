using System;
using UnityEngine;

namespace Project.Infrastructure.Services
{
  public class UnityPhysics2D : IPhysics2D
  {
    private readonly Camera _camera;
    private readonly Plane _plane;

    public UnityPhysics2D(Camera camera)
    {
      _camera = camera;
      _plane = new(Vector3.back, 0);
    }

    public Vector3 GetScreenPosition(Vector3 worldPosition) =>
      _camera.WorldToScreenPoint(worldPosition);

    public bool TryGetDistance(Vector2 position, out float distance)
    {
      Ray ray = _camera.ScreenPointToRay(position);

      return _plane.Raycast(ray, out distance);
    }

    public bool TryRaycastComponent<T>(Vector2 position, int layerMask, out T component)
    {
      Ray ray = _camera.ScreenPointToRay(position);
      RaycastHit2D raycastHit = Physics2D.GetRayIntersection(ray, float.PositiveInfinity, layerMask);
      Collider2D collider = raycastHit.collider;

      if (collider != null && collider.TryGetComponent(out component))
        return true;

      component = default;
      return false;
    }

    public Vector3 GetWorldPosition(Vector2 screenPosition)
    {
      Ray ray = _camera.ScreenPointToRay(screenPosition);

      if (!_plane.Raycast(ray, out float distance))
        throw new();

      return ray.GetPoint(distance);
    }
  }
}
