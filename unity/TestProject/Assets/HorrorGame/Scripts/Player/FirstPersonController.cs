using UnityEngine;

namespace HorrorGame.Player
{
    /// <summary>
    /// First Person Controller for the horror game.
    /// Handles player movement, looking, and interaction.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class FirstPersonController : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float walkSpeed = 3f;
        [SerializeField] private float runSpeed = 6f;
        [SerializeField] private float crouchSpeed = 1.5f;
        [SerializeField] private float gravity = -9.81f;
        [SerializeField] private float jumpHeight = 1f;

        [Header("Look Settings")]
        [SerializeField] private float mouseSensitivity = 2f;
        [SerializeField] private float maxLookAngle = 85f;
        [SerializeField] private Transform cameraTransform;

        [Header("Crouch Settings")]
        [SerializeField] private float standingHeight = 2f;
        [SerializeField] private float crouchingHeight = 1f;
        [SerializeField] private float crouchTransitionSpeed = 8f;

        [Header("Interaction")]
        [SerializeField] private float interactionRange = 2f;
        [SerializeField] private LayerMask interactionLayer;
        [SerializeField] private KeyCode interactKey = KeyCode.E;

        [Header("Stamina")]
        [SerializeField] private float maxStamina = 100f;
        [SerializeField] private float staminaDrain = 20f;
        [SerializeField] private float staminaRecovery = 15f;

        [Header("Footsteps")]
        [SerializeField] private AudioClip[] footstepSounds;
        [SerializeField] private float walkStepInterval = 0.5f;
        [SerializeField] private float runStepInterval = 0.3f;

        [Header("Breathing")]
        [SerializeField] private AudioClip normalBreathing;
        [SerializeField] private AudioClip heavyBreathing;
        [SerializeField] private AudioClip scaredBreathing;

        private CharacterController controller;
        private AudioSource audioSource;
        private Vector3 velocity;
        private float xRotation;
        private float currentStamina;
        private float targetHeight;
        private float stepTimer;
        private bool isGrounded;
        private bool isCrouching;
        private bool canMove = true;
        private float fearLevel;

        public bool CanMove { get => canMove; set => canMove = value; }
        public float FearLevel { get => fearLevel; set => fearLevel = Mathf.Clamp01(value); }
        public float CurrentStamina => currentStamina;
        public float MaxStamina => maxStamina;
        public bool IsCrouching => isCrouching;
        public bool IsRunning { get; private set; }

        public static FirstPersonController Instance { get; private set; }

