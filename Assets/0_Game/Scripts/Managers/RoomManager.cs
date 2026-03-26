using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.Rendering.Universal;

public class RoomManager : Singleton<RoomManager>
{
    [SerializeField] private Transform _circlePlatform;
    [SerializeField] private RadialFormation formation;
    public ParticleSystem magicPoofParticle;

    public List<BaseRoom> rooms;
    public List<PlayerState> avaiablePlayerStates;
    [SerializeField] private InGameEventChannel _inGameEventChannel;

    public bool isPlatformRotating { get; private set; }

    public BaseRoom currentRoom { get; private set; }
    Tween _rotationTween;
    float currentAngle;
    bool initialized = false;
    Dictionary<PlayerState, TaskIndicatorData> taskIndicatorDataDictionary;

    protected override void Awake()
    {
        _inGameEventChannel.FingerTapEvent += OnFingerTap;
        _inGameEventChannel.SwipeEvent += OnSwipe;
        _inGameEventChannel.RoomTaskCreateEvent += OnRoomTaskCreate;
        _inGameEventChannel.RoomTaskCompleteEvent += OnRoomTaskComplete;
    }

    void OnDestroy()
    {
        _inGameEventChannel.FingerTapEvent -= OnFingerTap;
        _inGameEventChannel.SwipeEvent -= OnSwipe;
        _inGameEventChannel.RoomTaskCreateEvent -= OnRoomTaskCreate;
        _inGameEventChannel.RoomTaskCompleteEvent -= OnRoomTaskComplete;
    }

    void Start()
    {
        currentAngle = _circlePlatform.rotation.eulerAngles.y;

        foreach (RoomData roomData in JSONDataManager.Instance.data.roomDatas)
        {
            BaseRoom foundRoom = rooms.Find(room => room.GetRoomType().Equals(roomData.roomType));
            BaseRoom room = foundRoom;
            room.Initialize(roomData.isUnlocked, roomData.level, roomData.experience, roomData.unlockedRoomStates.ToArray());

            if (room.isUnlocked)
            {
                foreach (PlayerState playerState in room.roomStatesActive.ConvertAll(roomState => roomState.playerState))
                {
                    avaiablePlayerStates.Add(playerState);
                }
            }
        }

        taskIndicatorDataDictionary = new Dictionary<PlayerState, TaskIndicatorData>();
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out BaseRoom room))
        {
            if (currentRoom != room)
            {
                currentRoom = room;
                currentRoom.Enter();

                if (!initialized)
                {
                    initialized = true;
                    GameManager.Instance.inGameEventChannel.RaiseRoomChangedEvent(currentRoom);
                }
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out BaseRoom room))
        {
            if (currentRoom == room)
            {
                currentRoom.Leave();
                currentRoom = null;
            }
        }
    }

    void OnRoomTaskCreate(RoomTask task)
    {
        Outline outlinable = rooms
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

        //GameObject arrowGO = ObjectPooler.Instance.SpawnFromPool("arrow", Vector3.zero, Quaternion.identity, false);
        //arrowGO.transform.parent = outlinable.transform;
        //Vector3 arrowPosition = Vector3.zero;
        //arrowPosition.y += 3f;
        //arrowGO.transform.localPosition = arrowPosition;
        //arrowGO.SetActive(true);

        TaskIndicatorData taskIndicatorData = new TaskIndicatorData(null, outlineTween);

        taskIndicatorDataDictionary[task.type] = taskIndicatorData;
    }

    void OnRoomTaskComplete(RoomTask task)
    {
        rooms
            .Find(room => room.GetRoomType().Equals(task.requiredRoom))
            .roomStatesActive
            .Find(roomState => roomState.playerState.Equals(task.type))
            .outlinable.enabled = false;

        TaskIndicatorData taskIndicatorData = taskIndicatorDataDictionary[task.type];
        taskIndicatorData.outlineTween.Kill();
        //ObjectPooler.Instance.PushToQueue("arrow", taskIndicatorData.arrow);
        taskIndicatorDataDictionary.Remove(task.type);
    }

    void OnFingerTap(Vector2 screenPosition)
    {
        if (currentRoom != null && !isPlatformRotating && currentRoom.isUnlocked)
        {
            currentRoom.Use(screenPosition);
        }
    }

    void OnSwipe(SwipeDirection dir)
    {
        // right: -1, left: 1
        int rotateDir = dir switch
        {
            SwipeDirection.Left => 1,
            SwipeDirection.Right => -1,
            _ => 0,
        };

        RotatePlatform(rotateDir);
    }

    void RotatePlatform(int rotateDir)
    {
        Utils.KillTweenIfActive(ref _rotationTween);

        Vector3 rotation = _circlePlatform.rotation.eulerAngles;
        currentAngle += CalculateUnitAngle() * rotateDir;
        rotation.y = currentAngle;

        _rotationTween = _circlePlatform.DORotateQuaternion(Quaternion.Euler(rotation), .5f)
            .OnStart(() => isPlatformRotating = true)
            .OnComplete(() => 
            {
                isPlatformRotating = false;

                if (!currentRoom.isUnlocked)
                {
                    UIManager.Instance.CloseTaskBubbles();
                }

                else
                {
                    UIManager.Instance.OpenTaskBubbles();
                }

                GameManager.Instance.inGameEventChannel.RaiseRoomChangedEvent(currentRoom);
            });
    }

    float CalculateUnitAngle()
    {
        return (Mathf.PI * 2 / formation.unitCount) * Mathf.Rad2Deg;
    }

    public void UnlockRoom(BaseRoom room)
    {
        if (!room.isUnlocked)
        {
            room.Unlock();
            room.roomStatesActive.ForEach(roomState => avaiablePlayerStates.Add(roomState.playerState));
        }
    }
}

public class TaskIndicatorData
{
    public GameObject arrow;
    public Tween outlineTween;

    public TaskIndicatorData(GameObject arrow, Tween outlineTween)
    {
        this.arrow = arrow;
        this.outlineTween = outlineTween;
    }
}
