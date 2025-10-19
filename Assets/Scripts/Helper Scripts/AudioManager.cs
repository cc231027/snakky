using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;
    public AudioClip pickUp_Sound, dead_Sound, powerUp_Sound;
    // Start is called before the first frame update
    void Start()
    {
        MakeInstance();
        
    }

    void MakeInstance()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }
    public void PlayPickUpSound()
    {
        AudioSource.PlayClipAtPoint(pickUp_Sound, transform.position);
    }
    public void PlayDeadSound()
    {
        AudioSource.PlayClipAtPoint(dead_Sound, transform.position);
    }

    public void PlayPowerUpSound()
    {
        AudioSource.PlayClipAtPoint(powerUp_Sound, transform.position);
    }
}
