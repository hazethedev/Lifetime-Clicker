using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class StaminaSystem : MonoBehaviour
{
    public UnityAction StaminaChangedEvent;

    public float maxStamina = 100f;
    public float idleRegen;
    public float sprintRegen;
    public float drain;
    public float startRegenDelay = 1f;

    [Header("Debug")]
    [SerializeField] private float _currentStamina;
    [SerializeField] private float _currentRegen;
    [SerializeField] private float _currentDrain;

    public float currentStaminaNormalized => _currentStamina / maxStamina;
    public float currentStamina => _currentStamina;

    Coroutine _regenCoroutine;

    void Start()
    {
        _currentStamina = maxStamina;
        _currentRegen = idleRegen;
        _currentDrain = drain;

        //GameManager.Instance.inGameEventChannel.RaiseStaminaChangedEvent(currentStaminaNormalized);
    }

    void Update()
    {
        if (_currentStamina <= maxStamina)
        {
            if (_currentStamina + (_currentRegen * Time.deltaTime) >= maxStamina)
            {
                _currentStamina = maxStamina;
            }
            else
            {
                _currentStamina += _currentRegen * Time.deltaTime;
                
            }
        }

        StaminaChangedEvent?.Invoke();
        //GameManager.Instance.inGameEventChannel.RaiseStaminaChangedEvent(currentStaminaNormalized);
    }

    public void SpendStamina(float amount)
    {
        if (_currentStamina - amount < 0) return;

        _currentRegen = .0f;
        _currentDrain = drain;
        _currentStamina -= amount;

        //GameManager.Instance.inGameEventChannel.RaiseStaminaChangedEvent(currentStaminaNormalized);

        if (_regenCoroutine != null)
        {
            StopCoroutine(_regenCoroutine);
        }

        _regenCoroutine = StartCoroutine(StartRegenerating());
    }

    IEnumerator StartRegenerating()
    {
        yield return Utils.GetWaitForSeconds(startRegenDelay);

        _currentRegen = idleRegen;
        _currentDrain = .0f;

        _regenCoroutine = null;
    }
}
