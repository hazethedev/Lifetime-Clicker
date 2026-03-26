using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class Onboarding : MonoBehaviour
{
    [SerializeField] private RectTransform _onboardingPanel;
    [SerializeField] private Image _maskImage;
    [SerializeField] private Image _maskedBackground;
    [SerializeField] private RectTransform _tutorialHandParent;
    [SerializeField] private RectTransform _swipeImage;
    [SerializeField] private InGameEventChannel _inGameEventChannel;
    [SerializeField] private PlayerController _player;

    Sequence _tutorialSequence;

    Dictionary<PlayerState, TaskIndicatorData> taskIndicatorDataDictionary;

    private void Awake()
    {
        _inGameEventChannel.RoomTaskCreateEvent += OnRoomTaskCreate;
        _inGameEventChannel.RoomTaskCompleteEvent += OnRoomTaskComplete;
        _inGameEventChannel.SwipeEvent += OnSwipe;
        _player.RoomSequenceCreateEvent += OnRoomSequenceCreate;
    }

    private void Start()
    {
        taskIndicatorDataDictionary = new Dictionary<PlayerState, TaskIndicatorData>();

        if (JSONDataManager.Instance.data.onboardingDone)
        {
            Destroy(gameObject);
        }
        else
        {
            InputManager.Instance.isActive = false;
            RoomTaskSystem.Instance.Disable();

            _maskImage.rectTransform.localPosition = Vector3.zero;
            _maskImage.rectTransform.localScale = Vector3.one * 15f;
            StartCoroutine(FireTaskWithDelay());
        }
    }

    private void OnDestroy()
    {
        _inGameEventChannel.RoomTaskCreateEvent -= OnRoomTaskCreate;
        _inGameEventChannel.RoomTaskCompleteEvent -= OnRoomTaskComplete;
        _inGameEventChannel.SwipeEvent -= OnSwipe;
        _player.RoomSequenceCreateEvent -= OnRoomSequenceCreate;
    }

    IEnumerator FireTaskWithDelay()
    {
        yield return Utils.GetWaitForSeconds(1f);

        InGameTask sleepingTask = RoomTaskSystem.Instance.settings.inGameTasks.Find(task => task.taskType.Equals(PlayerState.Sleeping));
        RoomTaskSystem.Instance.FireTaskManually(new RoomTask(sleepingTask.taskType, sleepingTask.requiredRoom, sleepingTask.bubble, sleepingTask.fillerColor, sleepingTask.requiredStamina, 1f));

        //yield return Utils.GetWaitForSeconds(1f);

        //InGameTask poopTask = RoomTaskSystem.Instance.settings.inGameTasks.Find(task => task.taskType.Equals(PlayerState.Peeing));
        //RoomTaskSystem.Instance.FireTaskManually(new RoomTask(poopTask.taskType, poopTask.requiredRoom, poopTask.bubble, poopTask.fillerColor, poopTask.requiredStamina, 1f));

        //yield return Utils.GetWaitForSeconds(1f);

        //InGameTask workTask = RoomTaskSystem.Instance.settings.inGameTasks.Find(task => task.taskType.Equals(PlayerState.Working));
        //RoomTaskSystem.Instance.FireTaskManually(new RoomTask(workTask.taskType, workTask.requiredRoom, workTask.bubble, workTask.fillerColor, workTask.requiredStamina, 1f));
    }

    bool tutorialStarted = false;
    bool firstTaskStarted = false;
    
    private void OnRoomTaskCreate(RoomTask task)
    {
        if (!firstTaskStarted)
        {
            firstTaskStarted = true;
            HandleFirstTask(task);
        }

        

        Outline outlinable = RoomManager.Instance.rooms
            .Find(room => room.GetRoomType().Equals(task.requiredRoom))
            .roomStatesActive
            .Find(roomState => roomState.playerState.Equals(task.type))
            .outlinable;

        Tween outlineTween = DOVirtual.Float(1f, 0f, .75f, floatValue =>
        {
            Color color = outlinable.OutlineColor;
            color.a = floatValue;
            outlinable.OutlineColor = color;
        }).OnStart(() => outlinable.enabled = true).SetLoops(-1, LoopType.Yoyo);

        GameObject arrowGO = ObjectPooler.Instance.SpawnFromPool("arrow", Vector3.zero, Quaternion.identity, false);
        arrowGO.transform.parent = outlinable.transform;
        Vector3 arrowPosition = Vector3.zero;
        arrowPosition.y += 3f;
        arrowGO.transform.localPosition = arrowPosition;
        arrowGO.SetActive(true);

        TaskIndicatorData taskIndicatorData = new TaskIndicatorData(arrowGO, outlineTween);

        taskIndicatorDataDictionary[task.type] = taskIndicatorData;
    }

    private void OnRoomTaskComplete(RoomTask task)
    {
        if (task.type == PlayerState.Sleeping)
        {
            _onboardingPanel.gameObject.SetActive(true);
            _swipeImage.gameObject.SetActive(true);
            RoomTaskSystem.Instance.isActive = true;
            InputManager.Instance.swipeEventFlags = SwipeEventFlags.Left | SwipeEventFlags.Right;
            JSONDataManager.Instance.data.onboardingDone = true;
            JSONDataManager.Instance.SaveData();
        }

        RoomManager.Instance.rooms
            .Find(room => room.GetRoomType().Equals(task.requiredRoom))
            .roomStatesActive
            .Find(roomState => roomState.playerState.Equals(task.type))
            .outlinable.enabled = false;

        TaskIndicatorData taskIndicatorData = taskIndicatorDataDictionary[task.type];
        taskIndicatorData.outlineTween.Kill();
        ObjectPooler.Instance.PushToQueue("arrow", taskIndicatorData.arrow);
        taskIndicatorDataDictionary.Remove(task.type);
    }

    void OnRoomSequenceCreate(RoomSequenceCreateEventArgs eventArgs)
    {
        if (eventArgs.task.type == PlayerState.Sleeping)
        {
            Utils.KillTweenIfActive(ref _tutorialSequence);
            _tutorialSequence = DOTween.Sequence();

            Tween maskImageScaleTween = _maskImage.rectTransform.DOScale(Vector3.one * 50f, 1f);

            _tutorialSequence.Join(maskImageScaleTween)
                .OnComplete(() =>
                {
                    _tutorialHandParent.gameObject.SetActive(false);
                    _onboardingPanel.gameObject.SetActive(false);
                });
        }
    }

    bool isSwipedOnce = false;
    void OnSwipe(SwipeDirection dir)
    {
        if (!isSwipedOnce)
        {
            isSwipedOnce = true;
            _swipeImage.gameObject.SetActive(false);
            _onboardingPanel.gameObject.SetActive(false);
            if (JSONDataManager.Instance.data.onboardingDone)
            {
                Destroy(gameObject);
            }
        }
    }

    private void HandleFirstTask(RoomTask task)
    {
        BubbleUIController bubble = UIManager.Instance.GetBubble(task.type);

        Vector3 bubblePosition = bubble.transform.position;
        PlayerRoomState roomState = RoomManager.Instance.rooms.Find(room => room.GetRoomType() == task.requiredRoom).roomStates.Find(roomState => roomState.playerState == task.type);
        Transform taskProp = roomState.enabled.transform;
        Vector3 taskPropScreenPosition = taskProp.localPosition;
        taskPropScreenPosition.z = .0f;
        taskPropScreenPosition.x -= 50f;

        float duration = .5f;
        Utils.KillTweenIfActive(ref _tutorialSequence);
        _tutorialSequence = DOTween.Sequence();

        if (!tutorialStarted)
        {
            tutorialStarted = true;
            _tutorialSequence.Join(_maskImage.rectTransform.DOScale(Vector3.one, 1f).OnStart(() => _onboardingPanel.gameObject.SetActive(true)));
        }

        Tween maskImageMoveTween = _maskImage.rectTransform.DOMove(bubblePosition, duration);
        Tween maskImageMoveTween2 = _maskImage.rectTransform.DOLocalMove(taskPropScreenPosition, duration);
        Tween maskImageScaleTween = _maskImage.rectTransform.DOScale(Vector3.one * 2.5f, duration);
        Tween tutorialHandMoveTween = _tutorialHandParent.DOLocalMoveY(-600, duration)
            .OnStart(() => _tutorialHandParent.gameObject.SetActive(true));

        _tutorialSequence.Join(maskImageMoveTween).Insert(duration * 3, maskImageMoveTween2).Insert(duration * 3, maskImageScaleTween).Insert(duration * 3f + .5f, tutorialHandMoveTween)
            .OnComplete(() =>
            {
                InputManager.Instance.swipeEventFlags = SwipeEventFlags.None;
                InputManager.Instance.isActive = true;
            });
    }
}
