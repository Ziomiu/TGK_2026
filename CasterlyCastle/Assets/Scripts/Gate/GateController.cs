using UnityEngine;
using UnityEngine.AI;

public class GateController : MonoBehaviour
{
    public float openHeight = 5f;
    public float speed = 2f;

    private Vector3 closedPosition;
    private Vector3 openPosition;
    private Vector3 targetPosition;

    public bool IsOpen { get; private set; }
    public bool IsClosing { get; private set; }

    private bool isMoving = false;

    private NavMeshObstacle obstacle;

    void Start()
    {
        closedPosition = transform.position;
        openPosition = closedPosition + Vector3.up * openHeight;
        targetPosition = closedPosition;

        obstacle = GetComponent<NavMeshObstacle>();
    }

    public void ToggleGate()
    {
        if (IsOpen)
            CloseGate();
        else
            OpenGate();
    }

    public void OpenGate()
    {
        IsOpen = true;
        IsClosing = false;
        isMoving = true;
        targetPosition = openPosition;

        if (obstacle != null)
            obstacle.enabled = false;
    }

    public void CloseGate()
    {
        IsOpen = false;
        IsClosing = true;
        isMoving = true;
        targetPosition = closedPosition;
    }

    void Update()
    {
        if (!isMoving) return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPosition,
            speed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, targetPosition) < 0.01f)
        {
            transform.position = targetPosition;
            isMoving = false;

            if (!IsOpen)
            {
                IsClosing = false;

                if (obstacle != null)
                    obstacle.enabled = true;
            }
        }
    }
}