using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public int maxHealth = 100;
    public int currentHealth;

    Animator animator;
    public bool dead = false;

    public Image healthFill;
    public TMP_Text healthText;

    //sound
    public AudioSource audioSource;
    public AudioClip hitSound;

    void Start()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
        UpdateUI();
    }

    void Update()
    {

    }

    public void TakeDamage(int damage , bool strongHit)
    {
        if (dead)
            return;

        currentHealth -= damage;
        UpdateUI();
        if (currentHealth > 0)
        {
            if (strongHit)
                animator.SetTrigger("HitStrong");
            else
                animator.SetTrigger("HitWeak");
        }
        else
        {
            Die();
        }
    }

    void UpdateUI()
    {
        healthFill.fillAmount = (float)currentHealth / maxHealth;
        healthText.text = currentHealth + "";
    }

    public void PlayHitSound()
    {
        audioSource.PlayOneShot(hitSound);
    }

    public void Die()
    {
        dead = true;
        GetComponent<Controller>().enabled = false;
        GetComponent<PlayerCombat>().enabled = false;
        GetComponent<PlayerBlock>().enabled = false;
        animator.ResetTrigger("Attack");
        animator.SetBool("Blocking", false);
        GameManager.instance.Lose();
        animator.SetTrigger("Die");
    }

}
