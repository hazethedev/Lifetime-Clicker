using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomTaskSystem : TaskSystem<RoomTask, RoomTaskSystemSettings>
{
    //InGameTask _previousCreatedTask;

    protected override RoomTask CreateTask()
    {
        int index;

        while (true)
        {
            index = GetTaskIndex();

            InGameTask task = settings.inGameTasks[index];
            if (RoomManager.Instance.avaiablePlayerStates.Contains(task.taskType) &&
                currentTasks.TrueForAll(t => t.type != task.taskType))
            {
                break;
            }
        }

        InGameTask inGameTask = settings.inGameTasks[index];
        //_previousCreatedTask = inGameTask;

        return new RoomTask(inGameTask.taskType, inGameTask.requiredRoom, inGameTask.bubble, inGameTask.fillerColor, inGameTask.requiredStamina, inGameTask.requiredSatisfaction);
    }

    int GetTaskIndex()
    {
        return Random.Range(0, settings.inGameTasks.Count);
    }

    protected override void OnTaskCreate(RoomTask task)
    {
        GameManager.Instance.inGameEventChannel.RaiseRoomTaskCreateEvent(task);
    }
}
