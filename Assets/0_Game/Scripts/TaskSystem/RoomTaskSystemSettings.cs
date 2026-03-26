using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Task System/Room Task System")]
public class RoomTaskSystemSettings : TaskSystemSettings
{
    public List<InGameTask> inGameTasks;
}

[System.Serializable]
public class InGameTask
{
    public float requiredSatisfaction;
    public RoomType requiredRoom;
    public PlayerState taskType;
    public Sprite bubble;
    public Color fillerColor;
    public float requiredStamina;
}