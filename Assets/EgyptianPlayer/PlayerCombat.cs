using System.Collections.Generic;
using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    // Three-hit combo driven by animation events: clicking inside the combo window queues the next, stronger hit.

    Animator ani;
    PlayerBlock block;

    public bool attacking = false;
    public bool hasSacredGear = false;

    bool comboWindow = false;
    bool comboQueued = false;
    bool attackActive = false;

    int currentDamage = 0;
    int comboLevel = 1;

    //combat feedback
    public GameObject floatingTextPrefab;

    HashSet<GameObject> hitTargets = new HashSet<GameObject>();

    void Start()
    {
        ani = GetComponent<Animator>();
        block = GetComponent<PlayerBlock>();
    }

    void Update()
    {
        if (!hasSacredGear || block.blocking)
            return;
        if (Input.GetMouseButtonDown(0))
        {
            // Start combo
            if (!attacking)
            {
                StartAttack();
            }

            // Continue combo
            else if (comboWindow)
            {
                comboQueued = true;
            }
        }
    }

    public void StartAttack()
    {
        attacking = true;
        ani.SetTrigger("Attack");
    }

    public void Attack1Start()
    {
        Debug.Log("Attack1Start");
        attackActive = true;
        currentDamage = 10;
        hitTargets.Clear();
    }

    public void Attack1Decision()
    {
        attackActive = false;
        comboWindow = false;

        if (comboQueued)
        {
            comboLevel = 2;
            comboQueued = false;
        }
        else
        {
            comboLevel = 1;
        }
    }

    public void Attack2Start()
    {
        Debug.Log("Attack2Start");
        attackActive = true;
        currentDamage = (comboLevel >= 2) ? 20 : 10;
        hitTargets.Clear();
    }

    public void Attack2Decision()
    {
        attackActive = false;
        comboWindow = false;

        if (comboQueued)
        {
            comboLevel = 3;
            comboQueued = false;
        }
        else
        {
            comboLevel = 1;
        }
    }

    public void Attack3Start()
    {
        Debug.Log("Attack3Start");
        attackActive = true;
        currentDamage = (comboLevel >= 3) ? 30 : 10;
        hitTargets.Clear();
    }

    public void OpenComboWindow()
    {
        comboWindow = true;
        Debug.Log("Combo Window Open");
    }


    public void EndCombo()
    {
        attackActive = false;

        attacking = false;
        comboQueued = false;
        comboWindow = false;
        comboLevel = 1;
    }

    public void TryHit(Collider other)
    {
        if (!attackActive)
            return;

        Debug.Log(other.name);

        if (!other.CompareTag("Enemy") && !other.CompareTag("Set"))
        {
            Debug.Log("Wrong tag");
            return;
        }

        Debug.Log("Enemy found");

        if (hitTargets.Contains(other.gameObject))
            return;

        hitTargets.Add(other.gameObject);

        Debug.Log("Hit for " + currentDamage);
         
        // A target has either UndeadHealth or SetHealth; damage whichever is present
        other.GetComponent<UndeadHealth>()?.TakeDamage(currentDamage);
        other.GetComponent<SetHealth>()?.TakeDamage(currentDamage);

        GameObject obj = Instantiate(floatingTextPrefab, transform.position + Vector3.up * 2, Quaternion.identity);

        FloatingText ft = obj.GetComponent<FloatingText>();

        Color color = Color.white;

        if (currentDamage == 20)
            color = Color.yellow;
        else if (currentDamage == 30)
            color = Color.red;

        ft.SetText(currentDamage.ToString(), color);

    
    }

}
