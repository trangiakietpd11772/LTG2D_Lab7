
using UnityEngine;

public class BallSpawner : MonoBehaviour
{
    [Header("Ball Settings")]
    public GameObject ballPrefab;

    [Header("Spawn Settings")]
    [Min(0.05f)]
    public float spawnInterval = 1f;

    [Header("Movement Settings")]
    public float moveSpeed = 2f;

    [Header("References")]
    public ScoreManager scoreManager;
    public AudioManager audioManager;

    private float spawnTimer;

    void Update()
    {
        spawnTimer += Time.deltaTime;

        if (spawnTimer >= spawnInterval)
        {
            SpawnBall();
            spawnTimer = 0f;
        }
    }

    void SpawnBall()
    {
        Camera cam = Camera.main;

        float randomX = Random.Range(0.05f, 0.95f);
        float randomY = Random.Range(0.05f, 0.85f);

        Vector3 spawnPosition = cam.ViewportToWorldPoint(
            new Vector3(randomX, randomY, 10f)
        );

        GameObject newBall = Instantiate(
            ballPrefab,
            spawnPosition,
            Quaternion.identity
        );

        Ball ballScript = newBall.GetComponent<Ball>();

        ballScript.Setup(
            this,
            scoreManager,
            audioManager
        );
    }
}
