using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
     
    private float gameTimer = 0f; // Timer for the 30-second win condition
    private float offTableTimer = 0f;  // Timer to track how long the ball is off the table
    private bool gameOver = false; // Track win or lose
    private bool gamePaused = false;
    private bool gameStarted = false;
    private string result = ""; // Store the win or lose message
    
    // Difficulty settings
    private string difficulty = "Medium";
    private float survivalTime = 45f;
    private float ballSize = 0.7f;
    private float pushStrength = 0.8f;
    private float pushInterval = 2f;

    public static GameManager instance;

    public bool IsPlaying => gameStarted && !gamePaused && !gameOver;

    public float PushStrength => pushStrength;
    public float PushInterval => pushInterval;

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
        SetDifficulty(2);
    }

    // Set game parameters based on difficulty
    void SetDifficulty(int level)
    {
        switch (level)
        {
            case 1:
                difficulty = "Easy";
                survivalTime = 30f;
                ballSize = 0.4f;
                pushStrength = 0.5f;
                pushInterval = 3f;
                break;

            case 2:
                difficulty = "Medium";
                survivalTime = 45f;
                ballSize = 0.7f;
                pushStrength = 0.8f;
                pushInterval = 2f;
                break;

            case 3:
                difficulty = "Hard";
                survivalTime = 60f;
                ballSize = 1.0f;
                pushStrength = 1.2f;
                pushInterval = 1f;
                break;
        }

        // Change the size of the ball
        if (ball != null)
        {
            ball.localScale = Vector3.one * ballSize;
        }
    }

    // Update is called once per frame
    void Update()
    {
        // Restart the current scene
        if (Input.GetKeyDown(KeyCode.R))
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        // Select difficulty before starting the game
        if (!gameStarted)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                SetDifficulty(1);
            }

            if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                SetDifficulty(2);
            }

            if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                SetDifficulty(3);
            }
        }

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
        else if (gameTimer >= survivalTime && onTable)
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
            GUI.Label(new Rect(0, Screen.height * 0.10f - 30, Screen.width, 60), "BALANCE THE BALL", style);

            style.fontSize = 26;
            GUI.Label(new Rect(0, Screen.height * 0.23f - 25, Screen.width, 50), "SELECT YOUR DIFFICULTY", style);

            style.normal.textColor = Color.green;
            GUI.Label(new Rect(0, Screen.height * 0.35f - 25, Screen.width, 50), "1 - EASY (30 seconds)", style);

            style.normal.textColor = Color.yellow;
            GUI.Label(new Rect(0, Screen.height * 0.43f - 25, Screen.width, 50), "2 - MEDIUM (45 seconds)", style);

            style.normal.textColor = Color.red;
            GUI.Label(new Rect(0, Screen.height * 0.51f - 25, Screen.width, 50), "3 - HARD (60 seconds)", style);

            style.normal.textColor = Color.white;
            style.fontSize = 30;
            GUI.Label(new Rect(0, Screen.height * 0.63f - 25, Screen.width, 50), "Selected: " + difficulty, style);

            style.fontSize = 24;
            GUI.Label(new Rect(0, Screen.height * 0.73f - 25, Screen.width, 50), "W / X / A / D to tilt the table", style);

            style.fontSize = 32;
            GUI.Label(new Rect(0, Screen.height * 0.85f - 25, Screen.width, 50), "PRESS SPACE TO START", style);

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

        GUI.Label(new Rect(20, 20, 400, 50), "Time: " + Mathf.Max(0f, survivalTime - gameTimer).ToString("F1"), style);
        GUI.Label(new Rect(20, 60, 400, 50), "Difficulty: " + difficulty, style);


        if (offTableTimer > 0f && !gameOver) // Display off-table timer when ball is outside the table
        {
            GUI.Label(new Rect(20, 100, 400, 50), "Off Table: " + offTableTimer.ToString("F1") + " / 2.0", style);
        }

        if (gameOver) // Display win or lose message when game ends
        {
            style.alignment = TextAnchor.MiddleCenter;

            style.fontSize = 48;
            style.normal.textColor = result == "YOU WIN!" ? Color.green : Color.red;

            GUI.Label(new Rect(0, Screen.height * 0.40f - 30, Screen.width, 60), result, style);

            style.normal.textColor = Color.white;
            style.fontSize = 26;

            GUI.Label(new Rect(0, Screen.height * 0.50f - 25, Screen.width, 50), "Survived: " + gameTimer.ToString("F1") + " seconds", style);

            GUI.Label(new Rect(0, Screen.height * 0.65f - 25, Screen.width, 50), "PRESS R TO PLAY AGAIN", style);
        }
    }

    void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
            Time.timeScale = 1f;
        }
    }
}