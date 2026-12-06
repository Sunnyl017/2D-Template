using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    public GameObject gameObject;
    public MPlayerController mPC;
    Rigidbody2D rb;
    NavMeshAgent navMesh;
    float force;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
        rb = GetComponent<Rigidbody2D>();
        navMesh = GetComponent<NavMeshAgent>();
        navMesh.updateRotation = false;
        navMesh.updateUpAxis = false;
    }

    // Update is called once per frame
    public void Awake()
    {
        
    }
    void Update()
    {
        navMesh.destination = gameObject.transform.position;
    }

    public void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.gameObject.CompareTag("Player"))
        {
            mPC.playerHealth -= 1;
            rb.AddForce(new Vector2(force * 2, force * 2));
        }
    }
}
