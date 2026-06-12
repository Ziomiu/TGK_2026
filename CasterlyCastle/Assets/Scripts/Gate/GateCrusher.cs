using UnityEngine;
using System.Collections.Generic;

public class GateCrusher : MonoBehaviour
{
    public enum DamageMode
    {
        Closing,
        Falling
    }

    public GateController gate;
    public DamageMode damageMode;

    public int damage = 5;
    public float damageCooldown = 0.5f;

    private Dictionary<Component, float> lastDamageTime =
        new Dictionary<Component, float>();

    private void OnTriggerStay(Collider other)
    {
        if (gate == null) return;

        if (damageMode == DamageMode.Closing && !gate.IsClosing)
            return;

        if (damageMode == DamageMode.Falling && !gate.IsFalling)
            return;

        PlayerHealth playerHealth =
            other.GetComponentInParent<PlayerHealth>();

        Enemy enemy =
            other.GetComponentInParent<Enemy>();

        Component target = null;

        if (playerHealth != null)
            target = playerHealth;
        else if (enemy != null)
            target = enemy;
        else
            return;

        if (lastDamageTime.ContainsKey(target) &&
            Time.time - lastDamageTime[target] < damageCooldown)
            return;

        lastDamageTime[target] = Time.time;

        if (playerHealth != null)
            playerHealth.TakeDamage(damage);
        else if (enemy != null)
            enemy.TakeDamage(damage);
    }
}