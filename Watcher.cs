using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class Watcher : MonoBehaviour
{
    public GameObject Follower;
    public Transform player;
    public Transform senseSpot;

    // images
    public Image eye;
    public Sprite closedEye;
    public Sprite openingEye; // the opening eye sprite
    public Sprite openEye; // the open eye sprite
    public GameObject Probe; // holder for the chasing orb
    public float speed = 5f;
    public float grabRadius;
    public float checkRadius;
    public LayerMask playerLayer;

    private float eyeTimer;

    public bool isActivated;
    public bool checking = false;
    private bool hasChecked = false;

    void Update()
    {
        Collider[] sensed = Physics.OverlapSphere(senseSpot.transform.position, checkRadius, playerLayer); // from the chaser, look [checkRadius] units in every direction, scanning for things in the player layer.
        
        Collider[] attacked = Physics.OverlapSphere(senseSpot.transform.position, grabRadius, playerLayer); //from the chaser, look [grabRadius] units in every direction, scanning for things in the player layer.

        if (sensed.Length > 0 && !isActivated) // if within the sensing range, activate the chase
        {
            isActivated = true;
        }

        if (attacked.Length > 0 && !hasChecked) // if within kill range, reset the level
        {
            hasChecked = true; // it has been checked
            Debug.Log("check it");
            checking = true; // enable checking
            eye.sprite = closedEye; // close the eye
            eye.enabled = true; // turn on the eye
            eyeTimer = 0; // set the timer to 0
            isActivated = false; // disable activation - no need to run this part over and over again
            Follower.GetComponent<MeshRenderer>().enabled = false;
        }

        if (isActivated)
        {
            Destroy(Probe);
            transform.position = Vector3.MoveTowards(transform.position, player.position, speed * Time.deltaTime); // move towards the player at a specified speed
        }

        if (checking)
        {
            
            eyeTimer += Time.deltaTime; // add a lil every heartbeat/frame 
            if (eyeTimer < .5)
            {

                eye.sprite = closedEye; // set the eye to closed
                
            }
            else if (eyeTimer < 1f)
            {
                eye.sprite = openingEye; // start opening the eye
            }
            else
            {
                eye.sprite = openEye;
                if (Input.anyKey) // if ANY KEY is pressed when this is checked, run these lines
                {
                    PlayerMovement.points -= 35; // subtract this much points (a penalty)


                    if (PlayerMovement.points <= 0) // if the player has no points to restart the level, quit application
                    {
                        Application.Quit(); // mean way of saying you lose heh
                    }
                    else
                    {
                        SceneManager.LoadScene("Level"); // reloads the level
                    }
                }
                else
                {
                    eye.enabled = false; // disable the eye
                    Destroy(Follower);
                }
            }
        }       
    }
}
