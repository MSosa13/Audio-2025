using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public AudioMixerSnapshot Combat;
    public AudioMixerSnapshot Exploration;
    public float transitionTime;

    public static AudioManager instance;

    public int enemyKilled;

    private void Start()
    {
        Exploration.TransitionTo(0f);
    }

    private void Awake()
    {
        if (instance == null) instance = this; else Destroy(gameObject);
    }
}
