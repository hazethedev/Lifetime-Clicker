using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BubbleUIController : MonoBehaviour
{
    public RectTransform slot;
    public Image bubble;
    public Image exclamationMarkBG;
    public Image exclamationMark;
    public Image window;
    public PlayerState type;

    public bool fill = false;

    Sprite _initialSprite;

    float _currentFillerValue;
    float _targetFillerValue;
    float _fillSpeed = 10f;

    void Start()
    {
        _initialSprite = bubble.sprite;
        _currentFillerValue = window.fillAmount;
    }

    void Update()
    {
        if (fill)
        {
            _currentFillerValue = Mathf.Lerp(_currentFillerValue, _targetFillerValue, _fillSpeed * Time.deltaTime);
            window.fillAmount = _currentFillerValue;
        }
    }

    public void SetParent(RectTransform parent, bool worldPositionStays = true)
    {
        transform.SetParent(parent, worldPositionStays);
        slot = parent;
    }

    public void SetFillAmount(float fillAmount)
    {
        _targetFillerValue = fillAmount;
    }

    public void ResetAll()
    {
        fill = false;
        bubble.sprite = _initialSprite;
        _targetFillerValue = .0f;
        window.fillAmount = 0f;
        window.color = Color.white;
        slot = null;
    }
}
