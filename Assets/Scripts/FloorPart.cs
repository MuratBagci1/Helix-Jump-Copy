using DG.Tweening;
using JetBrains.Annotations;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
//using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.Events;

public class FloorPart : MonoBehaviour, IInteractable
{
    [SerializeField] public FloorPartType floorPartType;
    public MeshCollider collider;
    public MeshRenderer renderer;
    [SerializeField] Material redMaterial;
    [SerializeField] Material greenMaterial;
    [SerializeField] Material yellowMaterial;
    [SerializeField] Material grayMaterial;
    Ball ball;
    Floor floor;
    bool destroyed;
    public int partID;

    public Action BreakEvent;
    public Action OnLastStartFinish;
    private void Awake()
    {
        Debug.Log("part Awake çalýþtý");
        ball = FindObjectOfType<Ball>();

        floor = GetComponentInParent<Floor>();
        renderer = GetComponent<MeshRenderer>();
        collider = GetComponent<MeshCollider>();
    }

    void Start()
    {
        //partID = (int)transform.parent.transform.position.y;
        if (floorPartType.Equals(FloorPartType.None))
        {
            if (transform.parent.gameObject.name == Utils.PKEY_FINAL_FLOOR)
            {
                floorPartType = FloorPartType.End;
            }
            else
            {
                floorPartType = (FloorPartType)UnityEngine.Random.Range(1, 4);
            }

            switch (floorPartType)
            {
                case FloorPartType.Normal:
                    break;
                case FloorPartType.Obstacle:
                    renderer.material = redMaterial;
                    break;
                case FloorPartType.End:
                    renderer.material = greenMaterial;
                    break;
                case FloorPartType.Empty:
                    renderer.enabled = false;
                    collider.enabled = false;
                    break;
                default:
                    break;
            }
            if(floor != null)
            {
                floor.MoveParts += MovePart;
            }
            //Ball.OnSuperBallEvent += SetCollider;
        }
        if (floor != null)
        {
            if (floor.parts != null)
            {
                floor.parts.Add(this);

            }
        }

        ball.SuperBallEvent += SetCollider;
        OnLastStartFinish?.Invoke();
    }

    private void Update()
    {
        if (transform.position.y > ball.transform.position.y && !floorPartType.Equals(FloorPartType.End))
        {
            DestroyFloor(ball.PowerUp);
        }

    }

    public void SetCollider()
    {
        if (ball.lockPowerUp)
        {
            collider.enabled = false;
        }
        else if (!ball.lockPowerUp && (floorPartType != FloorPartType.Empty))
        {
            collider.enabled = true;
        }
    }

    public void DestroyFloor(bool powerUp)
    {
        //Ball.OnSuperBallEvent -= SetCollider;

        if (powerUp || transform.position.y > ball.transform.position.y)
        {
            Debug.Log("DestroyFloor methodu çalýþtý");
            floor.lastFloorPart.BreakEvent?.Invoke();
        }
        destroyed = true;
    }

    private void MovePart()
    {
        collider.enabled = false;
        renderer.material = grayMaterial;
        Vector3 target = transform.position + transform.forward * 6f;
        transform.DOMove(target, 2f);
        ball.SuperBallEvent -= SetCollider;
        floor.MoveParts -= MovePart;
    }

    public void BallCollided(bool powerUp)
    {
        switch (floorPartType)
        {
            case FloorPartType.Normal:
                DestroyFloor(powerUp); break;
            case FloorPartType.Obstacle:
                GameOver(powerUp); break;
            case FloorPartType.End:
                Win(); break;
            case FloorPartType.Empty:
                GainPoint(); break;
            default:
                break;
        }
    }

    private void Win()
    {
        MenuManager.Instance.GameEnded(this);
    }

    private void GainPoint()
    {
        //MenuManager.Instance.points++;
    }

    private void GameOver(bool powerUp)
    {

        if (powerUp)
        {
            DestroyFloor(powerUp);
        }
        else
        {
            MenuManager.Instance.GameEnded(this);
        }
    }

    public void ChangeFloorType(FloorPartType type)
    {
        Debug.Log("part ChangeFloorType çalýþtý");
        floorPartType = type;
        switch (type)
        {
            case FloorPartType.Normal:
                renderer.enabled = true;
                collider.enabled = true;
                renderer.material = yellowMaterial;
                break;
            case FloorPartType.Obstacle:
                renderer.enabled = true;
                collider.enabled = true;
                renderer.material = redMaterial;
                break;
            case FloorPartType.End:
                renderer.enabled = true;
                collider.enabled = true;
                renderer.material = greenMaterial;
                break;
            case FloorPartType.Empty:
                renderer.enabled = false;
                collider.enabled = false;
                break;
            default:
                break;
        }
    }

    private void OnDestroy()
    {

        ball.SuperBallEvent -= SetCollider;
    }

    public void OnInteractEnter(Ball ball)
    {
        BallCollided(ball.PowerUp);
        ball.OnPartCollided(this);
    }

    public void OnInteractExit(Ball ball)
    {
        throw new NotImplementedException();
    }

    public enum FloorPartType
    {
        None,
        Normal,
        Obstacle,
        Empty,
        End
    }
}