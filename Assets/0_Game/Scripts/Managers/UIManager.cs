using System.Collections;
using System.Collections.Generic;

using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : Singleton<UIManager>
{
    [SerializeField] private Canvas _canvas;

    [Header("Start Screen")]
    [SerializeField] private RectTransform startScreen;
    [SerializeField] private TextMeshProUGUI startScreen_LevelText;
    [SerializeField] private TextMeshProUGUI startScreen_MoneyText;
    [SerializeField] private Transform tapToStartImage;


    [Space(5)]

    [Header("In-Game Screen")]
    [SerializeField] private RectTransform inGameScreen;
    [SerializeField] private RectTransform inGameScreen_MoneyBG;
    [SerializeField] private TextMeshProUGUI inGameScreen_MoneyText;
    [SerializeField] private TextMeshProUGUI inGameScreen_LevelText;
    [SerializeField] private RectTransform inGameScreen_moneyImageRef;
    [SerializeField] private Button ElephantLevelStartEventButton;

    [Space(5)]

    [Header("Win Screen")]
    [SerializeField] private RectTransform winScreen;
    [SerializeField] private RectTransform winScreen_MoneyBG;
    [SerializeField] private TextMeshProUGUI winScreen_MoneyText;
    [SerializeField] private Image winScreen_LevelEndMoneyImage;
    [SerializeField] private TextMeshProUGUI winScreen_LevelEndMoneyText;
    [SerializeField] private RectTransform winScreen_moneyImageRef;
    [SerializeField] private RectTransform winScreen_LightImage;
    [SerializeField] private RectTransform[] winScreen_moneyAnimImageRefPoints;
    [SerializeField] private RectTransform moneyAnimDestinationRefPoint;

    [Space(5)]

    [Header("Lose Screen")]
    [SerializeField] private RectTransform loseScreen;
    [SerializeField] private RectTransform loseScreen_LightImage;

    [Space(5)]

    [Header("Buttons")]
    [SerializeField] private Button nextButton;
    [SerializeField] private Button retryButton;
    [SerializeField] private Button inGameRetryButton;

    [Header("Rooms")]
    [SerializeField] private Image roomExperienceBarFiller;
    [SerializeField] private TextMeshProUGUI roomTypeText;
    [SerializeField] private TextMeshProUGUI roomLevelText;
    [SerializeField] private TextMeshProUGUI percentageText;
    [SerializeField] private Image silhoutteImage;

    [SerializeField] private Image blurImage;
    [SerializeField] private TextMeshProUGUI moneyText;
    [SerializeField] private TextMeshProUGUI moneyTextPassive;
    [SerializeField] private Button buyButton;
    [SerializeField] private Image buyButtonPassive;

    [Header("Anim")]
    [SerializeField] private RectTransform moneyParentHolder;

    [Space(5)]

    [Header("Target Indicators")]
    [SerializeField] private RectTransform targetIndicatorsParent;
    [SerializeField] private RectTransform bubblesParent;
    //public List<TargetIndicator> targetIndicators = new List<TargetIndicator>();

    [Space(5)]

    [Header("Incrementals")]
    [Header("IncrementalExample")]
    [SerializeField] private GameObject incomeIncrementEnable;
    [SerializeField] private TextMeshProUGUI incomeIncrementEnable_LevelText;
    [SerializeField] private TextMeshProUGUI incomeIncrementEnable_MoneyText;

    [SerializeField] private GameObject incomeIncrementDisable;
    [SerializeField] private TextMeshProUGUI incomeIncrementDisable_LevelText;
    [SerializeField] private TextMeshProUGUI incomeIncrementDisable_MoneyText;

    [Space(5)]

    [SerializeField] private Transform[] moneyImageAnimRefs;

    [Header("Event Channels")]
    [SerializeField] private InGameEventChannel inGameEventChannel;

    RectTransform _canvasTransform;

    [SerializeField] private List<RectTransform> _bubbleSlots;
    List<BubbleUIController> _bubbleUIs;

    Vector3 bubbleSlotInitScale;

    protected override void Awake()
    {
        base.Awake();

        inGameEventChannel.GameStartedEvent += OnGameStarted;
        inGameEventChannel.LevelStartedEvent += OnLevelStarted;
        inGameEventChannel.LevelAccomplishedEvent += OnLevelAccomplished;
        inGameEventChannel.LevelFailedEvent += OnLevelFailed;
        inGameEventChannel.MoneyUpdatedEvent += OnMoneyUpdated;

        inGameEventChannel.RoomChangedEvent += OnRoomChanged;
        inGameEventChannel.ExperienceAddEvent += OnExperienceAdd;
        inGameEventChannel.RoomLevelChangedEvent += OnRoomLevelChanged;
        inGameEventChannel.RoomTaskCreateEvent += OnRoomTaskCreate;
        inGameEventChannel.RoomTaskSatisfyEvent += OnRoomTaskSatisfy;
        inGameEventChannel.RoomTaskCompleteEvent += OnRoomTaskComplete;
        inGameEventChannel.SwipeEvent += OnSwipe;
    }

    void OnDestroy()
    {
        inGameEventChannel.GameStartedEvent -= OnGameStarted;
        inGameEventChannel.LevelStartedEvent -= OnLevelStarted;
        inGameEventChannel.LevelAccomplishedEvent -= OnLevelAccomplished;
        inGameEventChannel.LevelFailedEvent -= OnLevelFailed;
        inGameEventChannel.MoneyUpdatedEvent -= OnMoneyUpdated;

        inGameEventChannel.RoomChangedEvent -= OnRoomChanged;
        inGameEventChannel.ExperienceAddEvent -= OnExperienceAdd;
        inGameEventChannel.RoomLevelChangedEvent -= OnRoomLevelChanged;
        inGameEventChannel.RoomTaskCreateEvent -= OnRoomTaskCreate;
        inGameEventChannel.RoomTaskSatisfyEvent -= OnRoomTaskSatisfy;
        inGameEventChannel.RoomTaskCompleteEvent -= OnRoomTaskComplete;
        inGameEventChannel.SwipeEvent -= OnSwipe;
    }

    //Tween tapToStartTween;
    
    void Start()
    {
        System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-US");
        DOTween.useSafeMode = false;
        _canvasTransform = _canvas.GetComponent<RectTransform>();
        //tapToStartImage.transform.DORewind();
        //tapToStartTween = tapToStartImage.transform.DOPunchScale(Vector3.one * .2f, 2f, elasticity: 0, vibrato: 1)
        //    .SetEase(Ease.Linear)
        //    .SetLoops(-1);

        bubbleSlotInitScale = _bubbleSlots[0].localScale;
        _bubbleUIs = new List<BubbleUIController>();

        //GameManager.Instance.StartLevel();
    }

    void Update()
    {
        //UpdateTargetIndicators();
        Vector3 pos = PlayerController.Instance.targetIndicatorRef.position;
        pos.z = _canvas.planeDistance;
        bubblesParent.position = pos;
    }

    void OnGameStarted()
    {
        //ElephantSDK.Elephant.LevelStarted(currentLevel);
        startScreen_MoneyText.text = GameManager.Instance.currentMoney.ToString();
        startScreen_LevelText.text = "Level " + GameManager.Instance.level.ToString();

        HandleIncrementals();
    }

    void OnLevelStarted()
    {
        //inGameScreen_MoneyText.text = Mathf.RoundToInt(GameManager.Instance.currentMoney).ToString();
        //inGameScreen_LevelText.text = "Level " + GameManager.Instance.level.ToString();

        //startScreen.gameObject.SetActive(false);
        //inGameScreen.gameObject.SetActive(true);
    }

    void OnLevelAccomplished()
    {
        winScreen_MoneyText.text = GameManager.Instance.currentMoney.ToString();
        winScreen_LevelEndMoneyText.text = Mathf.RoundToInt(GameManager.Instance.moneyEarnedInLevel * .5f) + " x " + GameManager.Instance.multiplier;
        //winScreen_LightImage.DORotate(new Vector3(0, 0, 360), 10f, RotateMode.FastBeyond360)
        //    .SetLoops(-1)
        //    .SetEase(Ease.Linear);

        inGameScreen.gameObject.SetActive(false);
        winScreen.gameObject.SetActive(true);

        //float firstPartDuration = .5f;
        //float secondPartDuration = .75f;
        //int index = 0;
        //float timePosition = 0f;
        //Sequence sequence = DOTween.Sequence();

        //foreach (RectTransform moneyRefPoint in winScreen_moneyAnimImageRefPoints)
        //{
        //    GameObject moneyImageGO = ObjectPooler.Instance.SpawnFromPool("moneyUI", winScreen_LevelEndMoneyImage.rectTransform.position, Quaternion.identity, false);
        //    RectTransform moneyImageTransform = moneyImageGO.GetComponent<RectTransform>();

        //    moneyImageTransform.localScale = Vector3.one * .512f;

        //    Tween moneyFirstMoveTween = moneyImageTransform.DOMove(moneyRefPoint.position, firstPartDuration);
        //    Tween moneyFirstScaleTween = moneyImageTransform.DOScale(Vector3.one, firstPartDuration).OnStart(() => moneyImageGO.SetActive(true));
        //    Tween moneySecondMoveTween = moneyImageTransform.DOMove(moneyAnimDestinationRefPoint.position, secondPartDuration).SetEase(Ease.InExpo);
        //    Tween moneySecondScaleTween = moneyImageTransform.DOScale(Vector3.one * .9f, secondPartDuration)
        //        .OnComplete(() =>
        //        {
        //            // Taptic.Light();
        //            ObjectPooler.Instance.PushToQueue("moneyUI", moneyImageGO);
        //            winScreen_MoneyBG.DORewind();
        //            winScreen_MoneyBG.DOPunchScale(Vector3.one * .25f, .25f, 1, .1f);
        //        });

        //    timePosition = firstPartDuration * ((float)index++ / winScreen_moneyAnimImageRefPoints.Length);

        //    sequence.Insert(timePosition, moneyFirstMoveTween).Insert(timePosition, moneyFirstScaleTween)
        //        .Insert(timePosition + 1f, moneySecondMoveTween).Insert(timePosition + 1f, moneySecondScaleTween);
        //}
    }

    void OnRoomChanged(BaseRoom room)
    {
        silhoutteImage.gameObject.SetActive(false);
        blurImage.gameObject.SetActive(false);

        Utils.KillTweenIfActive(ref _taskBubbleSequence);

        roomExperienceBarFiller.fillAmount = room.GetProgressAccomplished();
        percentageText.text = "%" + System.Math.Round(room.GetProgressAccomplished() * 100, 1);
        roomTypeText.text = room.displayName;
        roomLevelText.text = "Level " + room.level;

        _taskBubbleSequence = DOTween.Sequence();

        float duration = .6f;
        float perDuration = duration / _bubbleSlots.Count;
        int index = 0;
        float timePosition = 0f;
        foreach (RectTransform bubbleSlotTransform in _bubbleSlots)
        {
            Tween scaleTween = bubbleSlotTransform.DOScale(bubbleSlotInitScale, perDuration);
            timePosition = index++ * (duration / _bubbleSlots.Count);
            _taskBubbleSequence.Insert(timePosition, scaleTween);
        }
        //if (room.roomStates.Exists(roomState => !room.roomStatesActive.Contains(roomState)))
        //{
        //    PlayerRoomState roomStateLocked = room.roomStates.Find(roomState => !room.roomStatesActive.Contains(roomState));
        //    silhoutteImage.sprite = roomStateLocked.UISilhoutte;
        //    silhoutteImage.gameObject.SetActive(true);
        //}

        if (!room.isUnlocked)
        {
            if (GameManager.Instance.currentMoney >= room.unlockPrice)
            {
                buyButton.gameObject.SetActive(true);
                buyButtonPassive.gameObject.SetActive(false);
            }
            else
            {
                buyButton.gameObject.SetActive(false);
                buyButtonPassive.gameObject.SetActive(true);
            }

            blurImage.gameObject.SetActive(true);
            moneyText.text = room.unlockPrice.ToString();
            moneyTextPassive.text = room.unlockPrice.ToString();
        }
    }

    void OnExperienceAdd(float amount, BaseRoom room)
    {
        roomExperienceBarFiller.fillAmount = room.GetProgressAccomplished();
        percentageText.text = "%" + System.Math.Round(room.GetProgressAccomplished() * 100, 1);
    }

    void OnRoomLevelChanged(BaseRoom room)
    {
        roomExperienceBarFiller.fillAmount = room.GetProgressAccomplished();
        percentageText.text = "%" + System.Math.Round(room.GetProgressAccomplished() * 100, 1);
        roomLevelText.text = "Level " + room.level;
    }

    void OnRoomTaskCreate(RoomTask task)
    {
        GameObject bubbleGO = ObjectPooler.Instance.SpawnFromPool("bubble", Vector3.zero, Quaternion.identity, false);
        BubbleUIController bubbleUI = bubbleGO.GetComponent<BubbleUIController>();
        bubbleUI.window.color = task.color;
        bubbleUI.fill = true;
        Transform bubbleTransform = bubbleGO.transform;

        RectTransform emptySlot = _bubbleSlots.Find(slot => slot.childCount == 0);
        bubbleUI.SetParent(emptySlot);
        bubbleUI.type = task.type;
        _bubbleUIs.Add(bubbleUI);
        bubbleTransform.localScale = Vector3.zero;
        bubbleTransform.localPosition = Vector3.zero;

        bubbleTransform.DOScale(Vector3.one, .25f)
            .OnStart(() => bubbleGO.SetActive(true))
            .OnComplete(() =>
            {
                bubbleUI.bubble.sprite = task.sprite;
            });
    }

    void OnRoomTaskSatisfy(float byValue, RoomTask task)
    {
        BubbleUIController bubbleUI = _bubbleUIs.Find(t => t.type == task.type);
        bubbleUI.SetFillAmount(task.progress);
    }

    void OnRoomTaskComplete(RoomTask task)
    {
        BubbleUIController bubbleUI = _bubbleUIs.Find(t => t.type == task.type);
        RectTransform slot = _bubbleSlots.Find(s => s.Equals(bubbleUI.slot));
        int taskSlotIndex = _bubbleSlots.IndexOf(slot);

        bubbleUI.transform.DOPunchScale(Vector3.one * .2f, .25f)
            .OnStart(() => 
            {
                bubbleUI.SetFillAmount(1);
                bubbleUI.window.color = Color.green;
            })
            .OnComplete(() =>
            {
                bubbleUI.transform.SetParent(bubblesParent);
                bubbleUI.ResetAll();
                _bubbleUIs.Remove(bubbleUI);

                ObjectPooler.Instance.PushToQueue("bubble", bubbleUI.gameObject);

                Sequence sequence = DOTween.Sequence();

                foreach (BubbleUIController otherBubbleUI in _bubbleUIs)
                {
                    RectTransform otherBubbleUISlot = otherBubbleUI.slot;
                    int otherBubbleUISlotIndex = _bubbleSlots.IndexOf(otherBubbleUISlot);

                    if (otherBubbleUISlotIndex != 0 && _bubbleSlots[otherBubbleUISlotIndex - 1].childCount == 0)
                    {
                        otherBubbleUI.SetParent(_bubbleSlots[otherBubbleUISlotIndex - 1]);

                        Tween moveTween = otherBubbleUI.transform.DOLocalMove(Vector3.zero, .5f);
                        sequence.Join(moveTween);
                    }
                }
            });
    }

    Sequence _taskBubbleSequence;
    void OnSwipe(SwipeDirection dir)
    {
        Utils.KillTweenIfActive(ref _taskBubbleSequence);

        foreach (Transform bubbleSlot in bubblesParent)
        {
            bubbleSlot.localScale = Vector3.zero;
        }
    }

    IEnumerator ShowNextButton()
    {
        yield return Utils.GetWaitForSeconds(1f);
        nextButton.gameObject.SetActive(true);
    }

    void OnLevelFailed()
    {
        inGameScreen.gameObject.SetActive(false);
        loseScreen.gameObject.SetActive(true);
    }

    Tween _moneyNumaretorTween;
    void OnMoneyUpdated(int updatedAmount)
    {
        Utils.KillTweenIfActive(ref _moneyNumaretorTween);

        _moneyNumaretorTween = DOVirtual.Int(int.Parse(inGameScreen_MoneyText.text), GameManager.Instance.currentMoney, .5f, intValue =>
        {
            inGameScreen_MoneyText.text = intValue.ToString();
            startScreen_MoneyText.text = intValue.ToString();
        }).OnComplete(() => _moneyNumaretorTween = null);
    }

    public AnimationCurve animationCurve;
    public void PlayMoneyAnim(Vector3 fromScreenPosition)
    {
        GameObject money3dGO = ObjectPooler.Instance.SpawnFromPool("moneyUI3d", Vector3.zero, Quaternion.identity);
        RectTransform money3dTransform = money3dGO.GetComponent<RectTransform>();
        fromScreenPosition.z = _canvas.planeDistance;
        money3dTransform.position = _canvas.worldCamera.ScreenToWorldPoint(fromScreenPosition);
        Vector3 initScale = money3dTransform.localScale;
        money3dTransform.localScale = Vector3.zero;
        money3dTransform.GetChild(0).rotation = Quaternion.Euler(120f, 120, -120f);

        float centerOfWidth = Screen.width * .5f;
        bool isLeft = fromScreenPosition.x < centerOfWidth;

        Vector3 firstPoint = money3dTransform.position + Vector3.one * 5f;
        Vector3 secondPoint = firstPoint;
        secondPoint.y += 2.5f;
        secondPoint.x += (isLeft ? 1 : -1) * 10f;
        Vector3 thirdPoint = firstPoint;
        thirdPoint.y -= 2.5f;
        thirdPoint.x += (isLeft ? 1 : -1) * 10f * 3;

        Vector3[] curvePoints = new Vector3[3] { firstPoint, secondPoint, thirdPoint };

        float duration = 2f;
        float pathDuration = duration * .6f;
        float lastMoveDuration = duration * .4f;
        Sequence sequence = DOTween.Sequence();

        Tween pathTween = money3dTransform.DOPath(curvePoints, pathDuration, PathType.CatmullRom);
        Tween scaleTween = money3dTransform.DOScale(initScale, .15f);
        Tween rotationYTween = money3dTransform.GetChild(0).DORotate(new Vector3(0f, 360f * 5f, 0f), duration, RotateMode.WorldAxisAdd).SetEase(animationCurve);
        Vector3 moneyRefPosition = inGameScreen_moneyImageRef.position;
        moneyRefPosition.z += 5f;
        Tween lastMoveTween = money3dTransform.DOMove(moneyRefPosition, lastMoveDuration);
        inGameScreen_MoneyBG.DORewind();
        Tween moneyBGPunchScaleTween = inGameScreen_MoneyBG.DOPunchScale(Vector3.one * .1f, .1f);

        sequence
            .Insert(0f, pathTween)
            .Insert(0f, scaleTween)
            .Insert(0f, rotationYTween)
            .Insert(pathDuration, lastMoveTween)
            .Insert(duration, moneyBGPunchScaleTween)
            .OnStart(() => money3dGO.SetActive(true))
            .OnComplete(() =>
            {
                ObjectPooler.Instance.PushToQueue("moneyUI3d", money3dGO, false);
                money3dTransform.localScale = initScale;
                GameManager.Instance.UpdateMoney(5);
                Taptic.Light();
            });
    }

    public void OnBuyButtonClick()
    {
        int currentMoney = GameManager.Instance.currentMoney;
        BaseRoom currentRoom = RoomManager.Instance.currentRoom;
        int roomUnlockPrice = currentRoom.unlockPrice;

        if (currentMoney >= roomUnlockPrice)
        {
            buyButton.gameObject.SetActive(false);
            InputManager.Instance.isActive = false;

            Transform roomTransform = currentRoom.transform;
            roomTransform.DORotate(new Vector3(0f, 360f * 2f, 0f), 1f, RotateMode.WorldAxisAdd)
                .OnStart(() =>
                {
                    Taptic.Light();
                    GameManager.Instance.UpdateMoney(-roomUnlockPrice);
                    blurImage.gameObject.SetActive(false);

                    Utils.KillTweenIfActive(ref _taskBubbleSequence);
                    _taskBubbleSequence = DOTween.Sequence();

                    float duration = .6f;
                    float perDuration = duration / _bubbleSlots.Count;
                    int index = 0;
                    float timePosition = 0f;
                    foreach (RectTransform bubbleSlotTransform in _bubbleSlots)
                    {
                        Tween scaleTween = bubbleSlotTransform.DOScale(bubbleSlotInitScale, perDuration);
                        timePosition = index++ * (duration / _bubbleSlots.Count);
                        _taskBubbleSequence.Insert(timePosition, scaleTween);
                    }
                })
                .OnComplete(() =>
                {
                    OpenTaskBubbles();
                    blurImage.gameObject.SetActive(false);
                    RoomManager.Instance.UnlockRoom(currentRoom);
                    InputManager.Instance.isActive = true;
                });
        }
    }

    public void CloseTaskBubbles()
    {
        bubblesParent.gameObject.SetActive(false);
    }

    public void OpenTaskBubbles()
    {
        bubblesParent.gameObject.SetActive(true);
    }

    public BubbleUIController GetBubble(PlayerState playerState)
    {
        return _bubbleUIs.Find(bubble => bubble.type == playerState);
    }

 

    #region TargetIndicators

    //public TargetIndicator AddTargetIndicator(GameObject target, Color color, Sprite inScreenImage, Sprite offScreenImage)
    //{
    //    Canvas canvas = GetComponent<Canvas>();
    //    //TargetIndicator indicator = Instantiate(targetIndicatorPrefab, canvas.transform);
    //    TargetIndicator indicator = ObjectPooler.Instance.SpawnFromPool("targetIndicator", transform.position, Quaternion.identity, false).GetComponent<TargetIndicator>();
    //    indicator.InitialiseTargetIndicator(target, CameraController.Instance.cam, canvas);
    //    indicator.SetImageAndColors(color, inScreenImage, offScreenImage);
    //    indicator.transform.SetParent(targetIndicatorsParent, false);
    //    indicator.rectTransform.localScale = Vector3.one * .45f;
    //    targetIndicators.Add(indicator);

    //    indicator.gameObject.SetActive(true);

    //    return indicator;
    //}

    //void UpdateTargetIndicators()
    //{
    //    if (targetIndicators.Count > 0)
    //    {
    //        targetIndicators.ForEach(targetIndicator => targetIndicator.UpdateTargetIndicator());
    //    }
    //}

    //public void ChangeIndicatorTarget(TargetIndicator indicator, GameObject target)
    //{
    //    indicator.InitialiseTargetIndicator(target, CameraController.Instance.cam, GetComponent<Canvas>());
    //}

    //public void RemoveTargetIndicator(TargetIndicator indicator)
    //{
    //    indicator.gameObject.SetActive(false);
    //    targetIndicators.Remove(indicator);

    //    ObjectPooler.Instance.PushToQueue("targetIndicator", indicator.gameObject, false);
    //}

    #endregion

    #region Button Clicks

    public void TapToStartButtonClick()
    {
        ElephantLevelStartEventButton.gameObject.SetActive(false);
        //Taptic.Light();

        //startScreen.gameObject.SetActive(false);
        //inGameScreen.gameObject.SetActive(true);

        GameManager.Instance.StartLevel();

        //tapToStartTween.Kill();
    }

    public void RetryButtonClick()
    {
        //Taptic.Light();
        retryButton.interactable = false;
        GameManager.Instance.RestartLevel();
    }

    public void NextLevelButtonClick()
    {
        //Taptic.Light();
        nextButton.interactable = false;
        GameManager.Instance.NextLevel();
    }

    #endregion

    #region Incrementals

    private void HandleIncrementals()
    {
        //int currentGem = GameManager.Instance.currentGem;
        //Settings settings = GameManager.Instance.settings;

        //// income
        //int incomeLevel = GameManager.Instance.incomeLevel;
        //int incomeUpgradePrice = settings.GetIncomeUpgradePrice(incomeLevel);

        //if (incomeUpgradePrice <= currentGem)
        //{
        //    incomeIncrementDisable.SetActive(false);
        //    incomeIncrementEnable.SetActive(true);

        //    incomeIncrementEnable_LevelText.text = "LVL " + (incomeLevel);
        //    incomeIncrementEnable_MoneyText.text = incomeUpgradePrice.ToString();
        //}
        //else
        //{
        //    incomeIncrementEnable.SetActive(false);
        //    incomeIncrementDisable.SetActive(true);

        //    incomeIncrementDisable_LevelText.text = "LVL " + (incomeLevel);
        //    incomeIncrementDisable_MoneyText.text = incomeUpgradePrice.ToString();
        //}
    }

    public void IncomeIncrementalButtonClick()
    {
        //int currentGem = GameManager.Instance.currentGem;
        //Settings settings = GameManager.Instance.settings;

        //// income
        //int incomeLevel = GameManager.Instance.incomeLevel;
        //int incomeUpgradePrice = settings.GetIncomeUpgradePrice(incomeLevel);
        //int nextUpgradePrice = settings.GetIncomeUpgradePrice(incomeLevel + 1);

        //CheckSpawnLevelIncremental(currentGem - incomeUpgradePrice);

        //if (currentGem - incomeUpgradePrice >= nextUpgradePrice)
        //{
        //    incomeIncrementDisable.SetActive(false);
        //    incomeIncrementEnable.SetActive(true);

        //    incomeIncrementEnable_LevelText.text = "LVL " + (incomeLevel + 1);
        //    incomeIncrementEnable_MoneyText.text = nextUpgradePrice.ToString();
        //}
        //else
        //{
        //    incomeIncrementEnable.SetActive(false);
        //    incomeIncrementDisable.SetActive(true);

        //    incomeIncrementDisable_LevelText.text = "LVL " + (incomeLevel + 1);
        //    incomeIncrementDisable_MoneyText.text = nextUpgradePrice.ToString();
        //}

        //GameManager.Instance.UpdateGem(-incomeUpgradePrice);
        //GameManager.Instance.UpgradeIncomeLevel();
    }

    void CheckSpawnLevelIncremental(int moneyToCheckFor)
    {
        //Settings settings = GameManager.Instance.settings;
        //int spawnLevel = GameManager.Instance.spawnLevelLevel;
        //int spawnLevelUpgradePrice = settings.GetSpawnUpgradePrice(spawnLevel);

        //if (moneyToCheckFor >= spawnLevelUpgradePrice)
        //{
        //    spawnLevelIncrementDisable.SetActive(false);
        //    spawnLevelIncrementEnable.SetActive(true);

        //    spawnLevelIncrementEnable_LevelText.text = "LVL " + (spawnLevel);
        //    spawnLevelIncrementEnable_MoneyText.text = spawnLevelUpgradePrice.ToString();
        //}
        //else
        //{
        //    spawnLevelIncrementEnable.SetActive(false);
        //    spawnLevelIncrementDisable.SetActive(true);

        //    spawnLevelIncrementDisable_LevelText.text = "LVL " + (spawnLevel);
        //    spawnLevelIncrementDisable_MoneyText.text = spawnLevelUpgradePrice.ToString();
        //}
    }

    IEnumerator IncrementalsAnimationCoroutine(params Transform[] boosts)
    {
        yield return new WaitForSeconds(2.0f);

        Sequence sequence = DOTween.Sequence();

        Ease ease = Ease.InOutBounce;
        Vector3 punchScale = Vector3.one * .1f;
        float duration = .5f;
        int vibrato = 1;


        foreach (Transform boost in boosts)
        {
            sequence.Join(boost.DOPunchScale(punchScale, duration, vibrato).SetEase(ease));
        }

        sequence.SetLoops(-1, LoopType.Yoyo);
        sequence.SetDelay(1.5f);
    }

    #endregion
}
