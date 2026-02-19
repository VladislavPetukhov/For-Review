using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using Key = UnityEngine.InputSystem.Key;

namespace Project.Infrastructure.Services
{
  public class UnityInput : IInput
  {
    private delegate ButtonControl ButtonSelector(Mouse mouse);

    private static readonly Dictionary<MouseButton, ButtonSelector> ButtonMap = new()
    {
      { MouseButton.Left, mouse => mouse.leftButton },
      { MouseButton.Right, mouse => mouse.rightButton },
      { MouseButton.Middle, mouse => mouse.middleButton }
    };

    public bool GetMouseButtonDown(MouseButton mouseButton)
    {
      return GetMouseButtonState(mouseButton, button => button.wasPressedThisFrame);
    }

    public bool GetMouseButton(MouseButton mouseButton)
    {
      return GetMouseButtonState(mouseButton, button => button.isPressed);
    }

    public bool GetMouseButtonUp(MouseButton mouseButton)
    {
      return GetMouseButtonState(mouseButton, button => button.wasReleasedThisFrame);
    }

    private bool GetMouseButtonState(MouseButton mouseButton, Func<ButtonControl, bool> stateSelector)
    {
      Mouse mouse = Mouse.current;

      if (mouse == null)
        return false;

      if (!ButtonMap.TryGetValue(mouseButton, out ButtonSelector selector))
        throw new ArgumentOutOfRangeException(nameof(mouseButton), mouseButton, null);

      ButtonControl button = selector(mouse);
      return stateSelector(button);
    }

    public float GetHorizontalAxis()
    {
      Keyboard keyboard = Keyboard.current;

      if (keyboard == null)
        return 0f;

      float value = 0f;

      if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
        value -= 1f;

      if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
        value += 1f;

      return Mathf.Clamp(value, -1f, 1f);
    }

    public float GetVerticalAxis()
    {
      Keyboard keyboard = Keyboard.current;
      
      if (keyboard == null)
        return 0f;

      float value = 0f;

      if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
        value -= 1f;
      
      if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
        value += 1f;

      return Mathf.Clamp(value, -1f, 1f);
    }

    public Vector3 MousePosition()
    {
      Mouse mouse = Mouse.current;
      
      if (mouse == null)
        return Vector3.zero;

      Vector2 pos = mouse.position.ReadValue();
      return new(pos.x, pos.y, 0f);
    }

    public float GetMouseScrollDelta()
    {
      Mouse mouse = Mouse.current;
      
      if (mouse == null)
        return 0f;

      return mouse.scroll.ReadValue().y;
    }

    public bool GetKeyDown(Key key)
    {
      Keyboard keyboard = Keyboard.current;
      
      if (keyboard == null)
        return false;

      KeyControl control = keyboard[key];
      
      if (control == null)
        return false;

      return control.wasPressedThisFrame;
    }

    public bool GetKey(Key key)
    {
      Keyboard keyboard = Keyboard.current;
      
      if (keyboard == null)
        return false;

      KeyControl control = keyboard[key];
      
      if (control == null)
        return false;

      return control.isPressed;
    }

    public int TouchCount()
    {
      Touchscreen touchscreen = Touchscreen.current;

      if (touchscreen == null)
        return 0;

      int touchCount = 0;

      foreach (TouchControl touch in touchscreen.touches)
      {
        if (touch == null)
          continue;

        if (touch.press.isPressed)
          touchCount++;
      }

      return touchCount;
    }

    public Vector2 GetTouchPosition(int touchIndex)
    {
      Touchscreen touchscreen = Touchscreen.current;

      if (touchscreen == null)
        throw new InvalidOperationException("Touchscreen is not available.");

      int activeTouchIndex = 0;

      foreach (TouchControl touch in touchscreen.touches)
      {
        if (touch == null)
          continue;

        if (!touch.press.isPressed)
          continue;

        if (activeTouchIndex == touchIndex)
        {
          Vector2 position = touch.position.ReadValue();
          return position;
        }

        activeTouchIndex++;
      }

      throw new ArgumentOutOfRangeException(nameof(touchIndex), touchIndex, null);
    }

    public bool IsMousePresent()
    {
      Mouse mouse = Mouse.current;

      return mouse != null;
    }
  }
}
