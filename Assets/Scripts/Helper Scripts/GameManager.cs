using System.Collections;
using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;                   // Singleton for global access

    public int FinalScore;                                 // Stores score at game over
    public GameObject fruit_Pickup, bomb_Pickup, multiplier_Pickup;

    // Spawn boundaries for pickups
    private float min_X = -4.25f, max_X = 4.25f;
    private float min_Y = -2.26f, max_Y = 2.26f;
    private float z_Pos = 5.8f;

    private TextMeshProUGUI score_Text;                    // UI element for displaying score
    public int scoreCount = 0;                             // Current player score

    // Multiplier power-up settings
    public bool isScoreMultiplierActive = false;           // True if multiplier is active
    private float scoreMultiplierDuration = 7f;            // Duration in seconds

    void Awake()
    {
        MakeInstance();                                    // Initialize singleton
    }

    void Start()
    {
        // Find the score text in the scene and update it
        score_Text = GameObject.Find("Score")?.GetComponent<TextMeshProUGUI>();
        if (score_Text != null)
            score_Text.text = "Score: " + scoreCount;
        else
            Debug.LogError("Score TextMeshProUGUI not found in the scene.");

        Invoke("StartSpawning", 0.5f);                     // Start spawning pickups after delay
    }

    // Singleton pattern: ensures only one GameManager exists
    void MakeInstance()
    {
        if (Instance == null)
            Instance = this;
        else if (Instance != this)
            Destroy(gameObject);
    }

    // Start spawning loop
    void StartSpawning()
    {
        StartCoroutine(SpawnPickups());
    }

    // Cancel spawning if needed
    public void CancelSpawning()
    {
        CancelInvoke("StartSpawning");
    }

    // Coroutine: spawns pickups continuously
    IEnumerator SpawnPickups()
    {
        while (true)
        {
            yield return new WaitForSeconds(Random.Range(1f, 1.5f));

            int rand = Random.Range(0, 15); // Random chance controls type

            if (rand < 10)                               // Most common: fruit
                Instantiate(fruit_Pickup, RandomPosition(), Quaternion.identity);
            else if (rand < 14)                          // Less common: bomb
                Instantiate(bomb_Pickup, RandomPosition(), Quaternion.identity);
            else                                         // Rare: multiplier
                Instantiate(multiplier_Pickup, RandomPosition(), Quaternion.identity);
        }
    }

    // Generate random position within set boundaries
    Vector3 RandomPosition()
    {
        return new Vector3(Random.Range(min_X, max_X), Random.Range(min_Y, max_Y), z_Pos);
    }

    // Increase score (multiplier gives +5 instead of +1)
    public void IncreaseScore()
    {
        int amount = isScoreMultiplierActive ? 5 : 1;
        scoreCount += amount;
        FinalScore = scoreCount;

        if (score_Text != null)
            score_Text.text = "Score: " + scoreCount;
    }

    // Activate multiplier and start countdown timer
    public void ActivateScoreMultiplier()
    {
        if (isScoreMultiplierActive) return;              // Ignore if already active

        isScoreMultiplierActive = true;
        StartCoroutine(ScoreMultiplierTimer());
    }

    // Turn multiplier off after duration
    IEnumerator ScoreMultiplierTimer()
    {
        yield return new WaitForSeconds(scoreMultiplierDuration);
        isScoreMultiplierActive = false;
    }
}
