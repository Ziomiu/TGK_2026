using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform anchor; // child of head/chest
    public float smoothSpeed = 15f;

    void LateUpdate()
    {
        // Smooth position
        transform.position = Vector3.Lerp(
            transform.position,
            anchor.position,
            smoothSpeed * Time.deltaTime
        );

        // Keep yaw only (ignore pitch/roll from animation)
        // transform.rotation = Quaternion.Euler(
        //     anchor.eulerAngles.x,
        //     anchor.eulerAngles.y,
        //     anchor.eulerAngles.z
        // );
    }
}