using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.Animations;

public class GymRoom : BaseRoom
{
    [SerializeField] private Transform _weightBar;
    public override string displayName => "Gym Room";

    Transform _weightBarInitParent;
    Vector3 _weightBarInitPosition;
    Quaternion _weightBarInitRotation;

    void Start()
    {
        _weightBarInitParent = _weightBar.parent;
        _weightBarInitPosition = _weightBar.localPosition;
        _weightBarInitRotation = _weightBar.localRotation;
    }

    public override RoomType GetRoomType()
    {
        return RoomType.GymRoom;
    }

    protected override void OnUse(Vector2 tapScreenPosition, List<RoomTask> relatedTasks)
    {

    }

    Tween _barMoveTween;
    protected override void OnRoomSequenceCreate(RoomSequenceCreateEventArgs eventArgs)
    {
        if (eventArgs.task.type == PlayerState.WeightLifting)
        {
            _weightBar.parent = eventArgs.player.weightRigging;
            _weightBar.eulerAngles = new Vector3(0f, 90f, 0f);
            eventArgs.player.weightRigging.GetComponent<ParentConstraint>().constraintActive = true;

            Utils.KillTweenIfActive(ref _barMoveTween);
            _barMoveTween = _weightBar.DOLocalMove(Vector3.zero, eventArgs.duration);
        }
    }

    protected override void OnLeave()
    {
        _weightBar.parent = _weightBarInitParent;
        _weightBar.localPosition = _weightBarInitPosition;
        _weightBar.localRotation = _weightBarInitRotation;
    }
}
