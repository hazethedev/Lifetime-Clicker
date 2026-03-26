using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputManager : Singleton<InputManager>
{
    private const float DEFAULT_SWIPE_THRESHOLD = 100f;
    private const float DEFAULT_TAP_THRESHOLD = .2f;
    private const float SWIPE_DIRECTION_DECIDER = 2f;

    public bool isActive = true;
    public float swipeThreshold;
    public float tapThreshold;
    public SwipeEventFlags swipeEventFlags = SwipeEventFlags.Everything;

    public void OnFingerTap(Lean.Touch.LeanFinger finger)
    {
        if (isActive) GameManager.Instance.inGameEventChannel.RaiseFingerTapEvent(finger.ScreenPosition);
    }

    public void OnFingerSwipe(Vector2 delta)
    {
        if (isActive)
        {
            SwipeDirection dir = GetSwipeDirection(delta);

            bool eventShouldFire = dir switch
            {
                SwipeDirection.Left => swipeEventFlags.HasFlag(SwipeEventFlags.Left),
                SwipeDirection.Right => swipeEventFlags.HasFlag(SwipeEventFlags.Right),
                SwipeDirection.Up => swipeEventFlags.HasFlag(SwipeEventFlags.Up),
                SwipeDirection.Down => swipeEventFlags.HasFlag(SwipeEventFlags.Down),
                _ => false
            };

            if (eventShouldFire) GameManager.Instance.inGameEventChannel.RaiseSwipeEvent(dir);
        }
    }

    SwipeDirection GetSwipeDirection(Vector2 delta)
    {
        // Checking the direction of up-down or left-right

        if (Mathf.Abs(delta.x) >= Mathf.Abs(delta.y) * SWIPE_DIRECTION_DECIDER)
        {
            // Checking the swipe action is left or right
            if (delta.x > 0) return SwipeDirection.Right;
            else return SwipeDirection.Left;
        }
        else if (Mathf.Abs(delta.y) >= Mathf.Abs(delta.x) * SWIPE_DIRECTION_DECIDER)
        {
            // Checking the swipe action is up or down
            if (delta.y > 0) return SwipeDirection.Up;
            else return SwipeDirection.Down;
        }
        else return SwipeDirection.None;
    }
}

public enum SwipeDirection
{
    None,
    Up,
    Down,
    Left,
    Right
}

[System.Flags]
public enum SwipeEventFlags
{
    None = 0,
    Everything = 30,
    Up = 2,
    Down = 4,
    Left = 8,
    Right = 16
}
