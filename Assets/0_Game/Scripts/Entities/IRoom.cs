using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IRoom
{
    public bool isUnlocked { get; }
    public float experience { get; }
    public int level { get; }
    public void Use(Vector2 tapScreenPosition);
    public void Leave();
    public void AddExperience(float experinceToAdd);
    public RoomType GetRoomType();


}

public enum RoomType
{
    StudyRoom,
    Bedroom,
    Kitchen,
    Bathroom,
    GymRoom,
}
