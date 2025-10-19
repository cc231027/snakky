using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [HideInInspector] public PlayerDirection direction;        // Current movement direction
    [HideInInspector] public float step_Lenght = 0.2f;         // Step size per movement
    [HideInInspector] public float movement_Frequency = 0.1f;  // Time between moves

    private float counter;                                     // Timer for movement
    private bool move;                                         // Flag to trigger move

    [SerializeField] private GameObject tailPrefab;            // Prefab for new tail parts

    private List<Vector3> delta_Position;                      // Movement vectors (L, U, R, D)
    private List<Rigidbody> nodes;                             // Snake body segments
    private Rigidbody main_Body;                               // Root body
    private Rigidbody head_Body;                               // Snake head
    private Transform tr;                                      // Cached transform
    private bool create_Node_At_Tail;                          // True when fruit is eaten

    void Start()
    {
        tr = transform;
        main_Body = GetComponent<Rigidbody>();

        InitSnakeNodes();  // Setup initial snake nodes (3 segments)
        InitPlayer();      // Place them based on random starting direction

        // Predefined movement offsets for each direction
        delta_Position = new List<Vector3>()
        {
            new Vector3(-step_Lenght, 0f),      // LEFT
            new Vector3(0f, step_Lenght, 0f),   // UP
            new Vector3(step_Lenght, 0f, 0f),   // RIGHT
            new Vector3(0f, -step_Lenght, 0f)   // DOWN
        };
    }

    void Update()
    {
        CheckMovementFrequency(); // Decide when to move
    }

    void FixedUpdate()
    {
        if (move)
        {
            move = false;
            Move();              // Execute movement
        }
    }

    // Load initial nodes (head and 2 body parts)
    void InitSnakeNodes()
    {
        nodes = new List<Rigidbody>();
        nodes.Add(tr.GetChild(0).GetComponent<Rigidbody>());
        nodes.Add(tr.GetChild(1).GetComponent<Rigidbody>());
        nodes.Add(tr.GetChild(2).GetComponent<Rigidbody>());
        head_Body = nodes[0];
    }

    // Randomize snake’s starting direction
    void SetDirectionRandom()
    {
        int dirRandom = Random.Range(0, (int)PlayerDirection.COUNT);
        direction = (PlayerDirection)dirRandom;
    }

    // Position the initial body parts based on starting direction
    void InitPlayer()
    {
        SetDirectionRandom();
        switch (direction)
        {
            case PlayerDirection.RIGHT:
                nodes[1].position = nodes[0].position - new Vector3(Metrics.NODE, 0f, 0f);
                nodes[2].position = nodes[0].position - new Vector3(Metrics.NODE * 2f, 0f, 0f);
                // Initialize player for rightward movement
                break;
            case PlayerDirection.LEFT:
                nodes[1].position = nodes[0].position + new Vector3(Metrics.NODE, 0f, 0f);
                nodes[2].position = nodes[0].position + new Vector3(Metrics.NODE * 2f, 0f, 0f);
                // Initialize player for leftward movement
                break;
            case PlayerDirection.UP:
                nodes[1].position = nodes[0].position - new Vector3(0f, Metrics.NODE, 0f);
                nodes[2].position = nodes[0].position - new Vector3(0f, Metrics.NODE * 2f, 0f);
                // Initialize player for upward movement
                break;
            case PlayerDirection.DOWN:
                nodes[1].position = nodes[0].position + new Vector3(0f, Metrics.NODE, 0f);
                nodes[2].position = nodes[0].position + new Vector3(0f, Metrics.NODE * 2f, 0f);
                // Initialize player for downward movement
                break;
        }
    }

    // Handles snake movement and tail following
    void Move()
    {
        Vector3 dPosition = delta_Position[(int)direction];
        Vector3 parentPos = head_Body.position;
        Vector3 prevPosition;

        // Move the head
        main_Body.position += dPosition;
        head_Body.MovePosition(head_Body.position + dPosition);

        // Shift each body part into the position of the one in front
        for (int i = 1; i < nodes.Count; i++)
        {
            prevPosition = nodes[i].position;
            nodes[i].position = parentPos;
            parentPos = prevPosition;
        }

        // Grow snake when fruit is eaten
        if (create_Node_At_Tail)
        {
            create_Node_At_Tail = false;
            GameObject newNode = Instantiate(tailPrefab, nodes[nodes.Count - 1].position, Quaternion.identity);
            newNode.tag = Tags.TAIL;
            newNode.transform.SetParent(transform, true);
            nodes.Add(newNode.GetComponent<Rigidbody>());
        }
    }

    // Trigger movement based on frequency timer
    void CheckMovementFrequency()
    {
        counter += Time.deltaTime;
        if (counter >= movement_Frequency)
        {
            counter = 0f;
            move = true;
        }
    }

    // Update snake’s direction, prevent reversing
    public void SetInputDirection(PlayerDirection dir)
    {
        if ((direction == PlayerDirection.UP && dir == PlayerDirection.DOWN) ||
            (direction == PlayerDirection.DOWN && dir == PlayerDirection.UP) ||
            (direction == PlayerDirection.LEFT && dir == PlayerDirection.RIGHT) ||
            (direction == PlayerDirection.RIGHT && dir == PlayerDirection.LEFT))
        {
            return; // Ignore reverse moves
        }
        direction = dir;
    }

    public void ForceMove()
    {
        counter = 0f;
        move = false;
        Move();
    }

    // Handle collisions with fruits, bombs, walls, tail, multiplier
    void OnTriggerEnter(Collider target)
    {
        if (target.tag == Tags.FRUIT)
        {
            target.gameObject.SetActive(false);
            create_Node_At_Tail = true;                 // Grow tail
            GameManager.Instance.IncreaseScore();       // Add score
            AudioManager.Instance.PlayPickUpSound();    // Play sound
        }

        if (target.tag == Tags.WALL || target.tag == Tags.BOMB || target.tag == Tags.TAIL)
        {
            print("Player hit a wall, bomb, or tail!");
            StartCoroutine(PlayDeathSoundThenPause());
        }

        if (target.tag == Tags.MULTIPLIER)
        {
            target.gameObject.SetActive(false);
            GameManager.Instance.ActivateScoreMultiplier(); // Activate multiplier
            AudioManager.Instance.PlayPowerUpSound();       // Play power-up sound
        }
    }

    // Play death sound, wait a bit, then go to GameOver scene
    IEnumerator PlayDeathSoundThenPause()
    {
        AudioManager.Instance.PlayDeadSound();
        GameManager.Instance.FinalScore = GameManager.Instance.scoreCount;
        yield return new WaitForSecondsRealtime(1.2f); 
        Time.timeScale = 1f;
        SceneManager.LoadScene("GameOver");
    }
}

