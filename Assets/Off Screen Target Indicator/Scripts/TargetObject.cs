using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class TargetObject : MonoBehaviour
{
    public UIController ui;
    public Color color = Color.red;
    public Sprite inScreenImage, offScreenImage;
    private void Start()
    {
        ui.AddTargetIndicator(gameObject, color, inScreenImage, offScreenImage);
    }
}
