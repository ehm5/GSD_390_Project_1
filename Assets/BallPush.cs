using UnityEngine;

public class BallPush : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private Rigidbody rb; // Used to apply force

    [SerializeField] private float pushStrength = 0.8f; // Push strength and time interval
    [SerializeField] private float pushInterval = 2f;

    private float timer = 0f; // Timer to track when next push happens

    void Start()
    {
        rb = GetComponent<Rigidbody>(); // Attach rigidbody component to the ball
    }

    // FixedUpdate is called at physics intervals
    void FixedUpdate()
    {
        if (GameManager.instance == null || !GameManager.instance.IsPlaying) return;

        timer += Time.fixedDeltaTime; // Increment timer using physics timesteps

        if (timer >= pushInterval)  // Push the ball every 2 seconds by default
        {
            timer = 0f; // Reset timer
            PushBall(); // Call the push function
        }
    }

    void PushBall() // Function that randomly pushes the ball in one of four directions
    {
        // Randomly select one of four directions
        int randomDirection = Random.Range(0, 4);

        Vector3 direction = Vector3.zero; // Initialize the direction vector

        switch (randomDirection) // Assign a direction based on whatever number we got (0-3)
        {
            case 0:
                direction = Vector3.left;
                break;

            case 1:
                direction = Vector3.right;
                break;

            case 2:
                direction = Vector3.forward;
                break;

            case 3:
                direction = Vector3.back;
                break;
        }

        // Apply an instantaneous push to the ball
        rb.AddForce(direction * pushStrength, ForceMode.Impulse);

        Debug.Log("Ball pushed: " + direction);
    }
}
