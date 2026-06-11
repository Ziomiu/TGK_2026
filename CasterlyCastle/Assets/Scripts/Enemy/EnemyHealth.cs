using UnityEngine;
using UnityEngine.Events;

public class TargetHealth : MonoBehaviour
{
    [Header("Health Settings")]
    [SerializeField] private float maxHealth = 100f;
    
    // Public property accessible by other scripts (like EnemyMovement)
    public float health { get; set; }

    [Header("Events")]
    public UnityEvent OnDamageTaken;
    public UnityEvent OnDestroyed;

    private bool isDestroyed = false;

    void Awake()
    {
        // Initialize current health to max health on start
        health = maxHealth;
    }

    void Update()
    {
        // Continuously check if health has dropped to or below 0
        if (health <= 0 && !isDestroyed)
        {
            Die();
        }
    }

    /// <summary>
    /// Alternative method if you ever want to deal damage via a function call 
    /// instead of directly modifying the public health property.
    /// </summary>
    public void TakeDamage(float amount)
    {
        if (isDestroyed) return;

        health -= amount;
        OnDamageTaken?.Invoke();
    }

    private void Die()
    {
        isDestroyed = true;
        
        // Trigger any custom actions assigned in the Unity Inspector
        OnDestroyed?.Invoke();

        // Default behavior: remove the target from the scene
        Destroy(gameObject);
    }
}