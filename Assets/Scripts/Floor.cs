using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using static FloorPart;

public class Floor : MonoBehaviour
{
    public List<FloorPart> parts;
    public bool emptyFloorCheck;
    public FloorPart lastFloorPart;

    MenuManager menuManager = MenuManager.Instance;

    public Action MoveParts;

    private void Awake()
    {
        parts = new List<FloorPart>();
        lastFloorPart = transform.GetChild(11).GetComponent<FloorPart>();
        lastFloorPart.BreakEvent += BreakFloor;
        lastFloorPart.OnLastStartFinish += AddToList;
    }

    private void AddToList()
    {
        foreach (FloorPart floorPart in parts)
        {
            if (floorPart.floorPartType == FloorPart.FloorPartType.Empty)
            {
                emptyFloorCheck = true;
            }
        }
        if (!emptyFloorCheck)
        {
            lastFloorPart.ChangeFloorType(FloorPartType.Empty);
        }
        FloorList.Instance.ManageList(true, this);
    }

    public void BreakFloor()
    {
        MoveParts?.Invoke();
        //DoTween ile yap!
        menuManager.PointsChanged();
        //menuManager.pointAdded = true;

        StartCoroutine(DisableFloor());

        
        lastFloorPart.BreakEvent -= BreakFloor;
    }

    private IEnumerator DisableFloor()
    {
        yield return new WaitForSeconds(0.5f);
        menuManager.pointAdded = false;
        gameObject.SetActive(false);
    }
}