using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ConfettiSpawner : MonoBehaviour
{
    [Header("Confetti Settings")]
    [SerializeField] private GameObject confettiPrefab;
    [SerializeField] private int confettiCount = 50;
    [SerializeField] private float spawnRadius = 200f;
    [SerializeField] private float confettiLifetime = 3f;

    [Header("Physics")]
    [SerializeField] private float minForce = 100f;
    [SerializeField] private float maxForce = 300f;
    [SerializeField] private float gravity = 500f;
    [SerializeField] private float rotationSpeed = 360f;

    [Header("Colors")]
    [SerializeField] private Color[] confettiColors = new Color[]
    {
        Color.red,
        Color.blue,
        Color.yellow,
        Color.green,
        new Color(1f, 0.5f, 0f), // Orange
        new Color(1f, 0f, 1f)    // Pink
    };

    private List<ConfettiPiece> activeConfetti = new List<ConfettiPiece>();

    public void SpawnConfetti(Vector3 position)
    {
        StartCoroutine(SpawnConfettiRoutine(position));
    }

    private IEnumerator SpawnConfettiRoutine(Vector3 position)
    {
        for (int i = 0; i < confettiCount; i++)
        {
            GameObject confetti = Instantiate(confettiPrefab, position, Quaternion.identity, transform);

            // Set random color
            UnityEngine.UI.Image image = confetti.GetComponent<UnityEngine.UI.Image>();
            if (image != null)
            {
                image.color = confettiColors[Random.Range(0, confettiColors.Length)];
            }

            // Add confetti piece component
            ConfettiPiece piece = confetti.GetComponent<ConfettiPiece>();
            if (piece == null)
            {
                piece = confetti.AddComponent<ConfettiPiece>();
            }

            // Set random velocity
            float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;
            float force = Random.Range(minForce, maxForce);
            Vector2 velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * force;

            piece.Initialize(velocity, gravity, rotationSpeed, confettiLifetime);
            activeConfetti.Add(piece);

            // Small delay between spawns for visual effect
            if (i % 5 == 0)
            {
                yield return null;
            }
        }

        // Clean up after lifetime
        yield return new WaitForSeconds(confettiLifetime);
        ClearConfetti();
    }

    public void ClearConfetti()
    {
        foreach (var piece in activeConfetti)
        {
            if (piece != null && piece.gameObject != null)
            {
                Destroy(piece.gameObject);
            }
        }
        activeConfetti.Clear();
    }
}

public class ConfettiPiece : MonoBehaviour
{
    private Vector2 velocity;
    private float gravity;
    private float rotationSpeed;
    private float lifetime;
    private float spawnTime;
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    public void Initialize(Vector2 vel, float grav, float rotSpeed, float life)
    {
        velocity = vel;
        gravity = grav;
        rotationSpeed = rotSpeed;
        lifetime = life;
        spawnTime = Time.time;
    }

    private void Update()
    {
        if (rectTransform == null) return;

        // Apply velocity
        rectTransform.anchoredPosition += velocity * Time.deltaTime;

        // Apply gravity
        velocity.y -= gravity * Time.deltaTime;

        // Apply rotation
        rectTransform.Rotate(0, 0, rotationSpeed * Time.deltaTime);

        // Fade out near end of lifetime
        float age = Time.time - spawnTime;
        if (age > lifetime * 0.7f)
        {
            float fadeProgress = (age - lifetime * 0.7f) / (lifetime * 0.3f);
            canvasGroup.alpha = 1f - fadeProgress;
        }
    }
}
