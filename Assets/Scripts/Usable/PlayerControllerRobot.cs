using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

namespace EvolveGames
{
    [RequireComponent(typeof(CharacterController))]
    public class PlayerControllerRobot : MonoBehaviour
    {
        //------------------------------------------------------------------
        [SerializeField] private AudioSource stepSound;
        [SerializeField] private float stepPauseSeconds;
        private bool canPlaying;

        [SerializeField] private AudioSource breathingRun;
        [SerializeField] private AudioSource lastBreath;
        private bool canPlayBreath;
        private bool canCheck;

        public UnityEngine.UI.Image bar;
        private float breath;
        private bool canRunning;
        public static bool isRunningHelpValue;

        private bool isOverdriving;
        private bool isJumping;
        [SerializeField] private GameObject cdBar;
        [SerializeField] private AudioSource overdriveSound;
        public static bool overdriveSoundIsPlaying;
        private bool canAudioOverdriveIsPlaying;
        public static bool robotSpeedNull;
        [SerializeField] private GameObject damageCollider;

        private float a = 0;
        private float b = 0;
        private float c = 0;

        //------------------------------------------------------------------

        [Header("PlayerController")]
        [SerializeField] public Transform Camera;
        [SerializeField] public ItemChange Items;
        [SerializeField, Range(1, 10)] float walkingSpeed = 1.0f;
        [Range(0.1f, 5)] public float CroughSpeed = 1.0f;
        [SerializeField, Range(2, 20)] float RuningSpeed = 2.0f;
        [SerializeField, Range(0, 20)] float jumpSpeed = 6.0f;
        [SerializeField, Range(0.5f, 10)] float lookSpeed = 2.0f;
        [SerializeField, Range(10, 120)] float lookXLimit = 80.0f;
        [Space(20)]
        [Header("Advance")]
        [SerializeField] float RunningFOV = 65.0f;
        [SerializeField] float SpeedToFOV = 4.0f;
        [SerializeField] float CroughHeight = 1.0f;
        [SerializeField] float gravity = 20.0f;
        [SerializeField] float timeToRunning = 2.0f;
        [HideInInspector] public bool canMove = true;
        [HideInInspector] public bool CanRunning = true;

        [Space(20)]
        [Header("Climbing")]
        [SerializeField] bool CanClimbing = true;
        [SerializeField, Range(1, 25)] float Speed = 2f;
        bool isClimbing = false;

        [Space(20)]
        [Header("HandsHide")]
        [SerializeField] bool CanHideDistanceWall = true;
        [SerializeField, Range(0.1f, 5)] float HideDistance = 1.5f;
        [SerializeField] int LayerMaskInt = 1;

        [Space(20)]
        [Header("Input")]
        [SerializeField] KeyCode CroughKey = KeyCode.LeftControl;


        [HideInInspector] public CharacterController characterController;
        [HideInInspector] public Vector3 moveDirection = Vector3.zero;
        bool isCrough = false;
        float InstallCroughHeight;
        float rotationX = 0;
        [HideInInspector] public bool isRunning = false;
        Vector3 InstallCameraMovement;
        float InstallFOV;
        Camera cam;
        [HideInInspector] public bool Moving;
        [HideInInspector] public float vertical;
        [HideInInspector] public float horizontal;
        [HideInInspector] public float Lookvertical;
        [HideInInspector] public float Lookhorizontal;
        float RunningValue;
        float installGravity;
        bool WallDistance;
        [HideInInspector] public float WalkingValue;
        void Start()
        {
            //------------------------------------------------------------------
            canPlaying = true;
            stepPauseSeconds = 0.7f;

            canPlayBreath = true;
            canCheck = false;

            bar.fillAmount = 0.5f;
            breath = 100;
            canRunning = true;
            isRunningHelpValue = false;

            isOverdriving = false;
            isJumping = false;
            cdBar.SetActive(true);
            canAudioOverdriveIsPlaying = false;
            robotSpeedNull = false;
            damageCollider.SetActive(false);

            //------------------------------------------------------------------

            characterController = GetComponent<CharacterController>();
            if (Items == null && GetComponent<ItemChange>()) Items = GetComponent<ItemChange>();
            cam = GetComponentInChildren<Camera>();
            UnityEngine.Cursor.lockState = CursorLockMode.Locked;
            UnityEngine.Cursor.visible = false;
            InstallCroughHeight = characterController.height;
            InstallCameraMovement = Camera.localPosition;
            InstallFOV = cam.fieldOfView;
            RunningValue = RuningSpeed;
            installGravity = gravity;
            WalkingValue = walkingSpeed;
            overdriveSoundIsPlaying = false;
        }

