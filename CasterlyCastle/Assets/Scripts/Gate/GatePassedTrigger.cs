using UnityEngine;

public class GatePassedTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        EnemyMovement enemyMovement =
            other.GetComponentInParent<EnemyMovement>();

        if (enemyMovement != null)
        {
            enemyMovement.MarkGatePassed();
        }
    }
}