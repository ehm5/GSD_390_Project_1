using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
     
    private float gameTimer = 0f; // Timer for the 30-second win condition
    private float offTableTimer = 0f;  // Timer to track how long the ball is off the table
    private bool gameOver = false; // Track win or lose
    private string result = ""; // Store the win or lose message

    [SerializeField] Transform ball; // References to the ball and table assigned in Unity Inspector
    [SerializeField] Transform table;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (gameOver || ball == null || table == null) return; // Stop updating if game is over or references are missing

        gameTimer += Time.deltaTime; // Increment game timer

        // Check ball position relative to the rotating table
        Vector3 localPos = table.InverseTransformPoint(ball.position);

        bool onTable = Mathf.Abs(localPos.x) <= 0.5f && Mathf.Abs(localPos.z) <= 0.5f && localPos.y >= 0.5f; // Check whether ball is within the table boundaries and above its surface

        // Start counting when ball leaves the table
        if (!onTable)
        {
            offTableTimer += Time.deltaTime;
        }

        else
        {
            offTableTimer = 0f; // Reset timer if ball returns
        }

        // Lose if ball stays off table for 2 seconds
        if (offTableTimer >= 2f)
        {
            gameOver = true;
            result = "YOU LOSE!";
        }

        // Win after 30 seconds if ball is on table
        else if (gameTimer >= 30f && onTable)
        {
            gameOver = true;
            result = "YOU WIN!";
        }
    }

    // Display game information on screen using the Unity GUI
    void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label); // Set font size and color for the text
        style.fontSize = 26;
        style.normal.textColor = Color.white;

        GUI.Label(new Rect(20, 20, 400, 50), "Time: " + Mathf.Max(0f, 30f - gameTimer).ToString("F1"), style); // Display remaining game time in the top-left corner

        if (offTableTimer > 0f && !gameOver) // Display off-table timer when ball is outside the table
        {
            GUI.Label(new Rect(20, 70, 400, 50), "Off Table: " + offTableTimer.ToString("F1") + " / 2.0", style);
        }

        if (gameOver) // Display win or lose message when game ends
        {
            style.fontSize = 48; // Increase font size for game over message
            GUI.Label(new Rect(Screen.width / 2 - 150, Screen.height / 2 - 40, 400, 80), result, style); // Display game over at the center
        }
    }
}
