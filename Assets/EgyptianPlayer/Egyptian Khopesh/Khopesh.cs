using UnityEngine;

public class Khopesh : MonoBehaviour
{
    public PlayerCombat combat;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Touching " + other.name);
        combat.TryHit(other);
    }

    void Start()
    {
        
    }

    void Update()
    {
        
    }
}
