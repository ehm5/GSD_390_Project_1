using UnityEngine;

public class TableTiltController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    Rigidbody tableBody; // Store the table Rigidbody

    float tiltX; // Table tilt angles
    float tiltZ;

    float inputX; // Player input for each tilt axis
    float inputZ;

    void Start()
    {
        tableBody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        inputX = 0f;  // Reset input values every frame
        inputZ = 0f;

        if (GameManager.instance == null || !GameManager.instance.IsPlaying) return;

        if (Input.GetKey(KeyCode.W)) // W tilts the table forward
        {
            Debug.Log("W Pressed");
            inputX = 1f;
        }

        if (Input.GetKey(KeyCode.E)) // reserved key
        {
            Debug.Log("E Pressed");
        }

        if (Input.GetKey(KeyCode.D)) // D tilts the table to the right
        {
            Debug.Log("D Pressed");
            inputZ = -1f;
        }

        if (Input.GetKey(KeyCode.C)) // reserved key
        {
            Debug.Log("C Pressed");
        }

        if (Input.GetKey(KeyCode.X)) // X tilts the table backward
        {
            Debug.Log("X Pressed");
            inputX = -1f;
        }

        if (Input.GetKey(KeyCode.Z)) // reserved key
        {
            Debug.Log("Z Pressed");
        }

        if (Input.GetKey(KeyCode.A)) // A tilts the table to the left
        {
            Debug.Log("A Pressed");
            inputZ = 1f;
        }

        if (Input.GetKey(KeyCode.Q)) // reserved key
        {
            Debug.Log("Q Pressed");
        }
    }

    // FixedUpdate handles the table rotation
    void FixedUpdate()
    {
        if (GameManager.instance == null || !GameManager.instance.IsPlaying) return;

        tiltX = Mathf.Clamp(tiltX + inputX * 80f * Time.fixedDeltaTime, -40f, 40f); // Calculate forward and backward tilt using X-axis input
        tiltZ = Mathf.Clamp(tiltZ + inputZ * 80f * Time.fixedDeltaTime, -40f, 40f);  // Calculate left and right tilt using Z-axis input
        tableBody.MoveRotation(Quaternion.Euler(tiltX, 0f, tiltZ)); // Apply both tilt angles to the table's Rigidbody
    }
}
