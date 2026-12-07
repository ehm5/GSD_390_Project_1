using UnityEngine;

public class GameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
     
    private float gameTimer = 0f; // Timer for the 30-second win condition
    private float offTableTimer = 0f;  // Timer to track how long the ball is off the table
    private bool gameOver = false; // Track win or lose
    private bool gamePaused = false;
    private bool gameStarted = false;
    private string result = ""; // Store the win or lose message
    public static GameManager instance;

    public bool IsPlaying => gameStarted && !gamePaused && !gameOver;

    [SerializeField] Transform ball; // References to the ball and table assigned in Unity Inspector
    [SerializeField] Transform table;

    void Awake()
    {
        if (GameManager.instance == null)
        {
            GameManager.instance = this;
        }

        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        Time.timeScale = 0f;
    }

    // Update is called once per frame
    void Update()
    {
        if ((!gameStarted) && Input.GetKeyDown(KeyCode.Space))
        {
            gameStarted = true;
            Time.timeScale = 1f;
        }

        if (gameStarted && !gameOver && Input.GetKeyDown(KeyCode.Escape))
        {
            gamePaused = !gamePaused;
            Time.timeScale = gamePaused ? 0f : 1f;
        }

        if (!IsPlaying || ball == null || table == null) return; // Stop updating if game is over or references are missing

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
            Time.timeScale = 0f;
            result = "YOU LOSE!";
        }

        // Win after 30 seconds if ball is on table
        else if (gameTimer >= 30f && onTable)
        {
            gameOver = true;
            Time.timeScale = 0f;
            result = "YOU WIN!";
        }
    }

    // Display game information on screen using the Unity GUI
    void OnGUI()
    {
        GUIStyle style = new GUIStyle(GUI.skin.label); // Set font size and color for the text
        style.fontSize = 26;
        style.normal.textColor = Color.white;

        if (!gameStarted)
        {
            style.alignment = TextAnchor.MiddleCenter;

            style.fontSize = 48;
            GUI.Label(new Rect(0, Screen.height * 0.20f - 30, Screen.width, 60), "BALANCE THE BALL", style);

            style.fontSize = 26;
            GUI.Label(new Rect(0, Screen.height * 0.35f - 25, Screen.width, 50), "Keep the ball on the table for 30 seconds", style);

            style.fontSize = 24;
            GUI.Label(new Rect(0, Screen.height * 0.45f - 25, Screen.width, 50), "W / X / A / D to tilt the table", style);

            style.fontSize = 32;
            GUI.Label(new Rect(0, Screen.height * 0.80f - 25, Screen.width, 50), "PRESS SPACE TO START", style);

            return;
        }

        if (gamePaused)
        {
            style.alignment = TextAnchor.MiddleCenter;

            style.fontSize = 48;
            GUI.Label(new Rect(0, Screen.height * 0.40f - 30, Screen.width, 60), "GAME PAUSED", style);

            style.fontSize = 26;
            GUI.Label(new Rect(0, Screen.height * 0.55f - 25, Screen.width, 50), "Press ESC to resume", style);

            return;
        }

        style.fontSize = 26;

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