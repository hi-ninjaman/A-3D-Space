using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class OverlayManager : MonoBehaviour
{
    public TMP_Text levelText;
    public TMP_Text pointText;

    void Start()
    {
        levelText.text = Teleporter.level.ToString("0000");
    }
    void Update()
    {
        pointText.text = PlayerMovement.points.ToString("0000");
    }
}
