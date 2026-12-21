using UnityEngine;
using UnityEngine.SceneManagement;

public class Chaser : MonoBehaviour
{
    public GameObject Follower;
    public Transform player;
    public Transform senseSpot;
    public float speed = 5f;
    public float grabRadius;
    public float checkRadius;
    public LayerMask playerLayer;

    public bool isActivated;

    void Update()
    {
        Collider[] sensed = Physics.OverlapSphere(senseSpot.transform.position, checkRadius, playerLayer); // from the chaser, look [checkRadius] units in every direction, scanning for things in the player layer.
        
        Collider[] attacked = Physics.OverlapSphere(senseSpot.transform.position, grabRadius, playerLayer); //from the chaser, look [grabRadius] units in every direction, scanning for things in the player layer.

        if (sensed.Length > 0 && !isActivated) // if within the sensing range, activate the chase
        {
            isActivated = true; 
        }

        if (attacked.Length > 0) // if within kill range, reset the level
        {
            PlayerMovement.points -= 25;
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

        if (isActivated)
        {
            transform.position = Vector3.MoveTowards(transform.position, player.position, speed * Time.deltaTime); // move towards the player at a specified speed
        }
    }

}
