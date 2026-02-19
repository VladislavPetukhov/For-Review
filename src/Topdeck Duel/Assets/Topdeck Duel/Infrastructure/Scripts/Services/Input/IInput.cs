using UnityEngine;
using UnityEngine.InputSystem;

namespace Project.Infrastructure.Services
{
  public interface IInput
  {
    bool GetMouseButtonDown(MouseButton mouseButton);
    Vector3 MousePosition();
    float GetHorizontalAxis();
    float GetVerticalAxis();
    float GetMouseScrollDelta();
    bool GetMouseButton(MouseButton mouseButton);
    bool GetMouseButtonUp(MouseButton mouseButton);
    bool GetKeyDown(Key key);
    bool GetKey(Key key);
    int TouchCount();
    Vector2 GetTouchPosition(int touchIndex);
    bool IsMousePresent();
  }
}
