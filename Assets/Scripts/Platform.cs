using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Platform : MonoBehaviour
{
    float speed = 0.1f;
    //Quaternion currentRot;
    //Quaternion targetRot;
    //Vector3 degree;
    [SerializeField] float sensitivity;
    [SerializeField] bool GameEnded;
    public bool lockRotation;
    //Rigidbody body;

    //platformu diðer scriptlere göndermek için kullanýlacak!
    public static Action<Platform> OnPlatformReady;

    private void Start()
    {
        OnPlatformReady?.Invoke(this);
        //body = GetComponent<Rigidbody>();
        //degree = new Vector3(90, 0, 0);
    }
    public void RotatePlatform(float diff)
    {
        if(!lockRotation)
        {
            //if (diff != 0)
            //{
            //    body.angularVelocity = new Vector3(0, diff * sensitivity, 0);

            }
            if (diff > 0) 
            {
                //body.angularVelocity = new Vector3(0,diff * sensitivity, 0);
                gameObject.transform.Rotate(0, diff * sensitivity, 0, Space.Self);
            }
            else
            {
                //body.angularVelocity = new Vector3(0, diff * sensitivity, 0);
                gameObject.transform.Rotate(0, diff * sensitivity, 0, Space.Self);
            }
    }
    
    public void DestroyPlatform()
    {
        //gameObject.SetActive(false);
        Destroy(gameObject);
    }
}