using UnityEngine;

public class FollowObj : MonoBehaviour
{
    [SerializeField] private Vector3 offset;
    [SerializeField] private Transform target;
    [SerializeField] private float lerpTime;

    public void FixedUpdate()
    {
        transform.position = Vector3.Lerp(transform.position, target.position + offset, lerpTime); // new Vector3(transform.position.x, 2 + cameraPosition, transform.position.z);
    }
}
