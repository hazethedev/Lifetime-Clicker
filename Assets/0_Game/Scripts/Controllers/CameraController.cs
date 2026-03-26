using System.Collections;
using System.Collections.Generic;

using DG.Tweening;
using UnityEngine;

public class CameraController : Singleton<CameraController>
{
    [SerializeField] private Transform target;
    [SerializeField] private Transform _cameraParent;
    [SerializeField] private Transform _cameraHolder;
    [SerializeField] private Camera _camera;
    private Transform _cameraTransform;

    [SerializeField, Range(.0f, 100.0f)] private float distance;
    [SerializeField, Range(1.0f, 20.0f)] private float lerpTime;
    [SerializeField, Range(1.0f, 20.0f)] private float camHolderLerpTime;

    [SerializeField] private InGameEventChannel inGameEventChannel;

    #region Camera Structure

    public Transform cameraParent => _cameraParent;
    public Transform cameraHolder => _cameraHolder;
    public Camera cam => _camera;
    public Transform camTransform => _cameraTransform;

    #endregion

    bool follow = true;

    private Vector3 _cameraHolderOffset;
    private float _initOrtographicSize;

    private Vector3 _targetPosition;
    private Vector3 _targetHolderPosition;
    private float _targetOrtographicSize;

    void Start()
    {
        BuildStruct();
        _cameraHolderOffset = _cameraHolder.localPosition;
        _targetPosition = _cameraParent.position;
        _initOrtographicSize = _camera.orthographicSize;
        _targetOrtographicSize = _initOrtographicSize;
    }

    void FixedUpdate()
    {
        //if (follow)
        //{
        //    _targetPosition = target.position;
        //    _targetPosition.x = _cameraParent.position.x;
        //    //targetPosition.y = _cameraParent.position.y;
        //    _targetPosition.z = _cameraParent.position.z;

        //    _cameraParent.position = Vector3.Lerp(_cameraParent.position, _targetPosition, Time.deltaTime * lerpTime);
        //    _cameraHolder.localPosition = Vector3.Lerp(_cameraHolder.localPosition, _targetHolderPosition, Time.deltaTime * camHolderLerpTime);
        //    //_camera.orthographicSize = Mathf.Lerp(_camera.orthographicSize, _targetOrtographicSize, Time.deltaTime * lerpTime);
        //}
    }

    public void LockAndFocus(Vector3 position, float delay = .0f, System.Action<Sequence> onStart = null, System.Action<Sequence> onComplete = null)
    {
        follow = false;

        Sequence sequence = DOTween.Sequence();

        Tween camParentMoveTween = _cameraParent.DOMove(position, 1f)
            .OnStart(() => enabled = false)
            .SetEase(Ease.InQuad)
            .OnComplete(() => follow = true);

        Vector3 camHolderPos = _cameraHolderOffset;
        camHolderPos.y = _cameraHolder.localPosition.y;
        Tween camHolderMoveTween = _cameraHolder.DOLocalMove(_cameraHolderOffset, 1f);

        sequence.Join(camParentMoveTween)
            .Join(camHolderMoveTween)
            .SetDelay(delay)
            .OnStart(() => onStart?.Invoke(sequence))
            .OnComplete(() => onComplete?.Invoke(sequence));
    }

    public void BackToTarget(float delay = .0f, System.Action<Sequence> onStart = null, System.Action<Sequence> onComplete = null)
    {
        Sequence sequence = DOTween.Sequence();

        Tween camParentMoveTween = _cameraParent.DOMove(_targetPosition, 1f)
            .SetEase(Ease.InQuad)
            .OnComplete(() => 
            {
                follow = true;
                enabled = true;
            });

        sequence.Join(camParentMoveTween)
            .SetDelay(delay)
            .OnStart(() => onStart?.Invoke(sequence))
            .OnComplete(() => onComplete?.Invoke(sequence));
    }

    public void StartFailSequence(System.Action onStart = null, System.Action onComplete = null)
    {
        float sequenceDuration = .5f;
        Sequence sequence = DOTween.Sequence();

        Tween shakeRotationTween = _cameraTransform.DOShakeRotation(sequenceDuration, 1f, 3);
        Tween moveTween = _cameraParent.DOMoveY(_cameraParent.position.y - 5f, sequenceDuration);

        sequence
            .Insert(0f, shakeRotationTween)
            .Insert(sequenceDuration * .5f, moveTween)
            .OnStart(() => 
            {
                follow = false;
                enabled = false;
                onStart?.Invoke();
            })
            .OnComplete(() => onComplete?.Invoke());
    }

    public void ChangeCameraHolderPositionY(float height)
    {
        Vector3 holderPos = _cameraHolder.localPosition;
        holderPos.y += height;
        _targetHolderPosition = holderPos;
    }

    public void ResetCameraHolderPosition()
    {
        _targetHolderPosition = _cameraHolderOffset;
    }

    public void ChangeOrtographicSize(float size)
    {
        _targetOrtographicSize = size;
    }

    public void ResetOrtographicSize()
    {
        _targetOrtographicSize = _initOrtographicSize;
    }

    void BuildStruct()
    {
        _camera = _camera != null ? _camera : GetComponent<Camera>() ? GetComponent<Camera>() : Camera.main;
        _cameraHolder = _cameraHolder == null ? _camera.transform.parent : _cameraHolder;
        _cameraParent = _cameraParent == null ? _cameraHolder.parent : _cameraParent;
        _cameraTransform = _camera.transform;
    }
}