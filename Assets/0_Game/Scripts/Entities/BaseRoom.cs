using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using TMPro;

public abstract class BaseRoom : MonoBehaviour, IRoom
{
    public int unlockPrice;
    [SerializeField] private LevelStrategy levelStrategy;
    [SerializeField] private PlayerRoomState _idleState;
    public List<PlayerRoomState> roomStates;
    public List<PlayerRoomState> roomStatesActive;
    public bool isUnlocked { get; private set; }
    public bool isUsing { get; protected set; }
    private int _level;
    private float _experience;

    public PlayerRoomState idleState => _idleState;
    public int level => _level;
    public float experience => _experience;
    public float experienceRemainsToNextLevel => levelStrategy.GetRequiredExperienceToLevelUp(_level + 1) - _experience;

    public void AddExperience(float experinceToAdd)
    {
        _experience += experinceToAdd;

        RoomData roomData = JSONDataManager.Instance.data.roomDatas.Find(roomData => roomData.roomType == GetRoomType());
        roomData.experience = _experience;

        GameManager.Instance.inGameEventChannel.RaiseExperienceAddEvent(experinceToAdd, this);

        if (_experience >= levelStrategy.GetRequiredExperienceToLevelUp(_level + 1))
        {
            _level++;
            roomData.level = _level;
            HandleRoomStatesOnLevelUp();

            OnLevelChanged();
            GameManager.Instance.inGameEventChannel.RaiseRoomLevelChangedEvent(this);
        }

        JSONDataManager.Instance.SaveData();
    }

    public float GetProgressAccomplished()
    {
        float all = levelStrategy.GetRequiredExperienceToLevelUp(_level + 1) - levelStrategy.GetRequiredExperienceToLevelUp(_level); // 100
        float accomplished = _experience - levelStrategy.GetRequiredExperienceToLevelUp(_level);

        return accomplished / all;
    }

    public void Initialize(bool isUnlocked, int level, float experience, params PlayerState[] unlockedPlayerStates)
    {
        this.isUnlocked = isUnlocked;
        _level = level == 0 ? 1 : level;
        _experience = experience;

        foreach (PlayerState unlockedPlayerState in unlockedPlayerStates)
        {
            PlayerRoomState foundRoomState = roomStates.Find(roomState => roomState.playerState == unlockedPlayerState);

            if (foundRoomState != null)
            {
                roomStatesActive.Add(foundRoomState);
            }
        }

        List<PlayerRoomState> disabledRoomStates = roomStates.FindAll(roomState => roomStatesActive.TrueForAll(roomStateActive => roomStateActive != roomState));

        foreach (PlayerRoomState playerRoomState in roomStates)
        {
            playerRoomState.enabled.SetActive(false);
            playerRoomState.disabled.SetActive(false);

            if (roomStatesActive.Contains(playerRoomState))
            {
                playerRoomState.enabled.SetActive(true);
            }

            else
            {
                playerRoomState.disabled.SetActive(true);
                GetComponentInChildren<TextMeshPro>().text = "Level " + playerRoomState.enableOnRoomLevel;
            }
        }
    }

    public void Unlock()
    {
        isUnlocked = true;

        //ElephantSDK.Elephant.Event(
        //    "Room_Unlocked",
        //    JSONDataManager.Instance.data.inGameLevel,
        //    ElephantSDK.Params.New()
        //        .Set("Unlock_Price", unlockPrice));
        //ElephantSDK.Elephant.LevelCompleted(JSONDataManager.Instance.data.inGameLevel);
    }

    public void Enter()
    {
        PlayerController.Instance.RoomSequenceCreateEvent += OnRoomSequenceCreate;
        OnEnter();
    }

    public void PretendLeave()
    {
        isUsing = false;
        currenTask = null;
        OnLeave();
    }

