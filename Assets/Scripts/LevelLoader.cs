using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class LevelLoader : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] public int level;
    [SerializeField] TextMeshProUGUI levelText;
    [SerializeField] MenuManager menuManager;
    LevelManager levelManager;
    UnityEngine.UI.Button button;
    UnityEngine.UI.Image image;
    [SerializeField] Sprite currentSprite;
    [SerializeField] Sprite nextSprite;
    [SerializeField] Sprite passedSprite;
    [SerializeField] Sprite currentPressed;
    [SerializeField] Sprite nextPressed;
    public bool passCheck;
    public bool currentCheck;

    public Action<int> OnLevelSelected;

    private void Awake()
    {
        button = GetComponent<UnityEngine.UI.Button>();
        image = GetComponent<UnityEngine.UI.Image>();
        menuManager.OnMenuOpened += SetButtonColor;
        //MenuManager.MenuManagerReady += GetMenuManager;

        StatusCheck();
    }

    private void StatusCheck()
    {
        if (PlayerPrefs.HasKey(level.ToString() + "Passed"))
        {
            if (PlayerPrefs.GetInt(level.ToString() + "Passed") == 1)
            {
                passCheck = true;
            }
            else
            {
                currentCheck = true;
            }
        }
        else if (level == 1)
        {
            currentCheck = true;
        }

        SetButtonColor();
    }

    //private void GetMenuManager()
    //{
    //    menuManager = MenuManager.Instance;
    //    MenuManager.MenuManagerReady -= GetMenuManager;
    //}

    public void OnPointerUp(PointerEventData eventData)
    {
        if (button.IsActive())
        {
            levelText.alignment = TextAlignmentOptions.Center;
        }
        //OnLevelSelected?.Invoke(level);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if(button.IsActive())
        {
            levelText.alignment = TextAlignmentOptions.Bottom;
        }
    }

    public void SetButtonColor()
    {
        //level'i geçtiyse kýrmýzý yap
        if (passCheck)
        {
            image.sprite = passedSprite;
            levelText.alignment = TextAlignmentOptions.Bottom;
            button.enabled = false;
        }
        //current levelse yeþil yap
        else if (currentCheck)
        {
            button.enabled = true;
            image.sprite = currentSprite;
            SpriteState state = button.spriteState;
            state.pressedSprite = currentPressed;
            button.spriteState = state;
        }
        //maviye geri çevir
        else
        {
            button.enabled = false;
            image.sprite = nextSprite;
            SpriteState state = button.spriteState;
            state.pressedSprite = nextPressed;
            button.spriteState = state;
            levelText.alignment = TextAlignmentOptions.Center;
        }
    }

}
