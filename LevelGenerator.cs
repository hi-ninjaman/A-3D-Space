using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;
public class LevelGenerator : MonoBehaviour
{
    [SerializeField] private GameObject[] roomPrefabs; // list of room prefabs
    [SerializeField] private Transform startPoint; // starting level point
    [SerializeField] private GameObject[] specialRoomPrefabs; // list of special room prefabs
    
    // variables
    private float count = 0; // current room amount (a tracking variable)
    public float rooms; // desired room count
    public GameObject EXITROOM; // the final room
    public bool active = false; // if we start generating rooms or not
    public bool testing;
    private Transform recentPoint; // tracking variable that says where the most recent exit point is

    public float timer = 0f;
    public float timePerLevel;
    public float initialTime;
    public bool timerEnabled = false;
    public bool isActivated;
    public TMP_Text timerText;
    public GameObject TIMER;

    
    private float specialRoom1val = 1; // a tracking variable that determines if the active will be true
    public float specialRoom1number; // which room it should show up in
    public bool specialRoom1active = false;
    void Start()
    {
        if (!testing)
        {
            rooms = Teleporter.level;
            Debug.Log(Teleporter.level);
        }
        GenerateFirstRoom(); // generate the first room in the sequence
        timerEnabled = true;
        timer += initialTime;
        timer += (timePerLevel + (PauseMenu.moreTime * 3)) * rooms;
        specialRoom1val = rooms % 5;

        if (specialRoom1val == 0)
        {
            specialRoom1active = true;
        }
    }

    void Update()
    {
        if (specialRoom1active && count != 0 && count % specialRoom1number == 0)
        {
            GenerateSpecialRoom1();
            count += 1;
        }

        if (count <= rooms && active) // if the count is smaller or equal to the currnet amount of rooms, and room generation is activated
        {
        GenerateRooms(); // generate 1 room
        count += 1; // add 1 to the count
        }

        if (count >= rooms && active)
        {
            GenerateLastRoom(); // generate the final room
            active = false; // disable room generation (stops room gen)
        }   

        if (timerEnabled)
        {
            
            TIMER.SetActive(true); // show the timer
            timer -= Time.deltaTime; // subtract a lil every heartbeat/frame
            timer = Mathf.Max(timer, 0f); // sets the max/min of the timer to zero (i believe)

            int minutes = Mathf.FloorToInt(timer / 60); // calculates the minutes
            int seconds = Mathf.CeilToInt(timer % 60); // calculatesthe seconds
            timerText.text = "[" + minutes.ToString("00") + ":" + seconds.ToString("00") + "]";
            if (timer <= 0)
            {
                PlayerMovement.points -= 10;
                if (PlayerMovement.points <= 0) // if the player has no points, 
                {
                    Debug.Log("kill");
                    Application.Quit(); // quit the application (so mean lol)
                }
                else
                {
                    Debug.Log("reset");
                    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // reload the whole scene (gets active one and sets it to the current one the player is in)
                }
            }
        }
    }

    private GameObject PickRandomRoom()
    {
        if (roomPrefabs == null || roomPrefabs.Length == 0) // if there is no prefabs inside of the prefab folder
        {
            Debug.LogError("add at least 1 room dud");
            return null;
        }

        int index = Random.Range(0, roomPrefabs.Length); // select random room
        return roomPrefabs[index]; // set prefabs to index
    }
    private GameObject PickRandomSpecialRoom()
    {
        if (specialRoomPrefabs == null || specialRoomPrefabs.Length == 0) // if there is no prefabs inside of the prefab folder
        {
            Debug.LogError("add at least 1 room dud");
            return null;
        }

        int index = Random.Range(0, specialRoomPrefabs.Length); // select random room
        return specialRoomPrefabs[index]; // set prefabs to index
    }
    public void GenerateFirstRoom()
    {
        GameObject prefab = PickRandomRoom(); // run the function that randomly selects a room
        
        if (prefab == null) return;

        GameObject room = Instantiate(prefab); // set room to the randomly chosen room type

        Transform entry = room.transform.Find("Entry"); // set entry to the empty with the name "Entry" within the part

        Transform exit = room.transform.Find("Exit"); // set exit to the empty with the name "Exit" within the part

        if (entry == null) //  if there is no entry
        {
            Debug.LogError("The room needs an entry point bozo"); // debug.log
            Destroy(room); // destroy that room
            return;
        }

        // [V]---| positioning of the room |---[V]

        Quaternion rotationOffset = startPoint.rotation * Quaternion.Inverse(entry.rotation); 

        room.transform.rotation = rotationOffset * room.transform.rotation; 

        room.transform.position += startPoint.position - entry.position;

        // [^]---| end of room positioning |---[^]

        recentPoint = exit; // set the starting point of the first thing

        active = true; // set active to true, which starts making new rooms
    }
    public void GenerateRooms()
    {
        GameObject prefab = PickRandomRoom(); // sets prefab to the randomly genetrated room
        
        if (prefab == null) return;

        GameObject room = Instantiate(prefab);

        Transform entry = room.transform.Find("Entry");

        Transform exit = room.transform.Find("Exit");

        if (entry == null)
        {
            Debug.LogError("The room needs an entry point bozo");
            Destroy(room);
            return;
        }

        Quaternion rotationOffset = recentPoint.rotation * Quaternion.Inverse(entry.rotation);

        room.transform.rotation = rotationOffset * room.transform.rotation;

        room.transform.position += recentPoint.position - entry.position;

        recentPoint = exit;
    }

    public void GenerateLastRoom()
    {
        GameObject prefab = EXITROOM;

        GameObject room = Instantiate(prefab);

        Transform entry = room.transform.Find("Entry");

        Transform exit = room.transform.Find("Exit");

        if (entry == null)
        {
            Debug.LogError("The room needs an entry point bozo");
            Destroy(room);
            return;
        }

        Quaternion rotationOffset = recentPoint.rotation * Quaternion.Inverse(entry.rotation);

        room.transform.rotation = rotationOffset * room.transform.rotation;

        room.transform.position += recentPoint.position - entry.position;

        recentPoint = exit;
    }

     public void GenerateSpecialRoom1()
    {
        GameObject prefab = PickRandomSpecialRoom(); // run the function that randomly selects a room
        
        if (prefab == null) return;

        GameObject room = Instantiate(prefab); // set room to the randomly chosen room type

        Transform entry = room.transform.Find("Entry"); // set entry to the empty with the name "Entry" within the part

        Transform exit = room.transform.Find("Exit"); // set exit to the empty with the name "Exit" within the part

        if (entry == null) //  if there is no entry
        {
            Debug.LogError("The room needs an entry point bozo"); // debug.log
            Destroy(room); // destroy that room
            return;
        }

        // [V]---| positioning of the room |---[V]

        Quaternion rotationOffset = recentPoint.rotation * Quaternion.Inverse(entry.rotation); 

        room.transform.rotation = rotationOffset * room.transform.rotation; 

        room.transform.position += recentPoint.position - entry.position;

        // [^]---| end of room positioning |---[^]

        recentPoint = exit; // set the starting point of the first thing
    }
}
