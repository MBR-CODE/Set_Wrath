using UnityEngine;

public class KillPlane : MonoBehaviour
{
    // Kill the player if they fall out of the level
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerHealth health = other.GetComponent<PlayerHealth>();

            if (health != null)
            {
                health.Die();
            }
        }
    }
}