        public delegate void InteractionHandler(IInteractable interactable);
        public event InteractionHandler OnInteract;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
                return;
            }

            controller = GetComponent<CharacterController>();
            audioSource = GetComponent<AudioSource>();

            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }

            if (cameraTransform == null)
            {
                cameraTransform = Camera.main?.transform;
                if (cameraTransform == null)
                {
                    GameObject cam = new GameObject("PlayerCamera");
                    cam.AddComponent<Camera>();
                    cam.AddComponent<AudioListener>();
                    cameraTransform = cam.transform;
                    cameraTransform.SetParent(transform);
                    cameraTransform.localPosition = new Vector3(0, 0.8f, 0);
                }
            }
        }

        private void Start()
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
            currentStamina = maxStamina;
            targetHeight = standingHeight;
        }

        private void Update()
        {
            if (!canMove) return;

            HandleGroundCheck();
            HandleMovement();
            HandleLook();
            HandleCrouch();
            HandleInteraction();
            HandleStamina();
            HandleFootsteps();
        }

        private void HandleGroundCheck()
        {
            isGrounded = controller.isGrounded;
            if (isGrounded && velocity.y < 0)
            {
                velocity.y = -2f;
            }
        }

        private void HandleMovement()
        {
            float horizontal = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");

            Vector3 move = transform.right * horizontal + transform.forward * vertical;
            move = Vector3.ClampMagnitude(move, 1f);

            float currentSpeed = walkSpeed;

            IsRunning = Input.GetKey(KeyCode.LeftShift) && !isCrouching && currentStamina > 0 && move.magnitude > 0;

            if (isCrouching)
            {
                currentSpeed = crouchSpeed;
            }
            else if (IsRunning)
            {
                currentSpeed = runSpeed;
            }

            // Fear affects movement speed
            currentSpeed *= (1f - fearLevel * 0.3f);

            controller.Move(move * currentSpeed * Time.deltaTime);

            // Jump
            if (Input.GetButtonDown("Jump") && isGrounded && !isCrouching)
            {
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }

            velocity.y += gravity * Time.deltaTime;
            controller.Move(velocity * Time.deltaTime);
        }

        private void HandleLook()
        {
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

            // Fear causes slight camera shake
            if (fearLevel > 0.5f)
            {
                float shakeIntensity = (fearLevel - 0.5f) * 2f;
                mouseX += Random.Range(-0.1f, 0.1f) * shakeIntensity;
                mouseY += Random.Range(-0.1f, 0.1f) * shakeIntensity;
            }

            xRotation -= mouseY;
            xRotation = Mathf.Clamp(xRotation, -maxLookAngle, maxLookAngle);

            cameraTransform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
            transform.Rotate(Vector3.up * mouseX);
        }

        private void HandleCrouch()
        {
            if (Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.C))
            {
                isCrouching = !isCrouching;
                targetHeight = isCrouching ? crouchingHeight : standingHeight;
            }

            float currentHeight = controller.height;
            if (Mathf.Abs(currentHeight - targetHeight) > 0.01f)
            {
                controller.height = Mathf.Lerp(currentHeight, targetHeight, crouchTransitionSpeed * Time.deltaTime);

                Vector3 camPos = cameraTransform.localPosition;
                camPos.y = controller.height * 0.4f;
                cameraTransform.localPosition = camPos;
            }
        }

        private void HandleInteraction()
        {
            if (Input.GetKeyDown(interactKey))
            {
                Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
                if (Physics.Raycast(ray, out RaycastHit hit, interactionRange, interactionLayer))
                {
                    IInteractable interactable = hit.collider.GetComponent<IInteractable>();
                    if (interactable != null)
                    {
                        interactable.Interact(this);
                        OnInteract?.Invoke(interactable);
                    }
                }
            }
        }

        private void HandleStamina()
        {
            if (IsRunning)
            {
                currentStamina -= staminaDrain * Time.deltaTime;
                currentStamina = Mathf.Max(0, currentStamina);
            }
            else if (currentStamina < maxStamina)
            {
                float recoveryRate = isCrouching ? staminaRecovery * 1.5f : staminaRecovery;
                currentStamina += recoveryRate * Time.deltaTime;
                currentStamina = Mathf.Min(maxStamina, currentStamina);
            }
        }

        private void HandleFootsteps()
        {
            if (!isGrounded || footstepSounds == null || footstepSounds.Length == 0) return;

            float horizontal = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");

            if (Mathf.Abs(horizontal) > 0.1f || Mathf.Abs(vertical) > 0.1f)
            {
                stepTimer += Time.deltaTime;
                float stepInterval = IsRunning ? runStepInterval : walkStepInterval;

                if (stepTimer >= stepInterval)
                {
                    stepTimer = 0f;
                    PlayFootstep();
                }
            }
        }

        private void PlayFootstep()
        {
            if (footstepSounds.Length > 0)
            {
                AudioClip clip = footstepSounds[Random.Range(0, footstepSounds.Length)];
                float volume = isCrouching ? 0.3f : (IsRunning ? 0.8f : 0.5f);
                audioSource.PlayOneShot(clip, volume);
            }
        }

        public void AddFear(float amount)
        {
            FearLevel += amount;
            if (fearLevel > 0.7f && scaredBreathing != null && !audioSource.isPlaying)
            {
                audioSource.clip = scaredBreathing;
                audioSource.loop = true;
                audioSource.Play();
            }
        }

        public void ReduceFear(float amount)
        {
            FearLevel -= amount;
        }

        public void Freeze()
        {
            canMove = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public void Unfreeze()
        {
            canMove = true;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        public IInteractable GetLookingAtInteractable()
        {
            Ray ray = new Ray(cameraTransform.position, cameraTransform.forward);
            if (Physics.Raycast(ray, out RaycastHit hit, interactionRange, interactionLayer))
            {
                return hit.collider.GetComponent<IInteractable>();
            }
            return null;
        }
    }

    public interface IInteractable
    {
        string InteractionPrompt { get; }
        void Interact(FirstPersonController player);
    }
}
