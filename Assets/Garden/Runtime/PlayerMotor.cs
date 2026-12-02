using Garden.Core;
using UnityEngine;

namespace Garden.Runtime
{
    /// <summary>
    /// Walks the gardener with the arrow keys or WASD, relative to the camera.
    /// Gravity keeps the character on the terrain. Nothing here can hurt the player.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerMotor : MonoBehaviour
    {
        [Tooltip("The camera whose heading defines 'forward'.")]
        [SerializeField] private FollowCamera followCamera;
        [SerializeField, Min(0.1f)] private float walkSpeed = 5f;
        [SerializeField, Min(1f)] private float runMultiplier = 1.7f;
        [Tooltip("Degrees per second the gardener turns toward the walking direction.")]
        [SerializeField, Min(1f)] private float turnSpeed = 540f;
        [SerializeField, Min(0f)] private float gravity = 25f;
        [SerializeField] private KeyCode runKey = KeyCode.LeftShift;
        [Tooltip("After a teleport gravity waits this long, so the new terrain collider is ready before the player lands on it.")]
        [SerializeField, Min(0f)] private float settleSeconds = 0.3f;
        [Tooltip("If the player ends up this far below the ground surface it is lifted back onto it.")]
        [SerializeField, Min(0f)] private float rescueDepth = 0.5f;
        [SerializeField, Min(0f)] private float rescueLift = 0.1f;

        private CharacterController controller;
        private float fallSpeed;
        private float settleTimer;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        private void Update()
        {
            Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            float yaw = followCamera != null ? followCamera.Yaw : 0f;
            Vector3 direction = MovementMath.CameraRelative(input, yaw);

            float speed = walkSpeed * (Input.GetKey(runKey) ? runMultiplier : 1f);
            if (settleTimer > 0f)
            {
                settleTimer -= Time.deltaTime;
                fallSpeed = 0f;
            }
            else
            {
                fallSpeed = controller.isGrounded ? -1f : fallSpeed - gravity * Time.deltaTime;
            }
            Vector3 velocity = direction * speed + Vector3.up * fallSpeed;
            controller.Move(velocity * Time.deltaTime);
            RescueFromBelowGround();

            if (direction.sqrMagnitude > 0.0001f)
            {
                Quaternion target = Quaternion.LookRotation(direction, Vector3.up);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, target, turnSpeed * Time.deltaTime);
            }
        }

        /// <summary>Safety net: the terrain surface is known from its height data, even if physics missed it.</summary>
        private void RescueFromBelowGround()
        {
            Terrain terrain = Terrain.activeTerrain;
            if (terrain == null)
                return;
            Vector3 position = transform.position;
            float ground = TerrainSpace.GroundY(terrain, position.x, position.z);
            if (position.y >= ground - rescueDepth)
                return;
            controller.Move(Vector3.up * (ground + rescueLift - position.y));
            fallSpeed = 0f;
        }

        /// <summary>Moves the gardener instantly (the character controller must be off while teleporting).</summary>
        public void TeleportTo(Vector3 position, float yawDegrees)
        {
            if (controller == null)
                controller = GetComponent<CharacterController>();
            controller.enabled = false;
            transform.SetPositionAndRotation(position, Quaternion.Euler(0f, yawDegrees, 0f));
            controller.enabled = true;
            fallSpeed = 0f;
            settleTimer = settleSeconds;
        }
    }
}
