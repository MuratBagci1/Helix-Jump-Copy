using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
//using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.EventSystems;

public class LevelManager : MonoBehaviour
{
    [SerializeField] FloorPart.FloorPartType tempPartType;
    [SerializeField] GameObject platformPrefab;
    Platform platform;
    MenuManager menuManager;
    FloorList floorList;

    [SerializeField] LevelLoader[] levels;
    [SerializeField] GameObject LevelsMenu;

    int typeInt = 0;

    public static Action<bool> OnLoadLevel;
    public static Action LevelRestarted;
    public static Action<LevelLoader> OnProgress;

    private void Awake()
    {
        MenuManager.MenuManagerReady += GetMenuManager;
        Platform.OnPlatformReady += GetPlatform;
    }

    private void Start()
    {
        menuManager.OnPlayAgain += RestartLevel;
        menuManager.OnNewLevel += LoadNextLevel;
        menuManager.OnNewLevel += SaveProgress;
        menuManager.OnRePlay += ClearPlayerPrefs;
        SaveLevel();
    }

    private void GetMenuManager()
    {
        menuManager = MenuManager.Instance;
        menuManager.OpenCloseMenu(true);
        //menuManager.OnLevelPassed += SaveProgress;
        MenuManager.MenuManagerReady -= GetMenuManager;

        foreach (LevelLoader levelLoader in levels)
        {
            levelLoader.OnLevelSelected += RestartLevel;
        }

    }

    private void GetPlatform(Platform platform)
    {
        this.platform = platform;
        floorList = FloorList.Instance;
    }

    public void LoadLevel(int level)
    {
        Debug.Log("levelloaded");

        if (platform != null)
        {
            platform.DestroyPlatform();
            floorList.ManageList(false);
        }
        Instantiate(platformPrefab, new Vector3(0, -70, 10), Quaternion.identity);
        menuManager.currentLevel = levels[level - 1];

        StartCoroutine(LoadGameCR(level));

        //menuManager.OpenCloseMenu(false);
    }

    IEnumerator LoadGameCR(int level)
    {
        yield return new WaitUntil(() => FloorList.Instance.floorListComplete);
        string partID = null;
        int typeInt = 0;
        int partCounter = 0;
        FloorPart.FloorPartType tempType;
        foreach (Floor floor in FloorList.Instance.floors)
        {
            foreach (FloorPart part in floor.parts)
            {
                partID = level.ToString() + partCounter.ToString();
                if (!PlayerPrefs.HasKey(partID))
                {
                    Debug.Log("Save Bulunamadý");
                }
                typeInt = PlayerPrefs.GetInt(partID);
                tempType = (FloorPart.FloorPartType)typeInt;
                part.ChangeFloorType(tempType);

                partCounter++;
            }
        }
        OnLoadLevel?.Invoke(false);
    }

    public void SaveLevel()
    {
        string partID = null;

        foreach (LevelLoader levelLoader in levels)
        {
            if (!PlayerPrefs.HasKey(levelLoader.level.ToString() + "0"))
            {
                for (int i = 0; i < 432; i++)
                {
                    int chance = UnityEngine.Random.Range(0, 10);
                    if (chance == 0)
                    {
                        tempPartType = FloorPart.FloorPartType.Obstacle;
                    }
                    else if (chance > 6)
                    {
                        tempPartType = FloorPart.FloorPartType.Empty;
                    }
                    else
                    {
                        tempPartType = FloorPart.FloorPartType.Normal;
                    }
                    partID = levelLoader.level.ToString() + i.ToString();
                    typeInt = (int)tempPartType;
                    PlayerPrefs.SetInt(partID.ToString(), typeInt);
                }
            }
        }
    }

    //MenuManager ile level buttonlarý için kullanýlacak
    public void SaveProgress(int level)
    {
        string levelSaveID = level.ToString() + "Passed";
        string nextLevelID = (level + 1).ToString() + "Passed";
        PlayerPrefs.SetInt(levelSaveID, 1);
        levels[level - 1].passCheck = true;
        levels[level - 1].currentCheck = false;
        PlayerPrefs.SetInt(nextLevelID, 2);
        levels[level].currentCheck = true;
        //OnProgress?.Invoke(levels[level - 1]);
    }

    public void RestartLevel(int level)
    {
        LevelRestarted?.Invoke();
        LoadLevel(level);
        if (floorList != null)
        {
            floorList.ManageList(false);
        }
        menuManager.RestartGame(MenuManager.EndCondition.Lose);
    }

    public void LoadNextLevel(int level)
    {
        level++;
        floorList.ManageList(false);
        LevelRestarted?.Invoke();
        LoadLevel(level);
        menuManager.RestartGame(MenuManager.EndCondition.Win);
    }

    private void ClearPlayerPrefs()
    {
        PlayerPrefs.DeleteAll();
        ClearLevelStatus();
        SaveLevel();
    }

    private void ClearLevelStatus()
    {
        foreach (LevelLoader level in levels)
        {
            if (level.level == 1)
            {
                level.currentCheck = true;
                level.passCheck = false;
            }
            else
            {
                level.currentCheck = false;
                level.passCheck = false;
            }
        }
    }

    private void OnApplicationQuit()
    {
        menuManager.OnPlayAgain -= LoadLevel;
        Platform.OnPlatformReady -= GetPlatform;
    }
}