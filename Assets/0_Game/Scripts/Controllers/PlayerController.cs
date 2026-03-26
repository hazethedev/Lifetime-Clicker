using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.Events;
using UnityEngine;
using DG.Tweening;

public class PlayerController : Singleton<PlayerController>
{
    public UnityAction<RoomSequenceCreateEventArgs> RoomSequenceCreateEvent;

    [SerializeField] private GameObject _playerMeshObject;
    [SerializeField] private GameObject _coffeeCup;
    [SerializeField] private GameObject _pan;
    [SerializeField] private GameObject _book;
    [SerializeField] private GameObject _headphone;
    [SerializeField] private Transform _weightRigging;
    [SerializeField] private Transform scalerTransform;
    [SerializeField] private ParticleSystem _jumpParticle;
    [SerializeField] private StaminaSystem _staminaSystem;
    [SerializeField] private Material _playerMaterial;
    [SerializeField] private Gradient _staminaGradient;
    public List<RoomTask> tasks;
    public Transform targetIndicatorRef;
    [SerializeField] private InGameEventChannel _inGameEventChannel;

    public PlayerState state { get; private set; }
    public BaseRoom currentRoom { get; private set; }
    public RoomTask currentTask { get; private set; }

    public StaminaSystem staminaSystem => _staminaSystem;
    private const float DEFAULT_SATISFACTION_POWER = .00015f;
    private const string DEFAULT_PLAYER_MATERIAL_COLOR_HEX = "#E5E5E5";
    private static Color playerDefaultMaterialColorRGB = new Color(.9f, .9f, .9f, 1.0f);
    private Tween _staminaMaterialTween;

    public Transform weightRigging => _weightRigging;

    private Transform _playerParent;
    private Transform _playerTransform;
    private Animator _animator;

    Vector3 _initPosition;
    Quaternion _initRotation;
    Sequence _roomSequence;
    float jumpHeight = 1f;

    protected override void Awake()
    {
        _inGameEventChannel.SwipeEvent += OnSwipe;
        _inGameEventChannel.FingerTapEvent += OnFingerTap;
        _inGameEventChannel.RoomChangedEvent += OnRoomChanged;
        _inGameEventChannel.RoomTaskCreateEvent += OnRoomTaskCreate;

        _staminaSystem.StaminaChangedEvent += OnStaminaChanged;
    }

    void Start()
    {
        _playerMaterial.color = playerDefaultMaterialColorRGB;
        _playerTransform = transform;
        _playerParent = _playerTransform.parent;

        _animator = GetComponent<Animator>();

        _initPosition = _playerParent.position;
        _initRotation = _playerParent.rotation;
    }

    void OnDestroy()
    {
        _inGameEventChannel.SwipeEvent -= OnSwipe;
        _inGameEventChannel.FingerTapEvent -= OnFingerTap;
        _inGameEventChannel.RoomChangedEvent -= OnRoomChanged;
        _inGameEventChannel.RoomTaskCreateEvent -= OnRoomTaskCreate;

        _staminaSystem.StaminaChangedEvent += OnStaminaChanged;
    }

    void Update()
    {
        if (currentTask != null && currentTask.progress < 1)
        {
            currentTask.Satisfy(DEFAULT_SATISFACTION_POWER);
        }
    }

    void OnSwipe(SwipeDirection dir)
    {
        _playerParent.parent = null;
        Utils.KillTweenIfActive(ref _roomSequence);
        _playerMeshObject.SetActive(false);
        Vector3 pos = _initPosition;
        pos.y += jumpHeight;
        _playerParent.SetPositionAndRotation(pos, _initRotation);
        ChangeState(PlayerState.Idle);
        currentRoom = null;
    }

    void OnFingerTap(Vector2 screenPosition)
    {
        if (currentTask != null)
        {
            if (_staminaSystem.currentStamina - currentTask.requiredStamina >= 0)
            {
                _staminaSystem.SpendStamina(currentTask.requiredStamina);
                currentTask.Satisfy(.1f);
                Taptic.Light();
            }
            else
            {
                LeaveTask();
            }
        }
    }

