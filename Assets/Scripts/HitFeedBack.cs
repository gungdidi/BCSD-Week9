using UnityEngine;
using System.Collections;

public class HitFeedback : MonoBehaviour
{
    public GameManager gameManager;

    private Vector3 originalPosition;
    private Coroutine routine;

    void Awake()
    {
        originalPosition = transform.localPosition;
    }

    public void PlayHit(bool perfect)
    {
        if (gameManager.IsGameOver) return;

        if (routine != null)
            StopCoroutine(routine);

        routine = StartCoroutine(Feedback(perfect));
    }

    IEnumerator Feedback(bool perfect)
    {
        float stop = perfect ? 0.10f : 0.045f;
        float duration = perfect ? 0.20f : 0.12f;
        float strength = perfect ? 0.20f : 0.09f;

        float elapsed = 0f;

        Time.timeScale = 0f;

        while (elapsed < duration)
        {
            if (gameManager.IsGameOver)
                break;

            Vector2 offset =
                Random.insideUnitCircle * strength;

            transform.localPosition =
                originalPosition +
                new Vector3(offset.x, offset.y, 0);

            if (elapsed >= stop)
                Time.timeScale = 1f;

            yield return null;

            elapsed += Time.unscaledDeltaTime;
        }

        transform.localPosition = originalPosition;

        if (!gameManager.IsGameOver)
            Time.timeScale = 1f;

        routine = null;
    }
}