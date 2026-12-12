using UnityEngine;

public class Key : MonoBehaviour
{

    public MGameManager gm;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void start()
    {
        gm = GetComponent<MGameManager>();
        
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.gameObject.tag == "Player")
        {
            if (this.gameObject.tag == "Treasure")
            {
                Debug.Log("Treasure collected");
                gm.objectiveT = true;
            }
            if (this.gameObject.name == "Room 2 Key")
            {
                gm.objectiveK = true;
                Debug.Log("Key collected");
            }
            Debug.Log("Player Touched");
            Destroy(this.gameObject);
        }
    }
}
