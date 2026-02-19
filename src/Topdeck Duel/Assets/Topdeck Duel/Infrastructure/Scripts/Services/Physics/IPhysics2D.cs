using UnityEngine;

namespace Project.Infrastructure.Services
{
  public interface IPhysics2D
  {
    bool TryRaycastComponent<T>(Vector2 position, int layerMask, out T component);
    Vector3 GetWorldPosition(Vector2 screenPosition);
    Vector3 GetScreenPosition(Vector3 worldPosition);
    bool TryGetDistance(Vector2 position, out float distance);
  }
}