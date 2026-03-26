using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class RoomTask : Task
{
    [SerializeField] private PlayerState _type;
    [SerializeField] private RoomType _requiredRoom;
    [SerializeField] private Sprite _sprite;
    [SerializeField] private Color _color;
    [SerializeField] private float _requiredStamina;

    public PlayerState type => _type;
    public RoomType requiredRoom => _requiredRoom;
    public Sprite sprite => _sprite;
    public Color color => _color;
    public float requiredStamina => _requiredStamina;

    public RoomTask(PlayerState type, RoomType requiredRoom, Sprite sprite, Color color, float requiredStamina, float satisfaction)
        : base(satisfaction)
    {
        _type = type;
        _requiredRoom = requiredRoom;
        _sprite = sprite;
        _color = color;
        _requiredStamina = requiredStamina;
    }

    public override bool Equals(object obj)
    {
        return ((RoomTask)obj).type == type;
    }

    public override int GetHashCode()
    {
        return base.GetHashCode();
    }
}

[System.Serializable]
public enum TaskType
{
    Working,
    ReadingBook,
    TakingShower,
    Peeing,
    Sleeping,
    Eating,
    DrinkingCoffee,
    WeightLifting,
    Jogging,
}
