using UnityEngine;

public class GameController : MonoBehaviour
{

    public UiController uiController;
    public PlayerController playerController;

    public GameState gameState = new GameState();

    //public AudioSource musicBackground;

    void Awake()
    {
        uiController = FindAnyObjectByType<UiController>();
        playerController = FindAnyObjectByType<PlayerController>();
    }

    void Start()
    {
        uiController.Initialize();
        //uiController.mainMenuUiLayer.Show();
        uiController.ShowLayer(uiController.mainMenuUiLayer);
    }

    void Update()
    {

    }

    public void StartGame()
    {
        playerController.canControl = true;
        playerController.mouseLook = true;
    }

    public void PlayAudioClipEffect(AudioClipEffect audioClipEffect)
    {
        //if (_audioSource == null) return;
        if (audioClipEffect == null) return;
        if (audioClipEffect.audioClip == null) return;

        var gameObject = new GameObject("Temporary AudioSource");
        var audioSource = gameObject.AddComponent<AudioSource>();


        if (audioSource)
        {
            audioSource.clip = audioClipEffect.audioClip;
            audioSource.volume = audioClipEffect.volume;
            audioSource.pitch = audioClipEffect.pitch;
            audioSource.spatialBlend = 0; //2d звук надо для ui по любому

            audioSource.Play();

            Destroy(audioSource, audioSource.clip.length / Mathf.Abs(audioSource.pitch)); // только 1 раз воспроизводим и уничтожаем

            //audioSource.PlayOneShot(audioClipEffect.audioClip);
        }
    }
}
