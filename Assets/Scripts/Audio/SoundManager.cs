using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Header("Audio Clips")]
    [SerializeField] private AudioClip background;
    [SerializeField] private AudioClip hitButtonShootEffect;
    [SerializeField] private AudioClip bulletHitEffect;
    [SerializeField] private AudioClip endGameEffect;
    [SerializeField] private AudioClip continueButtonEffect;
    [SerializeField] private AudioClip addMoneyEffect;

    [Header("Volume")]
    [Range(0f, 1f)]
    [SerializeField] private float backgroundVolume = 1f;
    [Range(0f, 1f)]
    [SerializeField] private float effectVolume = 1f;

    private AudioSource backgroundSource;
    private AudioSource effectSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        CreateAudioSources();
    }

    private void Start()
    {
        PlayBackground();
    }

    public void PlayBackground()
    {
        if (background == null || backgroundSource == null)
        {
            return;
        }

        if (backgroundSource.clip == background && backgroundSource.isPlaying)
        {
            return;
        }

        backgroundSource.clip = background;
        backgroundSource.volume = backgroundVolume;
        backgroundSource.loop = true;
        backgroundSource.Play();
    }

    public void StopBackground()
    {
        if (backgroundSource != null)
        {
            backgroundSource.Stop();
        }
    }

    public void PlayHitButtonShootEffect()
    {
        PlayEffect(hitButtonShootEffect);
    }

    public void PlayBulletHitEffect()
    {
        PlayEffect(bulletHitEffect);
    }

    public void PlayEndGameEffect()
    {
        PlayEffect(endGameEffect);
    }

    public void PlayContinueButtonEffect()
    {
        PlayEffect(continueButtonEffect);
    }

    public void PlayAddMoneyEffect()
    {
        PlayEffect(addMoneyEffect);
    }    

    private void PlayEffect(AudioClip clip)
    {
        if (clip != null && effectSource != null)
        {
            effectSource.PlayOneShot(clip, effectVolume);
        }
    }

    private void CreateAudioSources()
    {
        backgroundSource = gameObject.AddComponent<AudioSource>();
        backgroundSource.playOnAwake = false;
        backgroundSource.loop = true;
        backgroundSource.spatialBlend = 0f;

        effectSource = gameObject.AddComponent<AudioSource>();
        effectSource.playOnAwake = false;
        effectSource.loop = false;
        effectSource.spatialBlend = 0f;
    }
}
