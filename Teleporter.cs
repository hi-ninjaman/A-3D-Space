using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class Teleporter : MonoBehaviour
{   
    public GameObject PORTAL;

    public static float level = 0;

    public bool levelAdder;

    public bool pointAdder;

    public float portalRadius;

    public LayerMask playerLayer;

    public string Scene;

    void Update()
    {
        Collider[] sensed = Physics.OverlapSphere(PORTAL.transform.position, portalRadius, playerLayer);

        if (sensed.Length > 0)
        {
            if (levelAdder)
            {
                level += 1;

            }

            if (pointAdder)
            {
                PlayerMovement.points += LevelGenerator.timer;
            }
            
            SceneManager.LoadScene(Scene);

        }
    }

}
