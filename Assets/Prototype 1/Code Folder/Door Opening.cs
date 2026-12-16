using System.Collections;
using System.Collections.Generic;
using NavMeshPlus.Components;
using Pathfinding;
using Unity.VisualScripting;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.UIElements;

public class DoorOpening : MonoBehaviour
{

    public bool valid;
    public RaycastHit2D hitInfo;
    public Vector3 hitPoint;
    public Vector3 hitNormal;
    public bool isLeft;
    public float timeValid = 3;
    public LayerMask Mask;
    public bool isDestroyed;
    [SerializeField] public NavMeshSurface surface2D;
 float timer = 1;
    public MGameManager gameManager;
    public GameObject door;
    public Particlecode ps;
   public float objectiveDoors = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
     
        valid = false;
        isLeft = false;
        surface2D.BuildNavMeshAsync();
        isDestroyed = false;
    }

    // Update is called once per frame
    void Update()
    {

        timer -= Time.deltaTime;
  
            surface2D.BuildNavMesh();

        #region Door Opening Raycast code

        if (timeValid > 0)
        {
            timeValid -= Time.deltaTime;
        }
        else
        {
            timeValid = 0;
        }

        if (Keyboard.current.aKey.isPressed)
        {
            isLeft = true;
        }
        else if (Keyboard.current.dKey.isPressed)
        {
            isLeft = false;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame && isLeft)
        {
            hitInfo = Physics2D.Raycast(transform.position, Vector2.left, 2f, Mask);
            Debug.DrawRay(transform.position, Vector2.left * 2f, Color.purple, 4f);
            timeValid = .5f;
        }
        else if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            hitInfo = Physics2D.Raycast(transform.position, Vector2.right, 2f, Mask);
            Debug.DrawRay(transform.position, Vector2.right * 2f, Color.purple, 4f);
            timeValid = .5f;
        }
        #endregion

        #region After Raycast hits door code
        if (hitInfo && timeValid > 0)
        {
            if (hitInfo.collider.gameObject.CompareTag("Door"))
            {
                Destroy(hitInfo.collider.gameObject);
                //hitInfo.collider.gameObject.SetActive(false);
                Debug.DrawRay(hitInfo.point, hitInfo.normal, Color.cyan, .5f);
            }
            if (hitInfo.collider.gameObject.name == "Objective Door")
            {
                objectiveDoors += 1;
            }
        }
        #endregion
        
        if(objectiveDoors == 2)
        {
            gameManager.objectiveFloodGates = true;
        }

        hitPoint = hitInfo.point;
            hitNormal = hitInfo.normal;
        }


}   

