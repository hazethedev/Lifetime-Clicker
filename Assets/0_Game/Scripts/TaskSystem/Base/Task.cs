using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class Task
{
    private const float DEFAULT_SATISFACTION_VALUE = 1f;
    private const float DEFAULT_COOLDOWN = 1f;

    public UnityAction<float> TaskSatisfyEvent;
    public UnityAction TaskCompleteEvent;

    [SerializeField] private float _requiredSatisfaction;
    [SerializeField] private float _progress;

    public float requiredSatisfaction => _requiredSatisfaction;
    public float progress => _progress;
    public float cooldown { get; }

    private float _totalSatisfaction;

    public Task(float satisfaction, float cooldown = DEFAULT_COOLDOWN)
    {
        _requiredSatisfaction = satisfaction;
        this.cooldown = cooldown;

        _totalSatisfaction = .0f;
    }

    public void Satisfy(float byValue = DEFAULT_SATISFACTION_VALUE)
    {
        if (_totalSatisfaction + byValue >= _requiredSatisfaction)
        {
            _totalSatisfaction = _requiredSatisfaction;
            _progress = 1f;
            TaskCompleteEvent?.Invoke();

            return;
        }

        _totalSatisfaction += byValue;
        _progress = _totalSatisfaction / _requiredSatisfaction;

        TaskSatisfyEvent.Invoke(byValue);
    }
}
