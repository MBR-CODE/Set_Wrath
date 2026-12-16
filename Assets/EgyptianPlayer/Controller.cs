using Unity.Cinemachine;
using UnityEngine;

public class Controller : MonoBehaviour
{
    // Third-person player controller: camera-relative movement, jumping, gravity and enemy target lock.
    
    //player segment 
    public CharacterController cont; 
    public Animator ani;
    public SacredGearPickup gear;

    float speed;
    float yVelocity;
   
    //camera segment 
    public Camera cam; 
    
    //required variables 
    public float rotSpeed = 10f; 
    public float jump = 5f; 
    public float runJump = 10f; 
    public float gravity = -20f; 

    Vector3 moveDirection;

    //target lock 
    public bool locked = false;
    public Transform target;
    public CinemachineCamera thirdPersonCam;
  
    void Start() 
    { 
        cont = GetComponent<CharacterController>(); 
        ani = GetComponent<Animator>(); 

        Cursor.lockState = CursorLockMode.Locked; 
        Cursor.visible = false; 
    }

    void Update() 
    { 
        HandleMovement(); 
        HandleJump(); 
        HandleGravity();
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            ToggleLock();
        }

        // Release the lock when the target leaves the camera view
        if (locked && target != null)
        {
            Vector3 screenPos = cam.WorldToViewportPoint(target.position);

            if (screenPos.z < 0 || screenPos.x < 0 || screenPos.x > 1 ||screenPos.y < 0 || screenPos.y > 1)
            {
                ToggleLock();
            }
        }

        if (locked && target == null)
        {
            locked = false;
        }

    }

    void HandleMovement()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 camForward = cam.transform.forward;
        Vector3 camRight = cam.transform.right;

        camForward.y = 0;
        camRight.y = 0;

        camForward.Normalize();
        camRight.Normalize();

        moveDirection = z * camForward + x * camRight;

        bool moving = moveDirection.magnitude > 0.1f;

        // Run only while Shift is held and the player is moving
        bool running = Input.GetKey(KeyCode.LeftShift) && moving;

        float Speed = 0f;

        if (moving)
        {
            Speed = running ? 2f : 1f;

            if (moving)
            {
                Quaternion Rotation = Quaternion.LookRotation(moveDirection);
                transform.rotation = Quaternion.Slerp(transform.rotation, Rotation, rotSpeed * Time.deltaTime);
            }
        }

        // Ramp the animator Speed at a fixed rate (MoveTowards reaches the target exactly; Lerp left the blend unsettled)
        speed = Mathf.MoveTowards(speed, Speed, 6f * Time.deltaTime);

        ani.SetFloat("Speed", speed);
        ani.SetBool("Running", running);
    }

    void HandleJump()
    {
        if (Input.GetKeyDown(KeyCode.Space)&& cont.isGrounded)
        {
            yVelocity = speed > 0.7f ? runJump : jump;

            Debug.Log("jump");
            ani.SetTrigger("Jump");
        }
    }

    // Apply gravity in the air; keep a small downward force when grounded so isGrounded stays reliable
    void HandleGravity()
    {
        if (cont.isGrounded)
        {
            if (yVelocity < 0)
                yVelocity = -2f;
        }
        else
        {
            yVelocity += gravity * Time.deltaTime;
        }

        ani.SetBool("Ground", cont.isGrounded);
    }

    void OnAnimatorMove()
    {
        if (cont == null)
            return;

        Vector3 deltaMove;

        if (cont.isGrounded)
        {
            if (!locked)
            {
                deltaMove = ani.deltaPosition;
            }
            else
            {
                float moveSpeed = speed > 1.5f ? runJump : jump;
                deltaMove = moveDirection.normalized * moveSpeed * Time.deltaTime;
            }
        }
        else
        {
            //in air movement 
            float moveSpeed = speed > 1.5f ? runJump : jump;
            deltaMove = moveDirection.normalized * moveSpeed * Time.deltaTime;
        }

        deltaMove.y = yVelocity * Time.deltaTime;

        cont.Move(deltaMove);
    }
    void OnApplicationFocus(bool focus)
    {
        // Lock and hide the cursor while the game window has focus
        Cursor.lockState =focus ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !focus;
    }

    public void PickUp()
    {
        gear.EquipGear();
    }

    public void StartCutScene()
    {
        // Look up the cutscene at runtime instead of holding a reference
        FindFirstObjectByType<SetCutscene>().StartCutsceneSequence();
    }

    void ToggleLock()
    {
        if (locked)
        {
            locked = false;

            if (target != null)
            {
                Transform circle = target.Find("TargetCircle");

                if (circle != null)
                    circle.gameObject.SetActive(false);
            }

            target = null;

        }
        else
        {
            FindTarget();
        }
    }

    void FindTarget()
    {
        // Lock onto the nearest on-screen enemy (or Seth) and show its target circle

        float nearestDistance = Mathf.Infinity;
        Transform nearest = null;

        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject set = GameObject.FindGameObjectWithTag("Set");

        foreach (GameObject enemy in enemies)
        {

            Vector3 screenPos = cam.WorldToViewportPoint(enemy.transform.position);
            bool visible = screenPos.z > 0 && screenPos.x > 0 && screenPos.x < 1 && screenPos.y > 0 && screenPos.y < 1;

            if (!visible)
                continue;

            float distance = Vector3.Distance(transform.position, enemy.transform.position);

            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = enemy.transform;
            }
        }

        if (set != null)
        {
            Vector3 screenPos = cam.WorldToViewportPoint(set.transform.position);
            bool visible = screenPos.z > 0 && screenPos.x > 0 && screenPos.x < 1 && screenPos.y > 0 && screenPos.y < 1;

            if (visible)
            {
                float distance = Vector3.Distance(transform.position, set.transform.position);

                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearest = set.transform;
                }
            }
        }

        target = nearest;

        if (target != null)
        {
            locked = true;
    
            Transform circle = target.Find("TargetCircle");

            if (circle != null)
                circle.gameObject.SetActive(true);
        }
    }

}
