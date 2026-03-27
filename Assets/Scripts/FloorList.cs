using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloorList : MonoBehaviour
{
    public static FloorList Instance;
    public bool floorListComplete;
    public List<Floor> floors;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }
        Instance = this;
    }

    private void Update()
    {
        if (floors.Count == 36)
        {
            floorListComplete = true;
        }
    }

    public void ManageList(bool condition, Floor floor = null)
    {
        if (condition)
        {
            floors.Add(floor);
        }
        else if (!condition)
        {
            floors.Clear();
        }
    }
}
