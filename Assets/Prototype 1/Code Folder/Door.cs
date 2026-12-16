using System.Collections;
using System.Threading;
using UnityEngine;

public class Door : MonoBehaviour
{
    private bool isActive;
    public GameObject doorPrefab;
    public Transform spawnPoint;
    public float forLoopValue;
    public float respawnTimer = 2f;
    private GameObject currentInstance;
    private bool isRespawning = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //DoorRespawn();
        isRespawning = false;
    }

    // Update is called once per frame
    void Update()
    {
    if(currentInstance == null && !isRespawning)
        {
            StartCoroutine(RespawnRoutine());
        }
    }

     void DoorRespawn()
    {

        for (int i = 1; i <= forLoopValue; i++)
        {
            currentInstance = Instantiate(doorPrefab, spawnPoint.position, Quaternion.identity);
        }
    }

    IEnumerator RespawnRoutine()
    {
        isRespawning = true; 

        yield return new WaitForSeconds(respawnTimer);  
        
        DoorRespawn();
        isRespawning=false;
    }
    public void IsDoorActive()
    {

        //if (this.gameObject.name == "Door Position")
        //{
        //    if (respawnTimer == 0)
        //            {
        //                Debug.Log("Time is zero");
        //                for (int i = 0; i < forLoopValue; i++)
        //                {
        //                    doorOpeningScript.isDestroyed = false;
        //                    Instantiate(door, transform.position, Quaternion.identity);
        //                    Debug.Log("Door Spawned");
        //                    forLoopValue = 0f;
        //                }
        //            }
        //        }
        //    }
    }

    public void ObjectiveDoor()
    {
        if(gameObject.name == "Objective Door")
        {
            if(this.gameObject.activeSelf == false)
            {

            }
        }
    }
}


