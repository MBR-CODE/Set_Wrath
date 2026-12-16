using UnityEngine;
using UnityEngine.Animations;

public class SacredGearPickup : MonoBehaviour
{
    public Transform rightHandSocket;
    public Transform leftHandSocket;

    public GameObject khopesh;
    public GameObject shield;

    bool playerInside = false;
    bool pickedUp = false;

    public Animator animator;

    void Start()
    {

    }

    void Update()
    {
        if (playerInside && !pickedUp && Input.GetKeyDown(KeyCode.E))
        {
            pickedUp = true;
            animator.SetTrigger("PickUp");
            GameManager.instance.StartBossObjective();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInside = false;
        }
    }


    public void EquipGear()
    {
        khopesh.transform.SetParent(rightHandSocket);
        shield.transform.SetParent(leftHandSocket);

        khopesh.transform.localPosition = Vector3.zero;
        khopesh.transform.localRotation = Quaternion.identity;

        shield.transform.localPosition = Vector3.zero;
        shield.transform.localRotation = Quaternion.identity;

        GetComponent<Collider>().enabled = false;
        GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerCombat>().hasSacredGear = true;
    }



}