    void OnStaminaChanged()
    {
        Utils.KillTweenIfActive(ref _staminaMaterialTween);

        _staminaMaterialTween = DOVirtual.Color(_playerMaterial.color, _staminaGradient.Evaluate(1 - _staminaSystem.currentStaminaNormalized), .25f, color =>
        {
            _playerMaterial.color = color;
        });
    }

    void OnRoomChanged(BaseRoom room)
    {
        if (currentTask != null)
        {
            currentTask.TaskSatisfyEvent -= OnTaskSatisfy;
            currentTask.TaskCompleteEvent -= OnTaskComplete;
            currentTask = null;
        }

        currentRoom = room;

        _playerParent.parent = currentRoom.transform;
        Vector3 pos = currentRoom.idleState.spawnPoint.localPosition;
        pos.y += jumpHeight;
        _playerParent.localPosition = pos;

        Utils.KillTweenIfActive(ref _roomSequence);
        _roomSequence = DOTween.Sequence();
        Tween jumpTween = _playerParent.DOLocalMoveY(_playerParent.localPosition.y - jumpHeight, .1f);
        _roomSequence.Join(jumpTween)
            .OnStart(() =>
            {
                _jumpParticle.Stop();
                _playerMeshObject.SetActive(true);
                _animator.Play("Jump", -1, 0);
            })
            .OnComplete(() => 
            {
                _jumpParticle.Play();
                Taptic.Light();
            });
    }

    void OnRoomTaskCreate(RoomTask task)
    {
        tasks.Add(task);
    }

    void OnTaskSatisfy(float byValue)
    {
        GameManager.Instance.inGameEventChannel.RaiseRoomTaskSatisfyEvent(byValue, currentTask);
    }

    void OnTaskComplete()
    {
        tasks.Remove(currentTask);
        RoomTaskSystem.Instance.currentTasks.Remove(currentTask);
        GameManager.Instance.inGameEventChannel.RaiseRoomTaskCompleteEvent(currentTask);
        currentTask = null;

        Vector3 pos = currentRoom.idleState.spawnPoint.localPosition;
        pos.y += jumpHeight;
        _playerParent.localPosition = pos;
        _playerParent.rotation = _initRotation;

        Utils.KillTweenIfActive(ref _roomSequence);
        _roomSequence = DOTween.Sequence();
        Tween jumpTween = _playerParent.DOLocalMoveY(_playerParent.localPosition.y - jumpHeight, .1f);
        _roomSequence.Join(jumpTween)
            .OnStart(() =>
            {
                _jumpParticle.Stop();
                ChangeState(PlayerState.Idle);
                currentRoom.PretendLeave();
                _playerMeshObject.SetActive(true);
                _animator.Play("Jump", -1, 0);
            })
            .OnComplete(() => _jumpParticle.Play());
    }

    private void LeaveTask()
    {
        Taptic.Medium();
        if (currentTask != null)
        {
            currentTask.TaskSatisfyEvent -= OnTaskSatisfy;
            currentTask.TaskCompleteEvent -= OnTaskComplete;
            currentTask = null;
        }

        currentTask = null;
        //ElephantSDK.Elephant.LevelFailed(JSONDataManager.Instance.data.inGameLevel);

        Vector3 pos = currentRoom.idleState.spawnPoint.localPosition;
        pos.y += jumpHeight;
        _playerParent.localPosition = pos;
        _playerParent.rotation = _initRotation;

        Utils.KillTweenIfActive(ref _roomSequence);
        _roomSequence = DOTween.Sequence();
        Tween jumpTween = _playerParent.DOLocalMoveY(_playerParent.localPosition.y - jumpHeight, .1f);
        _roomSequence.Join(jumpTween)
            .OnStart(() =>
            {
                ChangeState(PlayerState.Idle);
                currentRoom.PretendLeave();
                _playerMeshObject.SetActive(true);
                _animator.Play("Jump", -1, 0);
            });
    }

    void ChangeState(PlayerState state)
    {
        if (this.state == state) return;

        PlayerState previous = this.state;
        this.state = state;

        HandleAnim();

        GameManager.Instance.inGameEventChannel.RaisePlayerStateChangedEvent(previous, this.state);
    }

