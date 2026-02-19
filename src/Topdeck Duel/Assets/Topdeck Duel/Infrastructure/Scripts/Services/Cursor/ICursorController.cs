using UnityEngine;

namespace Project.Infrastructure.Services
{
  public interface ICursorController
  {
    void SetCursor(Texture2D texture);
  }
}