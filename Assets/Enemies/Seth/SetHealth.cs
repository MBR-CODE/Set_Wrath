using TMPro;
using Unity.Behavior;
using UnityEngine;
using UnityEngine.UI;

public class SetHealth : MonoBehaviour
{
    BehaviorGraphAgent agent;

    public int maxHealth = 300;
    public int currentHealth;

    public bool dead = false;

    //ui
    public Image healthFill;
    public GameObject BossUi;

    void Start()
    {
        agent = GetComponent<BehaviorGraphAgent>();
        currentHealth = maxHealth;
        UpdateUI();
    }

    void Update()
    {
        
    }

    public void TakeDamage(int damage)
    {
        if (dead)
            return;

        currentHealth -= damage;
        UpdateUI();
        Debug.Log("set" + damage);
        if (currentHealth <= 0)
            Die();
    }

    void UpdateUI()
    {
        healthFill.fillAmount = (float)currentHealth / maxHealth;
    }

    void Die()
    {
        if (dead)
            return;

        dead = true;
        GetComponent<BehaviorGraphAgent>().enabled = false;
        GetComponent<Animator>().SetTrigger("Die");
    }

    //animation event 
    public void BossDefeated()
    {
        BossUi.SetActive(false);
        GameManager.instance.Win();
    }
}
