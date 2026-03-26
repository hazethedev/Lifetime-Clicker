using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Bathroom : BaseRoom
{
    [SerializeField] private Transform wcCover;
    [SerializeField] private ParticleSystem poopParticle;
    [SerializeField] private ParticleSystem bathParticle;
    [SerializeField] private ParticleSystem bathVapourParticle;
    public override string displayName => "Bathroom";

    bool isPooping = false;
    float poopParticlePlayCooldown = 2.0f;
    float poopParticleElapsedTime;
    float initBathParticleRateOverTime = 12f;
    float bathParticleRateOverTime;
    Coroutine _bathParticleCoroutine;

    public override RoomType GetRoomType()
    {
        return RoomType.Bathroom;
    }

    void Start()
    {
        bathParticleRateOverTime = initBathParticleRateOverTime;
    }

    void Update()
    {
        ParticleSystem.EmissionModule emission = bathVapourParticle.emission;
        emission.rateOverTime = bathParticleRateOverTime;

        if (isPooping)
        {
            Utils.WithCooldown(poopParticlePlayCooldown, ref poopParticleElapsedTime, () => poopParticle.Play());
        }
    }

    protected override void OnUse(Vector2 tapScreenPosition, List<RoomTask> relatedTasks)
    {
        if (PlayerController.Instance.currentTask != null && PlayerController.Instance.currentTask.type == PlayerState.Peeing)
        {
            UIManager.Instance.PlayMoneyAnim(tapScreenPosition);
        }

        if (PlayerController.Instance.currentTask != null && PlayerController.Instance.currentTask.type == PlayerState.TakingShower)
        {
            bathParticleRateOverTime = 100f;
            this.StopCoroutineIfActive(ref _bathParticleCoroutine);
            StartCoroutine(ResetParticleEmission());
        }
    }

    protected override void OnRoomSequenceCreate(RoomSequenceCreateEventArgs eventArgs)
    {
        if (eventArgs.task.type == PlayerState.Peeing)
        {
            isPooping = true;
            eventArgs.onStart = () => wcCover.DOLocalRotate(new Vector3(-90f, 0f, 0f), .05f, RotateMode.LocalAxisAdd);
        }

        if (eventArgs.task.type == PlayerState.TakingShower)
        {
            eventArgs.onStart = () => bathParticle.Play();
        }
    }

    protected override void OnLeave()
    {
        //isUsingBathroom = false;
        isPooping = false;
        wcCover.localRotation = Quaternion.identity;
        bathParticle.Stop();
        poopParticle.Stop();
    }

    IEnumerator ResetParticleEmission()
    {
        yield return Utils.GetWaitForSeconds(1f);
        bathParticleRateOverTime = initBathParticleRateOverTime;
    }
}
