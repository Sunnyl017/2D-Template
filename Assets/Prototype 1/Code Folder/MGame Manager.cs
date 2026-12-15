using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.UIElements;

using TMPro;
using NavMeshPlus.Components;
using UnityEditor.AI;
using UnityEditor.UI;
using Pathfinding;
public class MGameManager : MonoBehaviour
{
    public bool PlayerIsInSecondRoom;
    public bool objectiveK;
    public bool objectiveT;
    public static MGameManager Instance;
    public bool isMuted = false;
    public float volume = 0.5f;
    public Slider volumeSlider;
    public TextMeshProUGUI volumeText;
    public List<Scene> list;
    [SerializeField]GameObject LockedDoorRoom2;
    [SerializeField] GameObject LockedDoorTreasureRoom;
    public bool tester;
    //public List<GameObject> doors = new List<GameObject>();
    [SerializeField]private DoorOpening doorOpeningScript;
    [SerializeField]private GameObject door;
private float doorRespawnTimer = 0; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        objectiveK = false;
        objectiveT = false;
        PlayerIsInSecondRoom = false;
        
    }
    

   void Update()
    {
        DestroyDoor();
       if(PlayerIsInSecondRoom == true)
        {
            tester = true;
        }
       

        doorRespawnTimer -= Time.deltaTime;
        {
        if(doorRespawnTimer  < 0)
            {
                IsDoorActive();
                doorRespawnTimer = 0;
            }
        }
    }



    //private void Awake()
    //{
    //    if (Instance != null)
    //    {
    //        Destroy(gameObject);
    //        return;
    //    }
    //    Instance = this;
    //    volumeSlider.value = volume;

    //}

    public void ToggleMute(bool mute)
    {
        AudioListener.volume = mute ? 0 : 1;

        isMuted = mute;
    }


    public void SetVolume(float desiredVolume)
    {
        volume = desiredVolume;
        volumeText.text = $"Volume: {(desiredVolume * 100).ToString("F0")}%";
    }


    public void LoadScene(int sceneIndex)
    {
        StartCoroutine(LoadSceneAsync(sceneIndex));
    }

    private IEnumerator LoadSceneAsync(int sceneIndex)
    {
        var loadOperation = SceneManager.LoadSceneAsync(sceneIndex, LoadSceneMode.Additive);
        while (!loadOperation.isDone)
        {
            Debug.Log("LoadingScene: " + loadOperation.progress);
            yield return null;
        }
        Scene newlyLoadedScene = SceneManager.GetSceneAt(SceneManager.sceneCount - 1);
        SceneManager.SetActiveScene(newlyLoadedScene);
    }

    public void DestroyDoor()
    {
        if (objectiveT == true)
        {
            Destroy(LockedDoorTreasureRoom);
        }
        if (objectiveK == true)
        {
            Destroy(LockedDoorRoom2);
        }
    }

    public void OnTriggerEnter2D(Collider2D collider)
    {
       
        if (this.gameObject.name == "Second Room Check")
        {
            if (collider.gameObject.CompareTag("Player"))
            {
                PlayerIsInSecondRoom = true;
            }
        }
    }

    public void IsDoorActive()
    {
        if (this.gameObject.name == "Game Manager")
        {
            if (doorOpeningScript.isDestroyed == true)
            {
                doorRespawnTimer = 3;
                Debug.Log("hit");
                doorOpeningScript.isDestroyed = false;
                for (int i = 0; i < 1; i--)
                {
                    Instantiate(door, doorOpeningScript.hitInfo.point, Quaternion.identity);
                }
            }
        }
    }

}
