using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    [SerializeField] GameObject winPopUp;
    [SerializeField] GameObject losePopUp;
    [SerializeField] GameObject victoryPanel;
    [SerializeField] TextMeshProUGUI pointsText;
    [SerializeField] Button playAgainBtn;
    [SerializeField] Button nextLevelBtn;

    //public bool gameRestarted;
    public int points;
    public bool pointAdded;
    public Platform platform;
    [SerializeField] GameObject LevelsMenu;

    [SerializeField] public LevelLoader currentLevel;

    public static MenuManager Instance;

    public Action<int> OnPlayAgain;
    public Action<int> OnNewLevel;
    public static Action MenuManagerReady;
    public Action OnRePlay;
    public Action OnMenuOpened;
    public Action<int> OnLevelPassed;


    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(this.gameObject);

        Platform.OnPlatformReady += GetPlatform;
        Platform.OnPlatformReady += ContinueGame;
        LevelManager.OnLoadLevel += OpenCloseMenu;

        points = 0;
        winPopUp = transform.GetChild(0).gameObject;
        losePopUp = transform.GetChild(1).gameObject;
        pointsText = transform.GetChild(2).gameObject.GetComponent<TextMeshProUGUI>();
        playAgainBtn = winPopUp.transform.GetChild(0).gameObject.GetComponent<Button>();
        nextLevelBtn = losePopUp.transform.GetChild(0).gameObject.GetComponent<Button>();

        MenuManagerReady?.Invoke();
    }

    public void GetPlatform(Platform platform)
    {
        this.platform = platform;
        Debug.Log("Platform Bulundu");
    }

    private void PauseGame(Platform platform)
    {
        Time.timeScale = 0;
        if (platform != null)
        {
            platform.lockRotation = true;
        }
    }

    void ContinueGame(Platform platform)
    {
        Time.timeScale = 1;
        if (platform != null)
        {
            platform.lockRotation = false;
        }
    }

    public void PointsChanged()
    {
        if (!pointAdded)
        {
            points++;
            pointsText.text = points.ToString();
        }
    }

    public void playAgain(int level)
    {
        OnPlayAgain?.Invoke(currentLevel.level);
        losePopUp.SetActive(false);
    }
    public void NextLevel()
    {
        if (currentLevel.level == 5)
        {
            winPopUp.SetActive(false);
            OnVictory();
        }
        else
        {
            OnNewLevel?.Invoke(currentLevel.level);
            winPopUp.SetActive(false);
        }
    }

    public void RestartGame(Enum endCondition)
    {
        losePopUp.SetActive(false);
        winPopUp.SetActive(false);

        points = 0;
        pointsText.text = points.ToString();

        ContinueGame(platform);
    }

    public void OpenCloseMenu(bool isMenuOpened)
    {
        Debug.Log("Open Close Menu");
        if (isMenuOpened)
        {
            OnMenuOpened?.Invoke();
            PauseGame(platform);
            LevelsMenu.gameObject.SetActive(true);
        }
        else
        {
            ContinueGame(platform);
            LevelsMenu.gameObject.SetActive(false);
        }
    }

    public void OnVictory()
    {
        victoryPanel.SetActive(true);
    }

    public void ResplayGame()
    {
        victoryPanel.SetActive(false);
        OnRePlay?.Invoke();
        OpenCloseMenu(true);
    }

    public void GameEnded(FloorPart floor)
    {
        PauseGame(platform);

        if (floor.floorPartType == FloorPart.FloorPartType.Obstacle)
        {
            losePopUp.SetActive(true);
        }
        else if (floor.floorPartType == FloorPart.FloorPartType.End)
        {
            OnLevelPassed?.Invoke(currentLevel.level);
            winPopUp.SetActive(true);
        }
    }

    public void QuitGame()
    {
        Platform.OnPlatformReady -= GetPlatform;
        Platform.OnPlatformReady -= PauseGame;
        Application.Quit();
        Debug.Log("Game Quited");
    }

    public enum EndCondition
    {
        Win,
        Lose
    }
}
