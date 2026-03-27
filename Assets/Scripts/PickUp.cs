using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PickUp : MonoBehaviour, IInteractable
{
    bool startComplete;
    public Ball ball;
    public MeshRenderer renderer;
    public Platform platform;

    public float orbitSpeed = 100f;  // Speed of the orbit

    private void Awake()
    {
        renderer = GetComponent<MeshRenderer>();
        Platform.OnPlatformReady += AssignPlatform;
        //platform = GameObject.FindGameObjectWithTag(Utils.PKEY_PLATFORM).GetComponent<Platform>();
    }

    private void FixedUpdate()
    {
        if (startComplete)
        {
            Vector3 localAxis = platform.transform.up;
            transform.RotateAround(platform.transform.position, localAxis, orbitSpeed * Time.deltaTime);
        }
    }

    public void OnInteractEnter(Ball ball)
    {
        ball.MakeSuperBall();
        renderer.enabled = false;
    }

    public void OnInteractExit(Ball ball)
    {
        Destroy(this);
    }

    void AssignPlatform(Platform platform)
    {
        this.platform = platform;
        startComplete = true;
    }
}
