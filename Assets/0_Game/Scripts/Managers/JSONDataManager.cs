using System.Collections;
using System.Collections.Generic;

using System.IO;

using UnityEngine;

[DefaultExecutionOrder(-9)]
public class JSONDataManager : Singleton<JSONDataManager>
{
    public string dataFilePath;
    public bool refresh = false;
    private string _path;
    private DataModel _data;

    public DataModel data => _data;

    protected override void Awake()
    {
        base.Awake();

        _path = Path.Combine(Application.persistentDataPath, dataFilePath + ".json");
        _data = new DataModel();

        if (refresh)
        {
            DeleteFile();
        }

        if (GetData() == null)
        {
            _data.inGameLevel = 1;
            _data.totalMoney = 0;
            _data.totalGem = 0;
            _data.onboardingDone = false;
            _data.roomDatas = new List<RoomData>()
            {
                new RoomData(RoomType.StudyRoom, 0f, true, PlayerState.Working),
                new RoomData(RoomType.Bedroom, 0f, true, PlayerState.Sleeping),
                new RoomData(RoomType.Bathroom, 0f, true, PlayerState.Peeing),
                new RoomData(RoomType.Kitchen, 0f, false, PlayerState.DrinkingCoffee),
                new RoomData(RoomType.GymRoom, 0f, false, PlayerState.Jogging),
            };
        }

        SaveData();
    }

    public DataModel GetData()
    {
        if (!File.Exists(_path))
            return null;

        string json = File.ReadAllText(_path);
        _data = JsonUtility.FromJson<DataModel>(json);

        return _data;
    }

    public void SaveData()
    {
        string json = JsonUtility.ToJson(_data, true);
        File.WriteAllText(_path, json);
    }

    public void DeleteFile()
    {
        if (File.Exists(_path))
        {
            File.Delete(_path);
        }
    }
}

[System.Serializable]
public class DataModel
{
    public int inGameLevel;
    public int totalMoney;
    public int totalGem;
    public bool onboardingDone;
    public List<RoomData> roomDatas;
}

[System.Serializable]
public class RoomData
{
    public RoomType roomType;
    public int level;
    public float experience;
    public bool isUnlocked;
    public List<PlayerState> unlockedRoomStates;

    public RoomData(RoomType roomType, float experience, bool isUnlocked, params PlayerState[] unlockedRoomStates)
    {
        this.roomType = roomType;
        this.experience = experience;
        this.isUnlocked = isUnlocked;

        this.unlockedRoomStates = new List<PlayerState>();
        foreach (PlayerState playerState in unlockedRoomStates)
        {
            this.unlockedRoomStates.Add(playerState);
        }
    }
}

[System.Serializable]
public class RoomTaskData
{

}
