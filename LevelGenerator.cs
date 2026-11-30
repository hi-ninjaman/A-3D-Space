using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [SerializeField] private GameObject[] roomPrefabs; // list of room prefabs
    [SerializeField] private Transform startPoint; // starting level point

    
    // variables
    private float count = 0; // current room amount (a tracking variable)
    public float rooms; // desired room count
    public GameObject EXITROOM; // the final room
    public bool active = false; // if we start generating rooms or not
    private Transform recentPoint; // tracking variable that says where the most recent exit point is

    void Start()
    {
        Debug.Log("Starting generation..."); // debug statement
        GenerateFirstRoom(); // generate the first room in the sequence
    }

    void Update()
    {
        if (count <= rooms && active) // if the count is smaller or equal to the currnet amount of rooms, and room generation is activated
        {
        GenerateRooms(); // generate 1 room
        count += 1; // add 1 to the count
        }

        if (count >= rooms && active)
        {
            GenerateLastRoom(); // generate the final room
            active = false;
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
}
