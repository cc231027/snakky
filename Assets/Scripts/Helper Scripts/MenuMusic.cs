using UnityEngine;

public class MenuMusic : MonoBehaviour
{
    public static AudioSource Source;

    void Awake()
    {
        if (Source != null && Source.gameObject != gameObject)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);

        Source = GetComponent<AudioSource>();
        if (Source != null && !Source.isPlaying)
        {
            Source.Play();
        }
    }

    public static void StopMusic()
    {
        if (Source != null && Source.isPlaying)
        {
            Source.Stop();
        }
    }

    public static void PlayMusic()
    {
        if (Source != null && !Source.isPlaying)
        {
            Source.Play();
        }
    }
}