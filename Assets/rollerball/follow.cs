using UnityEngine;

public class follow : MonoBehaviour
{
   [SerializeField] private Transform player;

   [Header("Follow Settings")]
   [SerializeField] private float distance = 8f;
   [SerializeField] private float height = 5f;
   [SerializeField] private float followSmoothTime = 0.15f;

   [Header("Rotation Settings")]
   [SerializeField] private float rotationSmoothSpeed = 8f;

   private Vector3 currentVelocity;
   private float currentYaw;

   private void Start()
   {
      currentYaw = transform.eulerAngles.y;
   }

   private void LateUpdate()
   {
      if (player == null) return;

      // Build a rotation based on the current yaw angle.
      Quaternion rotation = Quaternion.Euler(0f, currentYaw, 0f);

      // Create the desired offset behind and above the player.
      Vector3 desiredOffset = rotation * new Vector3(0f, height, -distance);

      // Smoothly move camera to target position.
      Vector3 targetPosition = player.position + desiredOffset;
      transform.position = Vector3.SmoothDamp(
          transform.position,
          targetPosition,
          ref currentVelocity,
          followSmoothTime
      );

      // Always look at the player.
      transform.LookAt(player.position + Vector3.up * 1f);
   }

   public void SetCameraYaw(float newYaw)
   {
      currentYaw = Mathf.LerpAngle(currentYaw, newYaw, rotationSmoothSpeed * Time.deltaTime);
   }

   public float GetYaw()
   {
      return currentYaw;
   }
}
