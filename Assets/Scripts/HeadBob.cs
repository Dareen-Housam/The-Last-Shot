using UnityEngine;

public class HeadBob : MonoBehaviour
{
    [Header("Configuration")]
    public float walkBobSpeed = 14f;
    public float walkBobAmount = 0.05f;
    public float runBobSpeed = 18f;
    public float runBobAmount = 0.1f;

    [Header("References")]
    public CharacterController controller; // Drag the Player here

    private float defaultPosY = 0;
    private float timer = 0;

    void Start()
    {
        defaultPosY = transform.localPosition.y;
    }

    void Update()
    {
        // Check if moving and on the ground
        if (controller != null && controller.velocity.magnitude > 0.1f && controller.isGrounded)
        {
            bool isRunning = controller.velocity.magnitude > 6f;

            float speed = isRunning ? runBobSpeed : walkBobSpeed;
            float amount = isRunning ? runBobAmount : walkBobAmount;

            timer += Time.deltaTime * speed;
            float newY = defaultPosY + Mathf.Sin(timer) * amount;

            transform.localPosition = new Vector3(transform.localPosition.x, newY, transform.localPosition.z);
        }
        else
        {
            // Reset to center smoothly when stopped
            timer = 0;
            Vector3 targetPos = new Vector3(transform.localPosition.x, defaultPosY, transform.localPosition.z);
            transform.localPosition = Vector3.Lerp(transform.localPosition, targetPos, Time.deltaTime * 10f);
        }
    }
}