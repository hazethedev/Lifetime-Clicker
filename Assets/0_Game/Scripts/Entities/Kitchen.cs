using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Kitchen : BaseRoom
{
    public override string displayName => "Kitchen";

    protected override void OnUse(Vector2 tapScreenPosition, List<RoomTask> relatedTasks)
    {

    }

    public override RoomType GetRoomType()
    {
        return RoomType.Kitchen;
    }
}
