using System.Collections;
using System.Collections.Generic;

using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(menuName = "Event Channels/In Game Event Channel")]
public class InGameEventChannel : ScriptableObject
{
    // Game states
    public UnityAction GameStartedEvent;
    public UnityAction LevelStartedEvent;
    public UnityAction LevelAccomplishedEvent;
    public UnityAction LevelFailedEvent;

    public UnityAction<int> MoneyUpdatedEvent;

    public UnityAction<PlayerState, PlayerState> PlayerStateChangedEvent;

    public UnityAction<Vector2> FingerTapEvent;
    public UnityAction<SwipeDirection> SwipeEvent;
    public UnityAction<BaseRoom> RoomChangedEvent;
    public UnityAction<float, BaseRoom> ExperienceAddEvent;
    public UnityAction<BaseRoom> RoomLevelChangedEvent;
    public UnityAction<RoomTask> RoomTaskCreateEvent;
    public UnityAction<float, RoomTask> RoomTaskSatisfyEvent;
    public UnityAction<RoomTask> RoomTaskCompleteEvent;

    public void RaiseGameStartedEvent()
    {
        GameStartedEvent?.Invoke();
    }

    public void RaiseLevelStartedEvent()
    {
        LevelStartedEvent?.Invoke();
    }

    public void RaiseLevelAccomplishedEvent()
    {
        LevelAccomplishedEvent?.Invoke();
    }

    public void RaiseLevelFailedEvent()
    {
        LevelFailedEvent?.Invoke();
    }

    public void RaiseMoneyUpdatedEvent(int updateAmount)
    {
        MoneyUpdatedEvent?.Invoke(updateAmount);
    }

    public void RaisePlayerStateChangedEvent(PlayerState pre, PlayerState cur)
    {
        PlayerStateChangedEvent?.Invoke(pre, cur);
    }

    public void RaiseFingerTapEvent(Vector2 screenPosition)
    {
        FingerTapEvent?.Invoke(screenPosition);
    }

    public void RaiseSwipeEvent(SwipeDirection direction)
    {
        SwipeEvent?.Invoke(direction);
    }

    public void RaiseRoomChangedEvent(BaseRoom room)
    {
        RoomChangedEvent?.Invoke(room);
    }

    public void RaiseExperienceAddEvent(float amount, BaseRoom room)
    {
        ExperienceAddEvent?.Invoke(amount, room);
    }

    public void RaiseRoomLevelChangedEvent(BaseRoom room)
    {
        RoomLevelChangedEvent?.Invoke(room);
    }

    public void RaiseRoomTaskCreateEvent(RoomTask task)
    {
        RoomTaskCreateEvent?.Invoke(task);
    }

    public void RaiseRoomTaskSatisfyEvent(float byValue, RoomTask task)
    {
        RoomTaskSatisfyEvent?.Invoke(byValue, task);
    }

    public void RaiseRoomTaskCompleteEvent(RoomTask task)
    {
        RoomTaskCompleteEvent?.Invoke(task);
    }
}


