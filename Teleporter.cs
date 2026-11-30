using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class Teleporter : MonoBehaviour
{   
    public GameObject PORTAL;

    public static float level = 0;
    public TMP_Text levelText;

    public bool levelAdder;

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
                levelText.text = level.ToString();
            }
            
            SceneManager.LoadScene(Scene);

        }
    }

}
