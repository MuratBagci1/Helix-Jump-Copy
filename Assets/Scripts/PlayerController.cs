using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class PlayerController : MonoBehaviour
{
    [SerializeField] Vector2 touchStr, touchEnd;
    [SerializeField] float diff;
    [SerializeField] private float lerpTime;

    Platform platform;
    [SerializeField] Camera UICamera;

    private void Awake()
    {
        Platform.OnPlatformReady += GetPlatform;
    }

    private void FixedUpdate()
    {
        if (Input.GetMouseButtonDown(0))
        {
            MouseButtonDown();
        }
        if (Input.GetMouseButton(0))
        {
            MouseHold();
        }
        if (Input.GetMouseButtonUp(0))
        {
            MouseButtonUp();
        }

        //if(MenuManager.Instance.gameRestarted)
        //{
        //    platform = FindObjectOfType<Platform>();
        //    //MenuManager.Instance.gameRestarted = false;
        //}
    }

    void GetPlatform(Platform platform)
    {
        this.platform = platform;
    }

    private void MouseButtonDown()
    {
        if (platform == null)
        {
            platform = FindObjectOfType<Platform>();
        }
        touchStr = UICamera.ScreenToWorldPoint(Input.mousePosition);
    }

    private void MouseHold()
    {
        if (platform == null)
        {
            platform = FindObjectOfType<Platform>();
        }
        touchEnd = UICamera.ScreenToWorldPoint(Input.mousePosition);
        diff = touchStr.x - touchEnd.x;
        if (diff != 0)
        {
            platform.RotatePlatform(diff);
            touchStr = Vector3.Lerp(touchStr, touchEnd, lerpTime);
        }
    }

    private void MouseButtonUp()
    {
        touchStr = Vector2.zero;
        touchEnd = Vector2.zero;
        diff = 0;
    }
}
