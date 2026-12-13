using System;
using System.Collections;
using NavMeshPlus.Components;
using Pathfinding;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    public GameObject gameObject;
    public MPlayerController mPC;
    Rigidbody2D rb;
    NavMeshAgent navMesh;
    float force;
  public MGameManager gameManager;
    [SerializeField] GameObject EnemySpawn;
    private new Vector3 pos;
    private new Vector3 direction;
    public float kbForce;
  
    public float KbDuration;
    public bool isPaused;
    public Transform origin;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isPaused = false;

        rb = GetComponent<Rigidbody2D>();
        navMesh = GetComponent<NavMeshAgent>();
        navMesh.updateRotation = false;
        navMesh.updateUpAxis = false;
       
        
    }

    // Update is called once per frame


    void Update()
    {
        
        
        if (gameManager.PlayerIsInSecondRoom == false && isPaused == false)
        {
            navMesh.destination = gameObject.transform.position;
        }
        if (gameManager.PlayerIsInSecondRoom == true)
        {
            navMesh.destination = EnemySpawn.transform.position;
        }
        if (KbDuration > 0)
        {
            KbDuration -= Time.deltaTime;
        }
        else
        {
            KbDuration = 0;
        }
    }
   


    public void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {


            mPC.playerHealth -= 1;

            KbDuration = 3;
            StartCoroutine(Pause(KbDuration));
            //direction = (transform.position - origin.position).normalized;
            //rb.linearVelocity = direction * kbForce;


        }
    }

    private IEnumerator Pause(float KbDuration)
    {
        isPaused = true;
        navMesh.destination = transform.position;
       yield return new WaitForSeconds(KbDuration);

        isPaused = false;
        rb.linearVelocity = Vector2.zero;
    }
   
}
