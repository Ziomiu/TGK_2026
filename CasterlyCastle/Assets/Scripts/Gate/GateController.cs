using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class GateController : MonoBehaviour
{
    public Transform fallHingePoint;

    public float openHeight = 5f;
    public float speed = 2f;

    [Header("Destroyed Gate")]
    public float fallSpeed = 90f;

    [Header("UI")]
    public GateButton gateButton;

    private Vector3 closedPosition;
    private Vector3 openPosition;
    private Vector3 targetPosition;

    public bool IsOpen { get; private set; }
    public bool IsClosing { get; private set; }
    public bool IsDestroyed { get; private set; }

    private bool isMoving = false;
    private bool isFalling = false;

    public bool IsFalling => isFalling;
    public bool CanCrush => IsClosing || isFalling;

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
        if (IsDestroyed) return;

        if (IsOpen)
            CloseGate();
        else
            OpenGate();
    }

    public void OpenGate()
    {
        if (IsDestroyed) return;

        IsOpen = true;
        IsClosing = false;
        isMoving = true;
        targetPosition = openPosition;

        if (obstacle != null)
            obstacle.enabled = false;
    }

    public void CloseGate()
    {
        if (IsDestroyed) return;

        IsOpen = false;
        IsClosing = true;
        isMoving = true;
        targetPosition = closedPosition;
    }

    public void DestroyGate()
    {
        if (IsDestroyed) return;

        IsDestroyed = true;
        IsOpen = true;
        IsClosing = false;
        isMoving = false;

        EnemyMovement.gateOpened = true;

        if (gateButton != null)
            gateButton.HidePrompt();

        if (obstacle != null)
            obstacle.enabled = false;

        StartCoroutine(FallGate());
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

    private IEnumerator FallGate()
    {
        isFalling = true;

        Renderer gateRenderer = GetComponent<Renderer>();
        float halfHeight = 2.5f;

        if (gateRenderer != null)
            halfHeight = gateRenderer.bounds.size.y / 2f;

        Vector3 hingePoint =
            fallHingePoint != null
                ? fallHingePoint.position
                : transform.position - Vector3.up * halfHeight;

        float rotated = 0f;

        while (rotated < 90f)
        {
            float step = fallSpeed * Time.deltaTime;

            if (rotated + step > 90f)
                step = 90f - rotated;

            transform.RotateAround(
                hingePoint,
                transform.right,
                step
            );

            rotated += step;

            yield return null;
        }

        isFalling = false;
    }
}