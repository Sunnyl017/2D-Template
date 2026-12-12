using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class EnemyController : MonoBehaviour
{
    public GameObject gameObject;
    public MPlayerController mPC;
    Rigidbody2D rb;
    NavMeshAgent navMesh;
    float force;
    public bool isPlayerIn2ndRoom;
    [SerializeField] GameObject EnemySpawn;
   public new Vector3 pos;
    public new Vector3 direction;
    public float kbForce;
  
    public float KbDuration;
    public bool isPaused = false;
    public Transform origin;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isPlayerIn2ndRoom = false;
        rb = GetComponent<Rigidbody2D>();
        navMesh = GetComponent<NavMeshAgent>();
        navMesh.updateRotation = false;
        navMesh.updateUpAxis = false;

    }

    // Update is called once per frame
   

    void Update()
    {
        if (isPlayerIn2ndRoom == false && isPaused == false)
        {
            navMesh.destination = gameObject.transform.position;
        }
        if (isPlayerIn2ndRoom == true)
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

            pos = gameObject.transform.position;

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

        yield return new WaitForSeconds(KbDuration);

        isPaused = false;
        rb.linearVelocity = Vector2.zero;
    }

}
