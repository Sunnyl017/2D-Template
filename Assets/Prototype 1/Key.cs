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
            
            gm.objective = true;
            Destroy(this.gameObject);
        }
    }
}
