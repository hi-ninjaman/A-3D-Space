using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class Teleporter : MonoBehaviour
{   
    public GameObject PORTAL;

    public LevelGenerator levelgenerator;

    public static float level = 0;

    public bool levelAdder;

    public bool pointAdder;

    public float portalRadius;

    public LayerMask playerLayer;

    public string Scene;

    void Update()
    {
        Collider[] sensed = Physics.OverlapSphere(PORTAL.transform.position, portalRadius, playerLayer); // detects the player on its layer

        if (sensed.Length > 0)
        {
            if (levelAdder)
            {
                level += 1; // add 1 level

            }

            if (pointAdder)
            {
                float earnedPoints = levelgenerator.timer / 2; // make a new float and set it to half the value of the current timer
                PlayerMovement.points += earnedPoints * PlayerMovement.pointMultiplier; // take the new float we just created, multiply it by the points multiplier, and add that to points (aka gives a time bonus for finishing fast)
            }
            
            SceneManager.LoadScene(Scene);

        }
    }

}
