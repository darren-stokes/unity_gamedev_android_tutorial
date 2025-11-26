using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class GameManager: MonoBehaviour
{
    // Define the needed variables
    public GameObject block;
    public float maxX;
    public Transform spawnPoint;
    public float spawnRate;

    bool gameStarted = false;

    public GameObject tapText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI highScoreText;
    int score = 0;
    public static int highScore = 0;

    private void Awake()
    {
        highScoreText.text = highScore.ToString();
    }

    void Update()
    {
        // Wait for the first touch to start the game
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame && !gameStarted)
        {
            StartSpawning();
            gameStarted = true;
            tapText.SetActive(false);
        }
    }

    // Start spawning blocks at regular intervals
    private void StartSpawning()
    {
        InvokeRepeating("SpawnBlock", 0.5f, spawnRate);
    }

    // Spawn a block at a random horizontal position
    private void SpawnBlock()
    {
        Vector3 spawnPosition = spawnPoint.position;
        spawnPosition.x = Random.Range(-maxX, maxX);

        Instantiate(block, spawnPosition, Quaternion.identity);

        score++;
        scoreText.text = score.ToString();
        if (score > highScore)
        {
            highScore = score;
            highScoreText.text = highScore.ToString();
        }
    }
}
