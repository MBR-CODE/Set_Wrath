using UnityEngine;

public class MeteorController : MonoBehaviour
{
    public float radius = 5f;
    bool exploded = false;
    public LayerMask groundLayer;
    public GameObject impactEffect;

    void Start()
    {
        // Failsafe: destroy the meteor if it never hits anything
        Destroy(gameObject, 10f);
    }

    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (exploded)
            return;

        exploded = true;

        Explode();
    }

    void Explode()
    {
        Collider[] hits = Physics.OverlapSphere(transform.position, 5f);

        foreach (Collider hit in hits)
        {
            if (!hit.CompareTag("Player"))
                continue;

            // Damage falls off with distance from the impact
            float distance = Vector3.Distance(transform.position, hit.transform.position);
            int damage;

            if (distance <= 1.5f)
                damage = 30;
            else if (distance <= 3f)
                damage = 20;
            else
                damage = 10;

            hit.GetComponent<PlayerBlock>()?.ReceiveAttack(damage, transform, true,true);
        }

        Instantiate(impactEffect, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