    void HandleAnim()
    {
        int animState = state switch
        {
            PlayerState.Working => 2,
            PlayerState.Peeing => 3,
            PlayerState.TakingShower => 4,
            PlayerState.Sleeping => 5,
            PlayerState.DrinkingCoffee => 6,
            PlayerState.WeightLifting => 7,
            PlayerState.Jogging => 8,
            PlayerState.Cooking => 9,
            PlayerState.ReadingBook => 10,
            _ => 1,
        };

        HandleAnimProps();

        _animator.SetFloat("_stateBlend", animState);
    }

    void HandleAnimProps()
    {
        if (state == PlayerState.DrinkingCoffee) _coffeeCup.SetActive(true);
        else _coffeeCup.SetActive(false);

        if (state == PlayerState.Cooking) _pan.SetActive(true);
        else _pan.SetActive(false);

        if (state == PlayerState.ReadingBook) _book.SetActive(true);
        else _book.SetActive(false);

        if (state == PlayerState.Jogging || state == PlayerState.WeightLifting) _headphone.SetActive(true);
        else _headphone.SetActive(false);
    }

    public void TalkAnim()
    {
        if (isTalking)
            return;

        StartCoroutine(Talk());
    }

    bool isTalking = false;
    IEnumerator Talk()
    {
        isTalking = true;
        _animator.Play("Talking", -1, 0);

        yield return Utils.GetWaitForSeconds(3f);
        isTalking = false;
    }

    public bool CanDoTask(RoomTask task)
    {
        return _staminaSystem.currentStamina - task.requiredStamina >= 0;
    }

    public void StartRoomSequence(RoomTask roomTask, Transform spawnPoint, Transform refPoint)
    {
        Taptic.Light();
        Utils.KillTweenIfActive(ref _roomSequence);

        float duration = .25f;
        RoomSequenceCreateEventArgs eventArgs =
            new RoomSequenceCreateEventArgs(_roomSequence, duration, currentRoom, roomTask, this);
        _roomSequence = DOTween.Sequence();
        RoomSequenceCreateEvent?.Invoke(eventArgs);

        Vector3 pos = spawnPoint.position;
        pos.y += jumpHeight * 2;
        _playerParent.SetPositionAndRotation(pos, spawnPoint.rotation);

        Tween jumpTween = _playerParent.DOMoveY(_playerParent.position.y - (jumpHeight * 2), .2f);
        Tween moveTween = _playerParent.DOMove(refPoint.position, duration);
        Tween rotationTween = _playerParent.DORotateQuaternion(refPoint.rotation, duration);

        _roomSequence.Join(jumpTween).Insert(.2f, moveTween).Insert(.2f, rotationTween)
            .OnStart(() =>
            {
                _jumpParticle.Stop();
                _playerMeshObject.SetActive(true);
                _animator.Play("Jump", -1, 0);
                eventArgs.onStart?.Invoke();
            })
            .OnComplete(() =>
            {
                _jumpParticle.Play();
                currentTask = roomTask;
                currentTask.TaskSatisfyEvent += OnTaskSatisfy;
                currentTask.TaskCompleteEvent += OnTaskComplete;
                ChangeState(roomTask.type);
                _roomSequence = null;
                eventArgs.onComplete?.Invoke();
            })
            .OnKill(() => eventArgs.onKill?.Invoke());
    }
}

public enum PlayerState
{
    Idle,
    Working,
    ReadingBook,
    TakingShower,
    Peeing,
    Sleeping,
    Cooking,
    DrinkingCoffee,
    WeightLifting,
    Jogging,
}

public class RoomSequenceCreateEventArgs : EventArgs
{
    public Sequence sequence;
    public float duration;
    public BaseRoom room;
    public RoomTask task;
    public PlayerController player;
    public UnityAction onStart;
    public UnityAction onComplete;
    public UnityAction onKill;

    public RoomSequenceCreateEventArgs(Sequence sequence, float duration, BaseRoom room, RoomTask task, PlayerController player)
    {
        this.sequence = sequence;
        this.duration = duration;
        this.task = task;
        this.room = room;
        this.player = player;
    }
}
