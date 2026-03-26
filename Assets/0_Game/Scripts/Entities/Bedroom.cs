using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bedroom : BaseRoom
{
    [SerializeField] private ParticleSystem sleepParticle;
    public override string displayName => "Bedroom";

    bool isSleeping = false;
    float sleepParticleCooldown = 2.0f;
    float sleepPartpcielElapsedTime;

    void Update()
    {
        if (isSleeping)
        {
            Utils.WithCooldown(sleepParticleCooldown, ref sleepPartpcielElapsedTime, () => sleepParticle.Play());
        }
    }

    protected override void OnUse(Vector2 tapScreenPosition, List<RoomTask> relatedTasks)
    {
        if (!isSleeping)
        {
            isSleeping = true;
        }
    }

    protected override void OnLeave()
    {
        isSleeping = false;
        sleepParticle.Stop();
    }

    public override RoomType GetRoomType()
    {
        return RoomType.Bedroom;
    }
}
