using UnityEngine;

namespace Project.Infrastructure.Services
{
  public class CursorController : ICursorController
  {
    public void SetCursor(Texture2D texture)
    {
      Cursor.SetCursor(texture, Vector2.zero, CursorMode.Auto);
    }
  }
}