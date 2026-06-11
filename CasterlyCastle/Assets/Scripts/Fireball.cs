using UnityEngine;

public class Fireball : MonoBehaviour
{
    public float speed = 10f;
    public int damage = 25;
    public float lifeTime = 5f;
    public GameObject impactEffect;

    private Rigidbody rb;
    private Vector3 moveDirection;

    private int ignoreProjectilesLayer;

    public void Initialize(Vector3 direction)
    {
        moveDirection = direction.normalized;
    }

    void Start()
    {
        ignoreProjectilesLayer = LayerMask.NameToLayer("IgnoreProjectiles");

        rb = GetComponent<Rigidbody>();
        rb.linearVelocity = moveDirection * speed;

        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        // 0. Ignore technical gameplay objects
        if (other.gameObject.layer ==
            LayerMask.NameToLayer("IgnoreProjectiles"))
        {
            return;
        }

        // 1. Check if the object we hit is on the "Enemy" layer
        if (other.gameObject.layer == LayerMask.NameToLayer("Enemy"))
        {
            Enemy enemy = other.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage);
            }
        }

        // 2. This code now runs for EVERYTHING the fireball hits
        if (impactEffect != null)
        {
            Instantiate(
                impactEffect,
                transform.position,
                Quaternion.identity
            );
        }

        Destroy(gameObject);
    }
}