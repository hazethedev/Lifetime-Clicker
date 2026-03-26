using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class StudyRoom : BaseRoom
{
    [SerializeField] private Transform chair;

    public override string displayName => "Study Room";

    public override RoomType GetRoomType()
    {
        return RoomType.StudyRoom;
    }

    protected override void OnUse(Vector2 tapScreenPosition, List<RoomTask> relatedTasks)
    {
        UIManager.Instance.PlayMoneyAnim(tapScreenPosition);
    }

    protected override void OnRoomSequenceCreate(RoomSequenceCreateEventArgs eventArgs)
    {
        if (eventArgs.task.type == PlayerState.Working)
        {
            float chairTweenDuration = eventArgs.duration * .5f;

            eventArgs.onStart = () => chair.DOLocalRotate(new Vector3(0f, 15f, 0f), chairTweenDuration, RotateMode.LocalAxisAdd);
            eventArgs.onKill = () => chair.DOLocalRotate(Vector3.zero, chairTweenDuration);
        }
    }
}
