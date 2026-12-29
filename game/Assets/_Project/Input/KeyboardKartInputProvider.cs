using UnityEngine;
using UnityEngine.InputSystem;

namespace PitlaneManager.Input
{
    /// <summary>
    /// Zero-asset keyboard input provider using Unity Input System (W/S or Up/Down, A/D or Left/Right).
    /// </summary>
    public sealed class KeyboardKartInputProvider : MonoBehaviour, IKartInputProvider
    {
        public float Throttle { get; private set; }
        public float Brake { get; private set; }
        public float Steer { get; private set; }

        private void Update()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                Throttle = 0f;
                Brake = 0f;
                Steer = 0f;
                return;
            }

            bool throttlePressed = keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed;
            bool brakePressed = keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed;
            bool leftPressed = keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed;
            bool rightPressed = keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed;

            Throttle = throttlePressed ? 1f : 0f;
            Brake = brakePressed ? 1f : 0f;

            float steer = 0f;
            if (leftPressed) steer -= 1f;
            if (rightPressed) steer += 1f;
            Steer = steer;
        }
    }
}
