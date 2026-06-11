using SimpleEventChannels.Events;
using UnityEngine;
using UnityEngine.InputSystem;

namespace SimpleEventChannels.Demo
{
    [RequireComponent(typeof(CharacterController), typeof(EventChannelsHandler))]
    public class DemoPlayerController : MonoBehaviour
    {
        [Header("Referances")]
        [SerializeField] private Transform playerMesh = null;
        [SerializeField] private GroundCheck groundCheck = null;

        [Header("Parameters")]
        [SerializeField] private float moveSpeed = 20f;
        [SerializeField] private float rotationSpeed = 500f;
        [SerializeField] private float fallingSpeed = 20f;
        [SerializeField] [Range(1, 10)] private int maxHealth = 5;
        [SerializeField] private float deathYPosition = -20f;

        private CharacterController characterController = null;
        private EventChannelsHandler eventChannelsHandler = null;
        private Vector2 inputDir = Vector2.zero;
        private Vector3 spawnPosition = Vector3.zero;
        private int currentHealth = 0;
        private bool isDead = false;

        private void Awake()
        {
            // In cases when one class needs to be raising/subscribing on multiple event channels, using EventChannelsHandler is more convinient, 
            // because it can store all needed channels in one place
            eventChannelsHandler = GetComponent<EventChannelsHandler>();

            characterController = GetComponent<CharacterController>();

            currentHealth = maxHealth;
            spawnPosition = transform.position;
        }

        private void Start()
        {
            eventChannelsHandler.Raise(new PlayerHealthUpdatedEvent(currentHealth, maxHealth));
        }

        private void Update()
        {
            if (isDead) return;
            
            if (transform.position.y <= deathYPosition)
            {
                Respawn();
                return;
            }

            Vector3 moveVector = new Vector3(
                inputDir.x * moveSpeed * Time.deltaTime,
                0f,
                inputDir.y * moveSpeed * Time.deltaTime
            );

            if (inputDir != Vector2.zero)
            {
                playerMesh.rotation = Quaternion.RotateTowards(playerMesh.rotation, 
                    Quaternion.LookRotation(moveVector, transform.up), 
                    Time.deltaTime * rotationSpeed
                );
            }

            if (!groundCheck.IsGrounded)
            {
                moveVector.y -= fallingSpeed * Time.deltaTime;
            }

            characterController.Move(moveVector);
        }

        private void OnMove(InputValue context)
        {
            inputDir = context.Get<Vector2>();
        }

        private void Respawn()
        {
            if (currentHealth < 0) return;

            transform.SetPositionAndRotation(spawnPosition, transform.rotation);
            Physics.SyncTransforms();
            
            currentHealth--;

            // Using EventChannelsHandler events can be raised without direct reference to the channel itself 
            // as long as they are stored in EventChannelsHandler component
            eventChannelsHandler.Raise(new PlayerHealthUpdatedEvent(currentHealth, maxHealth));

            if (currentHealth <= 0)
            {
                isDead = true;
                eventChannelsHandler.Raise(new PlayerDiedEvent());
            }
        }
    }
}

