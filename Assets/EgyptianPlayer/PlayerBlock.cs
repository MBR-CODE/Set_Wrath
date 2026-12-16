using UnityEngine;

public class PlayerBlock : MonoBehaviour
{
    Animator ani;
    PlayerCombat combat;
    PlayerHealth health;

    public bool blocking = false;
    public GameObject floatingTextPrefab;

    void Start()
    {
        ani = GetComponent<Animator>();
        combat = GetComponent<PlayerCombat>();
        health = GetComponent<PlayerHealth>();
    }

    void Update()
    {
        if (combat.attacking)
            return;

        if (Input.GetMouseButton(1))
        {
            blocking = true;
            ani.SetBool("Blocking", true);
        }
        else
        {
            blocking = false;
            ani.SetBool("Blocking", false);
        }
    }

    public void ReceiveAttack(int damage, Transform attacker, bool strongHit, bool unblockable)
    {
        if (unblockable)
        {
            health.TakeDamage(damage, strongHit);
            return;
        }

        if (!blocking)
        {
            health.TakeDamage(damage, strongHit);
            return;
        }

        Vector3 dir = attacker.position - transform.position;
        dir.y = 0;

        float angle = Vector3.Angle(transform.forward, dir);

        // Angle is measured from the facing direction, so 60 degrees covers a 120 degree arc in front
        if (angle <= 60f)
        {
            Debug.Log("Blocked");
            GameObject obj = Instantiate(floatingTextPrefab, transform.position + Vector3.up * 2, Quaternion.identity);
            obj.GetComponent<FloatingText>().SetText("BLOCK", Color.blue);

            attacker.GetComponent<UndeadCombat>()?.Stun();
            return;
        }
        else
        {
            health.TakeDamage(damage,strongHit);
        }
    }
}
