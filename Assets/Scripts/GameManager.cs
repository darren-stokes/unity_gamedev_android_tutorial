using UnityEngine;
using UnityEngine.InputSystem;

public class GameManager: MonoBehaviour
{
    // Define the needed variables
    public GameObject block;
    public float maxX;
    public Transform spawnPoint;
    public float spawnRate;

    bool gameStarted = false;

    void Update()
    {
        // Wait for the first touch to start the game
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame && !gameStarted)
        {
            StartSpawning();
            gameStarted = true;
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
    }
}
