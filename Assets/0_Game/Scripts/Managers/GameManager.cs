using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;

[DefaultExecutionOrder(-5)]
public class GameManager : Singleton<GameManager>
{
    public int level { get; private set; } = 1;
    public bool started { get; private set; }
    public bool ended { get; private set; }
    public bool paused { get; private set; }
    public int currentMoney = 0;
    public int moneyEarnedInLevel = 0;
    public int multiplier = 1;

    //public Settings settings;

    [SerializeField] private InGameEventChannel _inGameEventChannel;
    public InGameEventChannel inGameEventChannel => _inGameEventChannel;

    void Start()
    {
        Application.targetFrameRate = 60;
        Input.multiTouchEnabled = false;
        HandleData();
        _inGameEventChannel.RaiseGameStartedEvent();
        //StartLevel();
    }

    void HandleData()
    {
        level = JSONDataManager.Instance.data.inGameLevel;
        currentMoney = JSONDataManager.Instance.data.totalMoney;
    }

    public void StartLevel()
    {
        started = true;
        //ElephantSDK.Elephant.LevelStarted(JSONDataManager.Instance.data.inGameLevel);
        _inGameEventChannel.RaiseLevelStartedEvent();
    }

    public void NextLevel()
    {
        DOTween.KillAll();

        JSONDataManager.Instance.data.inGameLevel++;
        JSONDataManager.Instance.SaveData();

        if (JSONDataManager.Instance.data.inGameLevel >= SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(UnityEngine.Random.Range(2, SceneManager.sceneCountInBuildSettings));
        }
        else
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }
    }

    public void EndLevel(bool success = true)
    {
        if (ended)
            return;

        ended = true;

        if (success)
        {
            _inGameEventChannel.RaiseLevelAccomplishedEvent();
            //ElephantSDK.Elephant.LevelCompleted(JSONDataManager.Instance.data.inGameLevel);
        }
        else
        {
            _inGameEventChannel.RaiseLevelFailedEvent();
            //ElephantSDK.Elephant.LevelFailed(JSONDataManager.Instance.data.inGameLevel);
        }
    }

    public void RestartLevel()
    {
        DOTween.KillAll();
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Pause()
    {
        paused = true;
    }

    public void Resume()
    {
        paused = false;
    }

    public void UpdateMoney(int amount)
    {
        currentMoney += amount;
        JSONDataManager.Instance.data.totalMoney = currentMoney;
        JSONDataManager.Instance.SaveData();

        if (amount > 0)
        {
            moneyEarnedInLevel += amount;
        }

        _inGameEventChannel.RaiseMoneyUpdatedEvent(amount);
    }

    void OnDisable()
    {
        JSONDataManager.Instance.SaveData();
    }

    // Incremental Handling
    //public void UpgradeIncomeLevel()
    //{
    //    incomeLevel++;
    //    incomePerPunch = settings.GetIncome(incomeLevel);
    //    JSONDataManager.Instance.data.incomeLevel = incomeLevel;
    //    JSONDataManager.Instance.SaveData();
    //}

    //public void UpdateGem(int amount)
    //{
    //    currentGem += amount;
    //    JSONDataManager.Instance.data.totalGem = currentGem;
    //    JSONDataManager.Instance.SaveData();

    //    _inGameEventChannel.RaiseGemUpdatedEvent(amount);
    //}
}
