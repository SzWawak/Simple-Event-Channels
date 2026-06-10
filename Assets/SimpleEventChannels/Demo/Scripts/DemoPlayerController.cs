using UnityEngine;
using UnityEngine.InputSystem;

namespace SimpleEventChannels.Demo
{
    [RequireComponent(typeof(CharacterController))]
    public class DemoPlayerController : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 50f;

        private CharacterController characterController = null;
        private Vector2 inputDir = Vector2.zero;

        private void Awake()
        {
            characterController = GetComponent<CharacterController>();
        }

        private void Update()
        {
            Vector3 moveVector = new Vector3(
                inputDir.x * moveSpeed * Time.deltaTime,
                0f,
                inputDir.y * moveSpeed * Time.deltaTime
            );

            characterController.Move(moveVector);
        }

        private void OnMove(InputValue context)
        {
            inputDir = context.Get<Vector2>();
        }
    }
}

