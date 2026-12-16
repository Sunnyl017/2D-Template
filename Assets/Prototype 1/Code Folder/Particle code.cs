using Mono.Cecil.Cil;
using UnityEngine;

public class Particlecode : MonoBehaviour
{
    public ParticleSystem ps;
    public MGameManager gameManager;
    public DoorOpening doorOpeningScript;
    public GameObject assignedDoor;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
 
    }

    // Update is called once per frame
    void Update()
    {

        if (assignedDoor == null)
        {
            Debug.Log("ss");
            Particles();
        }
    }

    public void Particles()
    {
        {
            Debug.Log("Playing");
                ps.Play();
        }
    }
}
