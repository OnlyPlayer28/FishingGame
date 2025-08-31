using Core.Cameras;
using Core.UI.Elements;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core
{
    public class KeyboardInputEventArgs : EventArgs
    {
        public GameInputState inputState;
        public Keys[] keys;
    }
    public class MouseInputEventArgs : EventArgs
    {
        public GameInputState inputState;
        public Rectangle mouseRect;
        public MouseButton mouseButton;
    }
    public enum GameInputState
    {
        Gameplay,
        UI,
        SemiUI
    }
    public enum MouseButton
    {
        Left = 0, 
        Right = 1
    }
    public static class InputManager
    {
        public static MouseState previousMouseState;
        public static MouseState currentMouseState;

        private static KeyboardState previousKeyobardState;
        public static KeyboardState currentKeyobardState;

        public static EventHandler<KeyboardInputEventArgs> OnKeyboardPressEvent;
        public static EventHandler<MouseInputEventArgs> OnMouseClickEvent;
        public static EventHandler<MouseInputEventArgs> OnMouseDownEvent;
        public static EventHandler<KeyboardInputEventArgs> OnKeyboardDownEvent;

        public static GameInputState inputState { get; set; }

        public static void Update(GameTime gameTime,bool isFocused)
        {
            if (isFocused) 
            {
                if (IsMouseButtonPressed(0) || IsMouseButtonPressed(MouseButton.Right))
                {
                    MouseButton button = IsMouseButtonPressed(0) ? MouseButton.Left : MouseButton.Right;

                    OnMouseClickEvent?.Invoke(null, new MouseInputEventArgs { inputState = inputState, mouseRect = new Rectangle(Mouse.GetState().Position.X, Mouse.GetState().Position.Y, 1, 1), mouseButton = button });
                }
                if(Mouse.GetState().LeftButton == ButtonState.Pressed&&previousMouseState.LeftButton == ButtonState.Pressed)
                {
                    OnMouseDownEvent?.Invoke(null, new MouseInputEventArgs { inputState = inputState, mouseRect = new Rectangle(Mouse.GetState().Position.X, Mouse.GetState().Position.Y, 1, 1), mouseButton = MouseButton.Left });
                }
                if(Mouse.GetState().RightButton == ButtonState.Pressed && previousMouseState.RightButton == ButtonState.Pressed)
                {
                    OnMouseDownEvent?.Invoke(null, new MouseInputEventArgs { inputState = inputState, mouseRect = new Rectangle(Mouse.GetState().Position.X, Mouse.GetState().Position.Y, 1, 1), mouseButton = MouseButton.Right });
                }
                if (Keyboard.GetState().GetPressedKeyCount() > 0 && previousKeyobardState.GetPressedKeyCount() == 0)
                {
                    OnKeyboardPressEvent?.Invoke(null, new KeyboardInputEventArgs { inputState = inputState, keys = Keyboard.GetState().GetPressedKeys() });
                }else  if(Keyboard.GetState().GetPressedKeyCount() > 0 && previousKeyobardState.GetPressedKeyCount() > 0)
                {
                    OnKeyboardDownEvent?.Invoke(null, new KeyboardInputEventArgs { inputState = inputState, keys = Keyboard.GetState().GetPressedKeys() });
                }
            }
            previousMouseState = Mouse.GetState();
            previousKeyobardState = Keyboard.GetState();
        }


        /// <summary>
        /// Don't use for checking input!Subscribe to the events instead.
        /// </summary>
        public static bool IsMouseButtonPressed(MouseButton mouseButton)
        {

            switch ((int)mouseButton)
            {
                case 0:
                    if(Mouse.GetState().LeftButton == ButtonState.Pressed&&previousMouseState.LeftButton == ButtonState.Released) 
                    { return true; }
                    break;
                case 1:
                    if (Mouse.GetState().RightButton == ButtonState.Pressed && previousMouseState.RightButton == ButtonState.Released)
                    { return true; }
                    break;
                default:
                    return false;
            }
            return false;
        }

        public static Vector2 GetMousePosition()
        {
            return new Vector2(Mouse.GetState().X / CameraManager.GetCurrentCamera().zoom, Mouse.GetState().Y / CameraManager.GetCurrentCamera().zoom);
        }

        /// <summary>
        /// Returns a scaled mouse <see cref="Rectangle"/> according to the current <see cref="Camera.zoom"
        /// </summary>
        /// <param name="widthOfMouseRect">Width of a centered square in non-scaled pixels around the mouse cursor</param>
        /// <returns></returns>
        public static Rectangle GetMouseRect(int widthOfMouseRect = 1)
        {
            return new Rectangle((int)(Mouse.GetState().Position.X/CameraManager.GetCurrentCamera().zoom)-(int)(widthOfMouseRect/2), (int)(Mouse.GetState().Position.Y/ CameraManager.GetCurrentCamera().zoom) - (int)(widthOfMouseRect / 2), widthOfMouseRect, widthOfMouseRect);
        }
        /// <summary>
        /// Don't use for checking input!Subscribe to the events instead.
        /// </summary>
        public static bool AreKeysBeingPressedDown(bool allHaveToBePressed = false, params Keys[] keys)
        {
            GetMouseRect();
            foreach (Keys item in keys)
            {
                if (Keyboard.GetState().IsKeyDown(item) && previousKeyobardState.IsKeyUp(item))
                {
                    if(allHaveToBePressed)
                    {
                        continue;
                    }
                    else
                    {
                        return true;
                    }
                }else
                {
                    return false;
                }
            }
            return true;
        }
        /// <summary>
        /// Don't use for checking input!Subscribe to the events instead.
        /// </summary>
        public static bool AreKeysBeingHeldDown(Keys[] keys)
        {

            foreach (Keys item in keys)
            {
                if (currentKeyobardState.IsKeyDown(item) )
                {
                    continue;
                }
                else
                {
                    return false;
                }
            }
            return true;
        }

        public static bool HasScrolledUp() => currentMouseState.ScrollWheelValue < previousMouseState.ScrollWheelValue;
        public static bool HasScrolledDown() => currentMouseState.ScrollWheelValue > previousMouseState.ScrollWheelValue;
    }
}
