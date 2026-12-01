
using UnityEngine;

public class Ball : MonoBehaviour
{
    private BallSpawner spawner;
    private ScoreManager scoreManager;
    private AudioManager audioManager;

    public void Setup(
        BallSpawner ballSpawner,
        ScoreManager manager,
        AudioManager audio
    )
    {
        spawner = ballSpawner;
        scoreManager = manager;
        audioManager = audio;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();

        sr.color = new Color(
            Random.value,
            Random.value,
            Random.value
        );
    }

    void Update()
    {
        transform.Translate(
            Vector3.up * spawner.moveSpeed * Time.deltaTime
        );

        Vector3 viewPos = Camera.main.WorldToViewportPoint(
            transform.position
        );

        if (viewPos.y > 1.1f)
        {
            Destroy(gameObject);
        }
    }

    void OnMouseDown()
    {
        scoreManager.AddPoint();

        audioManager.PlayBallPop();

        Destroy(gameObject);
    }
}
