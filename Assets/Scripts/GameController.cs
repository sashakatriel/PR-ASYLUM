using UnityEngine;

using System.IO;

public class GameController : MonoBehaviour
{

    public UiController uiController;
    public GameObject playerPrefab;
    public PlayerController playerController;

    public GameState gameState = new GameState();

    //public TorchFlashlightItem torchFlashlightItem;
    //public SewerKeyItem sewerKeyItem;
    //public GateKeyItem gateKeyItem;

    //public SewerHatchDoor sewerHatchDoor;
    //public VentialiomDoor ventilationDoor;
    //public GateDoor gateDoor;

    public GameObject savableObjectPrefab;
    public SavableObject savableObject;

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

    public void SaveGame(string saveName = "save")
    {
        if (playerController == null) return;

        string directory = "Saves";

        if (!Directory.Exists(directory))
            Directory.CreateDirectory(directory);

        string timestamp = System.DateTime.Now.ToString("yyyy-MM-dd_HH-mm-ss");

        string filename = $"{saveName}_{timestamp}.save";
        string path = Path.Combine(directory, filename);

        gameState.health = playerController.health;
        gameState.spawnPoint = playerController.transform.position;
        gameState.spawnLookAngles = playerController.GetMainCamera().transform.eulerAngles;
        gameState.isCrouching = playerController.IsCrouching();
        gameState.torchFlashlightIsOn = playerController.FlashlightIsOn();

        string json = JsonUtility.ToJson(gameState, true);

        File.WriteAllText(path, json);

        uiController.ShowInfo("ИГРА СОХРАНЕНА");
    }

    public GameState LoadGame(string filename)
    {
        string path = filename;

        if (!File.Exists(path))
        {
            uiController.ShowInfo("Путь не найден: " + path);
            return null;
        }

        string json = File.ReadAllText(path);

        var gameState = JsonUtility.FromJson<GameState>(json);

        uiController.ShowInfo("ИГРА ЗАГРУЖЕНА");

        return gameState;
    }

    public void StartGame(GameState gameState)
    {
        CleanupScene();

        this.gameState = gameState;



        var playerGo = GameObject.Instantiate(playerPrefab, gameState.spawnPoint, Quaternion.identity);
        playerController = playerGo.GetComponent<PlayerController>();

        playerController.canControl = true;
        playerController.mouseLook = true;

        if (savableObject)
        {
            Destroy(savableObject.gameObject);
        }

        savableObject = GameObject.Instantiate(savableObjectPrefab).GetComponent<SavableObject>();

        savableObject.Initialize();
        /*torchFlashlightItem.Initialize();
        sewerKeyItem.Initialize();
        gateKeyItem.Initialize();

        ventilationDoor.Initialize();
        sewerHatchDoor.Initialize();*/
        //gateDoor.Initialize();

    }

    public void CleanupScene()
    {
        if (playerController) Destroy(playerController.gameObject);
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

            Destroy(audioSource.gameObject, audioSource.clip.length / Mathf.Abs(audioSource.pitch)); // только 1 раз воспроизводим и уничтожаем

            //audioSource.PlayOneShot(audioClipEffect.audioClip);
        }
    }
}
