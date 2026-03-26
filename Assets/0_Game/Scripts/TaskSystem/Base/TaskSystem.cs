using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public abstract class TaskSystem<T, K> : Singleton<TaskSystem<T, K>> where T : Task where K : TaskSystemSettings
{
    public bool isActive = true;
    public K settings;

    public List<T> currentTasks;

    float nextTransactionTime;
    float transactionStartTime;

    protected virtual void Start()
    {
        nextTransactionTime = settings.taskInitTime;
    }

    protected virtual void Update()
    {
        if (isActive && currentTasks.Count < settings.taskCapacity)
        {
            Utils.WithPeriod(ref nextTransactionTime, ref transactionStartTime, settings.taskFirePeriod, FireTask);
        }
    }

    void FireTask()
    {
        T task = CreateTask();

        currentTasks.Add(task);
        OnTaskCreate(task);
    }

    public void FireTaskManually(T task)
    {
        currentTasks.Add(task);
        OnTaskCreate(task);
    }

    protected abstract T CreateTask();

    public void Disable(bool resetToInitValues = true)
    {
        isActive = false;
        nextTransactionTime = .0f;
        nextTransactionTime = resetToInitValues ? settings.taskInitTime : 0f;
    }

    protected virtual void OnTaskCreate(T task) { }
}