        void Update()
        {
            RaycastHit CroughCheck;
            RaycastHit ObjectCheck;

            if (robotSpeedNull)
            {
                overdriveSoundIsPlaying = true;
            }
            else
            {
                overdriveSoundIsPlaying = false;
            }

            if (characterController.isGrounded && canAudioOverdriveIsPlaying)
            {
                overdriveSound.Play();
                canAudioOverdriveIsPlaying = false;
                robotSpeedNull = true;
                damageCollider.SetActive(true);
                StartCoroutine(TimeToNormalSpeed());
            }

            if (robotSpeedNull)
            {
                if (MainNightVision.batteryVision < 100)
                {
                    MainNightVision.batteryVision += Time.deltaTime * 4f;
                }
                a += Time.deltaTime * 8;
                b += Time.deltaTime * 8;
                c += Time.deltaTime * 8;
                damageCollider.transform.localScale = new Vector3(a, b, c);
            }

            if (characterController.isGrounded)
            {
                isJumping = false;
            }

            if (characterController.isGrounded && Abilities.cdIsReady)
            {
                isOverdriving = false;
            }

            if (!characterController.isGrounded && !isClimbing)
            {
                if (isJumping && Input.GetKeyDown(KeyCode.Space))
                {
                    isOverdriving = true;
                    canAudioOverdriveIsPlaying = true;
                }

                if (isOverdriving && isJumping)
                {
                    moveDirection.y -= gravity * Time.deltaTime * 16;
                }
                else
                {
                    moveDirection.y -= gravity * Time.deltaTime / 2;
                }
            }
            Vector3 forward = transform.TransformDirection(Vector3.forward);
            Vector3 right = transform.TransformDirection(Vector3.right);
            //isRunning = !isCrough ? CanRunning ? Input.GetKey(KeyCode.LeftShift) : false : false;

            //------------------------------------------------------------------
            isRunningHelpValue = isRunning;

            if (breath < 2)
                canRunning = false;
            else
                canRunning = true;

            if (isRunning)
            {
                if (breath > 0)
                {
                    breath -= 20 * Time.deltaTime;
                }
                bar.fillAmount = breath / 100;
            }
            else
            {
                if (breath < 100)
                    breath += 5 * Time.deltaTime;
                bar.fillAmount = breath / 100;
            }

            if (breath < 10)
            {
                if (canPlayBreath)
                    StartCoroutine(PlayBreath());
            }

            if (canCheck)
            {
                if (breath >= 32)
                {
                    lastBreath.Play();
                    canCheck = false;
                }
            }

            isRunning = ((!isCrough ? CanRunning ? Input.GetKey(KeyCode.LeftShift) : false : false) && canRunning);

            if ((Input.GetKey(KeyCode.W) ||
            Input.GetKey(KeyCode.A) ||
            Input.GetKey(KeyCode.S) ||
            Input.GetKey(KeyCode.D)) &&
            isRunning)
            {
                if (canPlaying && characterController.isGrounded)
                    StartCoroutine(StepPauseRun());
            }
            else if
                (Input.GetKey(KeyCode.W) ||
                Input.GetKey(KeyCode.A) ||
                Input.GetKey(KeyCode.S) ||
                Input.GetKey(KeyCode.D))
            {
                if (canPlaying && characterController.isGrounded)
                    StartCoroutine(StepPause());
            }

            //------------------------------------------------------------------

            vertical = canMove ? (isRunning ? RunningValue : WalkingValue) * Input.GetAxis("Vertical") : 0;
            horizontal = canMove ? (isRunning ? RunningValue : WalkingValue) * Input.GetAxis("Horizontal") : 0;
            if (isRunning) RunningValue = Mathf.Lerp(RunningValue, RuningSpeed, timeToRunning * Time.deltaTime);
            else RunningValue = WalkingValue;
            float movementDirectionY = moveDirection.y;
            moveDirection = (forward * vertical) + (right * horizontal);

            if (Input.GetButton("Jump") && canMove && characterController.isGrounded && !isClimbing && Abilities.cdIsReady)
            {
                moveDirection.y = jumpSpeed * 2.7f;
                isJumping = true;
                Abilities.cdProgress = 0;
                Abilities.cdIsReady = false;
            }
            else
            {
                moveDirection.y = movementDirectionY;
            }

            if (robotSpeedNull || RobotActive.nonBattery)
            {
                characterController.Move(moveDirection * 0);
                //lookSpeed = 1.0f;
            }
            else
            {
                characterController.Move(moveDirection * Time.deltaTime);
                //if (lookSpeed < 2.0)
                //{
                //    lookSpeed += Time.deltaTime / 3;
                //} else
                //{
                //    lookSpeed = 2.0f;
                //}
            }
            Moving = horizontal < 0 || vertical < 0 || horizontal > 0 || vertical > 0 ? true : false;

            if (UnityEngine.Cursor.lockState == CursorLockMode.Locked && canMove)
            {
                Lookvertical = -Input.GetAxis("Mouse Y");
                Lookhorizontal = Input.GetAxis("Mouse X");

                rotationX += Lookvertical * lookSpeed;
                rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);
                Camera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
                transform.rotation *= Quaternion.Euler(0, Lookhorizontal * lookSpeed, 0);

                if (isRunning && Moving) cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, RunningFOV, SpeedToFOV * Time.deltaTime);
                else cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, InstallFOV, SpeedToFOV * Time.deltaTime);
            }

            if (Input.GetKey(CroughKey))
            {
                isCrough = true;
                float Height = Mathf.Lerp(characterController.height, CroughHeight, 5 * Time.deltaTime);
                characterController.height = Height;
                WalkingValue = Mathf.Lerp(WalkingValue, CroughSpeed, 6 * Time.deltaTime);

            }
            else if (!Physics.Raycast(GetComponentInChildren<Camera>().transform.position, transform.TransformDirection(Vector3.up), out CroughCheck, 0.8f, 1))
            {
                if (characterController.height != InstallCroughHeight)
                {
                    isCrough = false;
                    float Height = Mathf.Lerp(characterController.height, InstallCroughHeight, 6 * Time.deltaTime);
                    characterController.height = Height;
                    WalkingValue = Mathf.Lerp(WalkingValue, walkingSpeed, 4 * Time.deltaTime);
                }
            }

            if (WallDistance != Physics.Raycast(GetComponentInChildren<Camera>().transform.position, transform.TransformDirection(Vector3.forward), out ObjectCheck, HideDistance, LayerMaskInt) && CanHideDistanceWall)
            {
                WallDistance = Physics.Raycast(GetComponentInChildren<Camera>().transform.position, transform.TransformDirection(Vector3.forward), out ObjectCheck, HideDistance, LayerMaskInt);
                Items.ani.SetBool("Hide", WallDistance);
                Items.DefiniteHide = WallDistance;
            }
        }
        //------------------------------------------------------------------
        private IEnumerator TimeToNormalSpeed()
        {
            yield return new WaitForSeconds(5);
            robotSpeedNull = false;
            damageCollider.SetActive(false);
            a = 0;
            b = 0;
            c = 0;
            damageCollider.transform.localScale = new Vector3(a, b, c);
        }
        private IEnumerator StepPause()
        {
            stepSound.Play();
            canPlaying = false;
            yield return new WaitForSeconds(stepPauseSeconds);
            canPlaying = true;
        }

        private IEnumerator StepPauseRun()
        {
            stepSound.Play();
            canPlaying = false;
            yield return new WaitForSeconds(stepPauseSeconds - 0.1f);
            canPlaying = true;
        }


        private IEnumerator PlayBreath()
        {
            breathingRun.Play();
            canPlayBreath = false;
            yield return new WaitForSeconds(5.9f);
            canPlayBreath = true;
            canCheck = true;
        }

        //------------------------------------------------------------------
        private void OnTriggerEnter(Collider other)
        {
            if (other.tag == "Ladder" && CanClimbing)
            {
                CanRunning = false;
                isClimbing = true;
                WalkingValue /= 2;
                Items.Hide(true);
            }
        }
        private void OnTriggerStay(Collider other)
        {
            if (other.tag == "Ladder" && CanClimbing)
            {
                moveDirection = new Vector3(0, Input.GetAxis("Vertical") * Speed * (-Camera.localRotation.x / 1.7f), 0);
            }
        }
        private void OnTriggerExit(Collider other)
        {
            if (other.tag == "Ladder" && CanClimbing)
            {
                CanRunning = true;
                isClimbing = false;
                WalkingValue *= 2;
                Items.ani.SetBool("Hide", false);
                Items.Hide(false);
            }
        }

    }
}