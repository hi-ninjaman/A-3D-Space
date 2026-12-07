using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Data")]
    public static float level = 0; // current player level
    public static float points = 0; // amount of player points
    [Header("Camera Components")]
    public float crouchCameraHeight = 0.5f; // height of a person that crouches
    public float cameraTransitionSpeed = 8f; // the speed it takes for the camera to transition
    public float lookSpeed = 2f; // speed of the player look

    public float lookXLimit = 45f; // max limit of how far the player can lookin the x direction
    public float defaultHeight = 2f; // normal height of the player
    public float crouchHeight = 1f; // crouching / sliding height
    public float proneHeight = 0.5f; // proning height (not done yet)
    public float normalFOV = 90f; // how the player ususally sees
    public float zoomedFOV = 60f; // how zoomed in the playeris when they click right click
    public float zoomSpeed = 50f; // how fast it takes for the normal FOV to go to the zoomed FOV and vice versa
    public Camera playerCamera;

    [Header("Speeds")]
    public float proneSpeed = 1.5f; // how fast the player moves while proning (not done yet)
    public float crouchSpeed = 3f; // how fast the player moves while crouching / sliding
    public float walkSpeed = 6f; // how fast the player moves while walking
    public float runSpeed = 12f; // how fast the player is while running

    [Header ("GravityContents")]
    public float jumpPower = 7f; //  how high the player jumps
    public float extraJumps = 1; // amount of extra jumps
    public float gravity = 10f; // the gravity amount
    public float airSteering = 3f; // how much the player can turn in the air

    [Header("Sliding")]
    public float slideSpeed = 16f; // how fast the player slides
    public float slideFriction = 8f; // how much friction the player experiences
    public float minimumSlideSpeed = 2f; // the slowest sliding speed there is
    public float slideSteering = 5f; // how much the player can steer their character while sliding

    [Header("Slope Movement")]
    public float slopeAcceleration = 12f; // how fast the player's speed accelerates while on a slope
    public float maxSlopeSpeed = 24f; // the cutoff of the slope speed
    public Vector3 slopeMomentum; // slope momentum


    private float defaultCameraHeight; // the height that the camera is at usually
    private bool isSliding = false; // to determine if the player is sliding
    private float currentSlideSpeed; // how fast the player is currently sliding
    private Vector3 airMomentum; // how fast the player is moving in the air
    private Vector3 slideDirection; // direction of the player's slide
    private Vector3 moveDirection = Vector3.zero; // which direction the player is moving in
    private float rotationX = 0; // how rotated the player is
    private CharacterController characterController; // character controller, dont know what much else to say :/

    private bool canMove = true; // can the player move?
    private bool wasGrounded; // were they grounded recently? 

    void Start()
    {
        defaultCameraHeight = playerCamera.transform.localPosition.y;
        characterController = GetComponent<CharacterController>(); // connect the character controller
        Cursor.lockState = CursorLockMode.Locked; // locks the cursor
        Cursor.visible = true; // makes the cursor invisible
    }


    void Update()
    {
        // defining all of the things that we will need to know

        Vector3 foward = transform.TransformDirection(Vector3.forward); // defining the foward direction easier
        Vector3 right = transform.TransformDirection(Vector3.right); // defining the right direction easier

        bool isRunning = Input.GetKey(KeyCode.LeftShift); // If holding down shift, make true, else, false
        bool isCrouching = Input.GetKey(KeyCode.C); // if holding down C, make true. Else, false.

        float horizontal = Input.GetAxis("Horizontal"); // getting the horizontal axis easier 
        float vertical = Input.GetAxis("Vertical"); // getting the vertical axis easier
        
        float currentSpeed = isCrouching ? crouchSpeed : isRunning ? runSpeed : walkSpeed; //
        float movementDirectionY = moveDirection.y; // the direction of movement (y only)

        Vector3 inputDirection = (foward * vertical) + (right * horizontal); // thing that determines foward direction
        inputDirection = Vector3.ClampMagnitude(inputDirection, 1f); // fetches the input direction

        float targetFOV;

        if (Input.GetMouseButton(1))
        {
            targetFOV = zoomedFOV; // if right click is pressed, set the target FOV to the zoomed FOV.
        }
        else
        {
            targetFOV = normalFOV; // when it's not clicked, set the target FOV to normal FOV
        }

        playerCamera.fieldOfView = Mathf.MoveTowards(playerCamera.fieldOfView, targetFOV, zoomSpeed * Time.deltaTime); // smoothly zooms in and out

        // if the key C is pressed, the player is running, the player is NOT sliding, and the player can move, run this code
        if (Input.GetKeyDown(KeyCode.C) && isRunning && !isSliding && canMove)// if holding c and running and not sliding and able to move,
        {
            isSliding = true; // makes the player start sliding
            currentSlideSpeed = slideSpeed; // set the current slide speed to slide speed (aka like turns it on)
            slideDirection = inputDirection.magnitude > 0.1f ? inputDirection.normalized : foward; // detects the sliding direction

            // recognize that after this is called, it cant happen again due to "!isSliding".
        }

        // if sliding and not crouching
        if (isSliding && !isCrouching)
        {
            isSliding = false; // stop the player from sliding
        }
        Vector3 horizontalMovement = Vector3.zero;

        // if the player is sliding, run this code
        if (isSliding)
        {
            // sets the slide to speed to currentSlideSpeed first, then subtracts by slideFriction every time. Stops at 
            currentSlideSpeed = Mathf.MoveTowards(currentSlideSpeed, 0f, slideFriction * Time.deltaTime);

            Vector3 targetDirection = transform.forward;

            slideDirection = Vector3.Slerp(slideDirection, targetDirection, slideSteering * Time.deltaTime).normalized;
            horizontalMovement = slideDirection * currentSlideSpeed; // multiply the sliding direction with the sliding speed for the horizontal movement

            // if your slide speed is less than the minimum set speed, set it equal to the minimum slide speed 
            if (currentSlideSpeed <= minimumSlideSpeed)
            {
                currentSlideSpeed = minimumSlideSpeed;
            }
        }
        else // (aka if the player is NOT sliding)
        {
            horizontalMovement = canMove ? inputDirection * currentSpeed : Vector3.zero;
        }

        if (characterController.isGrounded)
        {
            RaycastHit hit;

            if (Physics.Raycast(transform.position, Vector3.down, out hit, defaultHeight / 2f + 0.8f))
            {
                Vector3 slopeDirection = Vector3.ProjectOnPlane(Vector3.down, hit.normal).normalized;

                if (hit.normal.y < .99f)
                {
                    slopeMomentum += slopeDirection * slopeAcceleration * Time.deltaTime;
                }
                else
                {
                    slopeMomentum = Vector3.MoveTowards(slopeMomentum, Vector3.zero, slopeAcceleration * Time.deltaTime);
                }
            }
            else
            {
                slopeMomentum = Vector3.MoveTowards(slopeMomentum, Vector3.zero, slopeAcceleration * Time.deltaTime);
            }

            horizontalMovement += new Vector3(slopeMomentum.x, 0, slopeMomentum.z);
            horizontalMovement = Vector3.ClampMagnitude(horizontalMovement, maxSlopeSpeed);
        }
        else
        {
            slopeMomentum = Vector3.MoveTowards(slopeMomentum, Vector3.zero, slopeAcceleration * Time.deltaTime);
        }
        // if the player is on the floor, and the jump button is pressed, run this function
        if (Input.GetButtonDown("Jump") && canMove && characterController.isGrounded)
        {
            moveDirection.y = jumpPower; // make the palyer jump

        }
        else
        {
            moveDirection.y = movementDirectionY;
        }

        if (!characterController.isGrounded) // this calculates gravity
        {
            moveDirection.y -= gravity * Time.deltaTime;
        }

        
        if(Input.GetButtonDown("Jump") && canMove && !characterController.isGrounded && extraJumps > 0)
        {
            moveDirection.y = jumpPower;
            extraJumps--;
        }

        if (isSliding || (isCrouching && canMove))
        {
            characterController.height = crouchHeight; // set the 
        }
        else
        {
            characterController.height = defaultHeight;
        }

        float targetCameraHeight = (isSliding || isCrouching) ? crouchCameraHeight : defaultCameraHeight;
        Vector3 cameraPosition = playerCamera.transform.localPosition; //  sets the camera position to the player camera

        cameraPosition.y = targetCameraHeight;

        playerCamera.transform.localPosition = cameraPosition;
        
        
        if (characterController.isGrounded || Physics.Raycast(transform.position, Vector3.down, characterController.height / 2f + .8f))
        {
            moveDirection.x = horizontalMovement.x;
            moveDirection.z = horizontalMovement.z;

            airMomentum = horizontalMovement;
        }
        else
        {
            Vector3 targetDirection = transform.forward;

            airMomentum = Vector3.Slerp(airMomentum.normalized, targetDirection, airSteering * Time.deltaTime) * airMomentum.magnitude;

            moveDirection.x = airMomentum.x;
            moveDirection.z = airMomentum.z;
        }

        characterController.Move(moveDirection * Time.deltaTime);

        if (characterController.isGrounded && !wasGrounded)
        {
            extraJumps = 1; // set extra jumps to 1
        }

        wasGrounded = characterController.isGrounded;
        if (canMove)
        {
            rotationX += -Input.GetAxis("Mouse Y") * lookSpeed;
            rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);
            playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
            transform.rotation *= Quaternion.Euler(0, Input.GetAxis("Mouse X") * lookSpeed, 0);
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // reload the whole scene (gets active one and sets it to the current one the player is in)
        }
    }
}
