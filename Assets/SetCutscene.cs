using System.Collections;
using Unity.Behavior;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.AI;

public class SetCutscene : MonoBehaviour
{
    // Boss intro: switch to the cutscene camera, play effects, raise Seth, then start the fight.
    public CinemachineCamera playerVCam;
    public CinemachineCamera cutsceneVCam;

    public Controller controller;
    public PlayerCombat combat;
    public PlayerBlock block;

    public GameObject summonCircle;
    public GameObject redGlow;
    public GameObject tornado;
    public ParticleSystem dustStorm;


    public Transform setTransform;
    public Transform center;
    public float riseHeight = 30f;
    public float riseSpeed = 5f;

    public GameObject setObject;
    public BehaviorGraphAgent setGraph;
    public SetController setController;
    public Animator setAnimator;
    public GameObject bossHP;

    public ParticleSystem fire1;
    public ParticleSystem fire2;
    public ParticleSystem fire3;
    public ParticleSystem fire4;
    public ParticleSystem fire5;
    bool started = false;

    void Start()
    {

    }


    void Update()
    {
    }

    IEnumerator StartCutscene()
    {
        started = true;

        //freeze player
        controller.enabled = false;
        combat.enabled = false;
        block.enabled = false;
        
        //switch camera
        playerVCam.Priority = 0;
        cutsceneVCam.Priority = 100;

        yield return new WaitForSeconds(1f);

        //start effects
        setObject.SetActive(true);
        summonCircle.SetActive(true);
        redGlow.SetActive(true);
        tornado.SetActive(true);

        dustStorm.Play();
        fire1.Play();
        fire2.Play();
        fire3.Play();
        fire4.Play();
        fire5.Play();


        //give effects time to build up
        yield return new WaitForSeconds(2f);

        //raise Set from underground
        Vector3 startPos = setTransform.position;
        Vector3 endPos = startPos + Vector3.up * riseHeight;

        while (Vector3.Distance(setTransform.position, endPos) > 0.05f)
        {
            setTransform.position = Vector3.MoveTowards(
                setTransform.position,
                endPos,
                riseSpeed * Time.deltaTime);

            yield return null;
        }

        //dramatic pause
        yield return new WaitForSeconds(2f);

        //start fight
        bossHP.SetActive(true);

        NavMeshAgent agent = setObject.GetComponent<NavMeshAgent>();
        agent.Warp(center.position);

        setTransform.rotation = Quaternion.identity;

        setController.enabled = true;
        setGraph.enabled = true;

        setAnimator.SetTrigger("Cutscene");

        //return camera
        playerVCam.Priority = 100;
        cutsceneVCam.Priority = 0;

        summonCircle.SetActive(false);
        redGlow.SetActive(false);
        dustStorm.Stop();


        //restore player
        controller.enabled = true;
        combat.enabled = true;
        block.enabled = true;
    }

    public void StartCutsceneSequence()
    {
        if (!started)
            StartCoroutine(StartCutscene());
    }
}