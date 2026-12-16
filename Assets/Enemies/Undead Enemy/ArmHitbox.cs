using UnityEngine;

public class ArmHitbox : MonoBehaviour
{
    public UndeadCombat combat;

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    private void OnTriggerStay(Collider other)
    {
        combat.TryHit(other);
    }
}
