//using Palmmedia.ReportGenerator.Core.Parser.Analysis;
using System;
using System.Collections;
using System.Collections.Generic;
//using Unity.PlasticSCM.Editor.UI;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UIElements;

public class Ball : MonoBehaviour
{
    public Vector2 velocity = new Vector2(0, -10f);
    [SerializeField] float jumpForce;
    [SerializeField]
    private bool powerUp = false;
    public bool lockPowerUp = false;
    [SerializeField] bool collided = false;
    [SerializeField] bool jumped = false;
    public int repeat = 10;
    [SerializeField] GameObject particle;
    [SerializeField] float fakeGravity;

    float powerUpSTR;
    float powerUpEND;

    public Rigidbody rb;
    Coroutine PowerUpCR;

    public Action SuperBallEvent;

    public bool PowerUp
    {
        get
        {
            return powerUp;
        }
        set
        {
            powerUp = lockPowerUp || (rb.velocity.y <= -40f);

        }
    }
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        LevelManager.LevelRestarted += RestartBallPosition;
    }
    private void Start()
    {
        rb.velocity = velocity;
    }

    private void OnCollisionEnter(Collision collision)
    {
        Debug.Log("OnCollisionEnter");
        ContactPoint contact = collision.contacts[0];

        // Check if the collision happens along the x-axis
        if (Mathf.Abs(contact.normal.x) > Mathf.Abs(contact.normal.y) && Mathf.Abs(contact.normal.x) > Mathf.Abs(contact.normal.z))
        {
            Debug.Log("Ball collided with platform along the x-axis");
            float CollDiff = Mathf.Abs(transform.position.y) % 5;
            if (1.3f > CollDiff && CollDiff > 0)
            {
                float moveUp = 1.5f - CollDiff;
                CollDiff = 5 - CollDiff;
                transform.position = new Vector3(transform.position.x, transform.position.y + moveUp, transform.position.z);
                Jump(jumped);
            }
        }
        collision.transform.GetComponent<IInteractable>()?.OnInteractEnter(this);
    }

    private void OnTriggerEnter(Collider other)
    {
        other.transform.GetComponent<IInteractable>()?.OnInteractEnter(this);
    }

    public void OnPartCollided(FloorPart part)
    {
        if (!collided)
        {
            collided = true;
            jumped = true;
            Jump(jumped);
            if(powerUp)
            {
                powerUp = false;
            }
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        StartCoroutine(BoolSet());
        Debug.Log("OnCollisionExit");
    }

    IEnumerator BoolSet()
    {
        yield return new WaitForSeconds(0.2f);
        collided = false;
        jumped = false;
    }

    private void Jump(bool jumped)
    {
        if (jumped)
        {
            Debug.Log("Player Jumped");
            rb.velocity = Vector3.zero;
            rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
        }
    }
    private void FixedUpdate()
    {
        rb.velocity = new Vector3(0, rb.velocity.y + fakeGravity, 0);
        if (rb.velocity.y <= -40f)
        {
            PowerUp = true;
        }

        if (powerUpSTR <= powerUpEND)
        {
            EndPowerBall();
        }
        else if (lockPowerUp)
        {
            powerUpSTR = transform.position.y;
        }
    }

    public void RestartBallPosition()
    {
        collided = false;
        jumped = false;
        PowerUp = false;
        rb.velocity = 2 * velocity;
        transform.position = new Vector3(0, 25, 5);
    }

    public void MakeSuperBall()
    {
        powerUpSTR = transform.position.y;
        powerUpEND = powerUpSTR - 27.5f;

        rb.AddForce(Vector3.up * -jumpForce, ForceMode.VelocityChange);
        lockPowerUp = true;
        PowerUp = true;
        particle.SetActive(true);

        SuperBallEvent?.Invoke();
    }

    public void EndPowerBall()
    {
        lockPowerUp = false;
        particle.SetActive(false);

        SuperBallEvent?.Invoke();

        collided = false;
        jumped = false;
    }

    private void OnApplicationQuit()
    {
        LevelManager.LevelRestarted -= RestartBallPosition;
    }
}
