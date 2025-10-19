using UnityEngine;

public class AutoDestroyMultiplier : MonoBehaviour
{
    public float lifespan = 5f; // Time in seconds before the multiplier is destroyed
    // Start is called before the first frame update
    void Start()
    {
        Invoke("SelfDestruct", lifespan);
    }

    void SelfDestruct()
    {
        gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
