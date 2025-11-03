using UnityEngine;

public class WolfMovement : MonoBehaviour
{
    // These three lines are what create the slots in the Inspector.
    public Transform pointA;
    public Transform pointB;
    public float speed = 2.0f;


    // --- The rest of the script ---
    private Transform currentTarget;

    void Start()
    {
        if (pointA == null || pointB == null)
        {
            Debug.LogError("Patrol points are not set!");
            this.enabled = false;
            return;
        }

        transform.position = pointA.position;
        currentTarget = pointB;
    }

    void Update()
    {
        transform.position = Vector3.MoveTowards(transform.position, currentTarget.position, speed * Time.deltaTime);
        transform.LookAt(currentTarget);

        if (Vector3.Distance(transform.position, currentTarget.position) < 0.1f)
        {
            if (currentTarget == pointB)
            {
                currentTarget = pointA;
            }
            else
            {
                currentTarget = pointB;
            }
        }
    }
}