using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float hitForce = 6f;

    void OnCollisionEnter(Collision collision)
    {
       
        if(collision.transform.tag == "Enemy") { 
        Enemy enemy = collision.gameObject.GetComponent<Enemy>();

        if (enemy != null)
        {
            CollisionEffect effect = GetRandomEffect();
            Vector3 hitDirection = collision.contacts[0].normal * -1;

            enemy.TakeHit(effect, hitDirection, hitForce);
        }
        }
    }

    CollisionEffect GetRandomEffect()
    {
        int rand = Random.Range(0, 3);
        return (CollisionEffect)rand;
    }
}