    public void Use(Vector2 tapScreenPosition)
    {
        List<RoomTask> roomTasks = PlayerController.Instance.tasks
            .FindAll(task => task.requiredRoom == GetRoomType());

        if (roomTasks.Count != 0)
        {
            isUsing = true;
            HandleRoomStates(roomTasks);
            if (currenTask != null)
            {
                AddExperience(5f);
                OnUse(tapScreenPosition, roomTasks);
            }
            
        }
        else
        {
            PlayerController.Instance.TalkAnim();
        }
    }

    protected virtual void OnEnter() { }
    protected virtual void OnUse(Vector2 tapScreenPosition, List<RoomTask> relatedTasks) { }
    protected virtual void OnLeave() { } 
    protected virtual void OnRoomSequenceCreate(RoomSequenceCreateEventArgs eventArgs) { }

    public virtual void Leave()
    {
        isUsing = false;
        currenTask = null;
        PlayerController.Instance.RoomSequenceCreateEvent -= OnRoomSequenceCreate;
        OnLeave();
    }
    public abstract RoomType GetRoomType();
    public abstract string displayName { get; }
    protected virtual void OnLevelChanged() { }

    private void HandleRoomStatesOnLevelUp()
    {
        PlayerRoomState roomState = roomStates.Find(roomState => roomState.enableOnRoomLevel == _level);

        if (roomState != null)
        {
            //PlayerRoomState roomState = roomStates.Find(roomState => roomState.enableOnRoomLevel == _level);

            float jumpHeight = 2f;
            Transform enabledTransform = roomState.enabled.transform;
            Vector3 pos = enabledTransform.localPosition;
            pos.y += jumpHeight;

            ParticleSystem magicPoofParticle = RoomManager.Instance.magicPoofParticle;
            Transform magicPoofTransform = magicPoofParticle.transform;
            Vector3 particlePosition = roomState.disabled.transform.position;
            particlePosition.y += 3f;
            magicPoofTransform.position = particlePosition;
            magicPoofTransform.parent = transform;
            magicPoofParticle.Play();
            StartCoroutine(TakebackParticle(magicPoofParticle));
            enabledTransform.DOPunchScale(Vector3.one * .1f, .5f, 2, .25f)
                .OnStart(() =>
                {
                    Taptic.Light();
                    roomState.disabled.SetActive(false);
                    roomState.enabled.SetActive(true);
                });

            roomStatesActive.Add(roomState);
            RoomManager.Instance.avaiablePlayerStates.Add(roomState.playerState);

            JSONDataManager.Instance.data.roomDatas.Find(roomData => roomData.roomType == GetRoomType())
                .unlockedRoomStates.Add(roomState.playerState);
            JSONDataManager.Instance.SaveData();
        }

        //ElephantSDK.Elephant.Event(
        //    "Room_Level_Up",
        //    JSONDataManager.Instance.data.inGameLevel,
        //    ElephantSDK.Params.New()
        //        .Set("Room_Level", _level)
        //        .Set("Player_State_Unlocked", roomState == null ? "Nothing unlocked" : roomState.playerState.ToString()));

        //ElephantSDK.Elephant.LevelCompleted(JSONDataManager.Instance.data.inGameLevel);
    }

    IEnumerator TakebackParticle(ParticleSystem particle)
    {
        yield return Utils.GetWaitForSeconds(2.1f);
        particle.Stop();
        particle.transform.parent = RoomManager.Instance.transform;
    }

    RoomTask currenTask;
    private void HandleRoomStates(List<RoomTask> relatedTasks)
    {
        if (currenTask == null && PlayerController.Instance.CanDoTask(relatedTasks[0]))
        {
            currenTask = relatedTasks[0];
            PlayerRoomState roomState = roomStates.Find(state => state.playerState == currenTask.type);
            PlayerController.Instance
                .StartRoomSequence(currenTask, roomState.spawnPoint, roomState.refPoint);
        }
    }
}

[System.Serializable]
public class PlayerRoomState
{
    public bool isUnlocked;
    public Transform spawnPoint;
    public Transform refPoint;
    public PlayerState playerState;
    public GameObject enabled;
    public GameObject disabled;
    public int enableOnRoomLevel;
    public Outline outlinable;
}
