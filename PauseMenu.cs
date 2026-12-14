using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour
{
    public GameObject PauseContainer;

    public GameObject RPlayer;

    public PlayerMovement player;

    public LevelGenerator level;

    public InputActionReference pauseAction;

    private bool isPaused;

    // these basically allow upgrades to save from scene to scene, without making the things these upgrades affect become statics and become ruined in a way.
    private static float extraJumps = 0;

    private static float moreSpeed = 0;

    private static float morePoints = 0;

    public static float moreTime = 0;

    private static float moreRooms = 0;

    private static float moreControl = 0;

    private static float moreZoom = 0;


    void Start()
    {

        // these apply the upgrades to the player when the game starts.

        // extraJumps
        player.extraJumps += 1 * extraJumps;
        player.extraJumpStored += 1 * extraJumps;

        // moreSpeed
        player.slideSpeed += 1 * moreSpeed;
        player.slopeAcceleration += 2 * moreSpeed;
        player.maxSlopeSpeed += 4 * moreSpeed;
        player.runSpeed += 1 * moreSpeed;

        // morePoints
        PlayerMovement.pointMultiplier += .5f * morePoints;

        // moreTime
        // (dealt with inside of LevelGenerator)

        // lessRooms
        level.rooms -= 2 * moreRooms;

        // more control
        player.airSteering -= 2 * moreControl;
        player.slideSteering -= 2 * moreControl;

        // more zoom
        player.zoomedFOV -= 5 * moreZoom;
    }
    
    void OnEnable()
    {
        pauseAction.action.performed += OnPause;
        pauseAction.action.Enable();
    }

    void OnDisable()
    {
        pauseAction.action.performed -= OnPause;
    }

    void OnPause(InputAction.CallbackContext context)
    {
        if (isPaused)
            ResumeButton();
        else
            Pause();
    }  

    public void Quit()
    {
        Application.Quit();
    }

    public void Restart(string scenename)
    {
       SceneManager.LoadScene(scenename);
       Time.timeScale = 1f;
    }

    void Pause()
    {
        isPaused = true;
        PauseContainer.SetActive(true);
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None; 
        Cursor.visible = true;
    }

    public void ResumeButton()
    {
        isPaused = false;
        PauseContainer.SetActive(false);
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = true;
    }
    public void MainMenuButton(string scenename)
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(scenename);
    }


    // ----------------------------------------------------------------------- EXTRA JUMP
    public void ExtraJumpPurchase()
    {
        if (player == null) // if player doesn't exist, reject
        {
            Debug.LogError("Player reference is kinda gone gng");
            return;
        }

        if (PlayerMovement.points >= 400) // checking if the player has at least 400 points
        {
            Debug.Log("bought!");
            PlayerMovement.points -= 400; // remove 400 points from the players inventory
            extraJumps += 1;// adds the tracking variable for the upgrade
            player.extraJumps += 1;
            player.extraJumpStored += 1;
        }
    }

    public void ExtraJumpSell()
    {
        if (player == null) // if player doesn't exist, reject
        {
            Debug.LogError("Player reference is kinda gone gng");
            return;
        }
        if (player.extraJumpStored <= 0 || player.extraJumps <= 0)
        {
            Debug.Log("sold!");
            PlayerMovement.points += 400;
            extraJumps -= 1;// removes the tracking variable for the upgrade
            player.extraJumps -= 1;
            player.extraJumpStored -= 1;
        }
        
    }

    // ----------------------------------------------------------------------- MORE SPEED
    public void MoreSpeedPurchase()
    {
        if (player == null) // if player doesn't exist, reject
        {
            Debug.LogError("Player reference is kinda gone gng");
            return;
        }

        if (PlayerMovement.points >= 100)// checking if the player has at least 100 points
        {
            Debug.Log("bought!");
            PlayerMovement.points -= 100; // remove 100 points from the players inventory
            moreSpeed += 1;// adds the tracking variable for the upgrade
            player.slideSpeed += 1;
            player.slopeAcceleration += 2;
            player.maxSlopeSpeed += 4;
            player.runSpeed += 1;
        }
    }

    public void MoreSpeedSell()
    {
        if (player == null) // if player doesn't exist, reject
        {
            Debug.LogError("Player reference is kinda gone gng");
            return;
        }
        Debug.Log("sold!");
        PlayerMovement.points += 100;
        moreSpeed -= 1;// removes the tracking variable for the upgrade
        player.slideSpeed -= 1;
        player.slopeAcceleration -= 2;
        player.maxSlopeSpeed -= 4;
        player.runSpeed -= 1;
    }

    //  ----------------------------------------------------------------------- MORE POINT GAIN
    public void PointGainPurchase()
    {
        if (player == null) // if player doesn't exist, reject
        {
            Debug.LogError("Player reference is kinda gone gng");
            return;
        }

        if (PlayerMovement.points >= 150) // checking if the player has at least 150 points
        {
            Debug.Log("bought!");
            morePoints += 1;// adds the tracking variable for the upgrade
            PlayerMovement.points -= 150; // remove 150 points from the players inventory
            PlayerMovement.pointMultiplier += .5f;
        }
    }

    public void PointGainSell()
    {
        if (player == null) // if player doesn't exist, reject
        {
            Debug.LogError("Player reference is kinda gone gng");
            return;
        }
        Debug.Log("sold!");
        morePoints -= 1;// removes the tracking variable for the upgrade
        PlayerMovement.points += 150;
        PlayerMovement.pointMultiplier -= 1/2;
    }

    // ----------------------------------------------------------------------- MORE TIME PURCHASE 
    public void MoreTimePurchase()
    {
        if (player == null) // if player doesn't exist, reject
        {
            Debug.LogError("Player reference is kinda gone gng");
            return;
        }

        if (PlayerMovement.points >= 200) // checking if the player has at least 200 points
        {
            Debug.Log("bought!");
            PlayerMovement.points -= 200; // remove 200 points from the players inventory
            moreTime += 1;// adds the tracking variable for the upgrade
            level.timePerLevel += 3;
        }
    }

    public void MoreTimeSell()
    {
        if (player == null) // if player doesn't exist, reject
        {
            Debug.LogError("Player reference is kinda gone gng");
            return;
        }
        Debug.Log("sold!");
        moreTime -= 1;// removes the tracking variable for the upgrade
        PlayerMovement.points += 200;
        level.timePerLevel -= 3;
    }

    // ----------------------------------------------------------------------- LESS ROOMS PURCHASE
    public void LessRoomsPurchase()
    {
        if (player == null) // if player doesn't exist, reject
        {
            Debug.LogError("Player reference is kinda gone gng");
            return;
        }

        if (PlayerMovement.points >= 75) // checking if the player has at least 75 points
        {
            Debug.Log("bought!");
            PlayerMovement.points -= 75; // remove 75 points from the players inventory
            moreRooms += 1;// adds the tracking variable for the upgrade
            level.rooms -= 2; // subtract 2 rooms from the desired count
        }
    }

    public void LessRoomSell()
    {
        if (player == null) // if player doesn't exist, reject
        {
            Debug.LogError("Player reference is kinda gone gng");
            return;
        }
        Debug.Log("sold!");
        moreRooms -= 1;// removes the tracking variable for the upgrade
        PlayerMovement.points += 75;
        level.rooms += 2; // add 2 rooms to the desired count
    }

    // ----------------------------------------------------------------------- BETTER AIR CONTROL 
    public void BetterAirControlPurchase()
    {
        if (player == null) // if player doesn't exist, reject
        {
            Debug.LogError("Player reference is kinda gone gng");
            return;
        }

        if (PlayerMovement.points >= 125) // checking if the player has at least 125 points
        {
            Debug.Log("bought!");
            PlayerMovement.points -= 125; // remove 125 points from the players inventory
            moreControl += 1;
            player.airSteering += 2;
            player.slideSteering += 2;
        }
    }

    public void BetterAirControlSell()
    {
        if (player == null) // if player doesn't exist, reject
        {
            Debug.LogError("Player reference is kinda gone gng");
            return;
        }
        Debug.Log("sold!");
        moreControl -= 1;// removes the tracking variable for the upgrade
        PlayerMovement.points += 125;
        player.airSteering -= 2;
        player.slideSteering -= 2;
    }

    // ----------------------------------------------------------------------- BETTER ZOOM 
    public void BetterZoomPurchase()
    {
        if (player == null) // if player doesn't exist, reject
        {
            Debug.LogError("Player reference is kinda gone gng");
            return;
        }

        if (PlayerMovement.points >= 50) // checking if the player has at least 50 points
        {
            Debug.Log("bought!");
            PlayerMovement.points -= 50; // remove 50 points from the players inventory
            moreZoom += 1;
            player.zoomedFOV -= 5;// subtract 5 from the player's secondary FOV (zoom in)
        }
    }

    public void BetterZoomSell()
    {
        if (player == null) // if player doesn't exist, reject
        {
            Debug.LogError("Player reference is kinda gone gng");
            return;
        }
        if (player.zoomedFOV <= 90)
        {
        Debug.Log("sold!");
        moreZoom -= 1; // removes the tracking variable for the upgrade
        PlayerMovement.points += 5; // gives the player 5 points
        player.zoomedFOV += 5; // add 5 to the player's secondary FOV (zoom out)
        }
    }
}