using UnityEngine;
using System.Collections;

public enum CollisionEffect
{
    Stun,
    Knockback,
    Float
}


public class Enemy : MonoBehaviour
{
    public float moveSpeed = 2f;
    public int health = 3;
    public float damageToCatapult = 1f;

    private Rigidbody rb;
    private bool isStunned;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        if (isStunned) return;

        // Linear movement toward the catapult (negative Z example)
        rb.velocity = new Vector3(0, rb.velocity.y, moveSpeed);
    }

    public void TakeHit(CollisionEffect effect, Vector3 hitDir, float force)
    {
        health--;

        switch (effect)
        {
            case CollisionEffect.Stun:
                StartCoroutine(StunCoroutine(1.5f));
                break;

            case CollisionEffect.Knockback:
                rb.AddForce(hitDir * force, ForceMode.Impulse);
                break;

            case CollisionEffect.Float:
                rb.useGravity = false;
                rb.velocity = Vector3.up * 3f;
                StartCoroutine(RestoreGravity(2f));
                break;
        }

        if (health <= 0)
            Destroy(gameObject);
    }

    IEnumerator StunCoroutine(float duration)
    {
        isStunned = true;
        yield return new WaitForSeconds(duration);
        isStunned = false;
    }

    IEnumerator RestoreGravity(float delay)
    {
        yield return new WaitForSeconds(delay);
        rb.useGravity = true;

    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Catapult"))
        {
            // You lose condition or reduce HP
            Debug.Log("Catapult hit by enemy!");
            Destroy(gameObject);
        }
    }
}
