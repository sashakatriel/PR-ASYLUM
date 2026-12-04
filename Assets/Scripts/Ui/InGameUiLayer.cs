using UnityEngine;
using UnityEngine.UI;

using TMPro;

using System.Collections;

public class InGameUiLayer : IUiLayer
{
    [Header("Vignette")]
    public Image vignetteImage;

    private Coroutine _vignetteCoroutine;

    [Header("Torch")]
    public Sprite torchDefaultSprite;
    public Sprite torchFlashlightSprite;
    public Image torchImage;

    private Coroutine _torchFadeCoroutine;

    [Header("Pose")]
    public Sprite standingPoseSprite;
    public Sprite crouchingPoseSprite;
    public Image poseImage;

    private Coroutine _poseFadeCoroutine;

    [Header("Health")]
    public Color damageColor = new Color(0.7f, 0.4f, 0.4f, 0.7f);
    public Image healthbarImage;
    public TMP_Text healthLabel;

    private Coroutine _healthCoroutine;
    private Color _defaultHealthColor;

    [Header("Action")]
    public GameObject actionStatusBar;
    public TMP_Text actionLabel;

    [Header("Dialogue")]
    public GameObject dialogBar;
    public float dialogShowTime = 1.111f;
    public TMP_Text dialogLabel;

    private Coroutine _dialogCoroutine;

    [Header("ImageNote")]
    public GameObject imageNoteScreen;
    public RawImage imageNote;
    public string dialogMessage = "";


    [Header("Settings")]
    public float iconFadeDuration = 0.333f;
    public float iconBaseAlpha = 0.7f;
    public float vignetteBaseAlpha = 0.333f;

    public GameObject inGameMenu;
    public GameObject mainScreen;
    public GameObject deathScreen;
    public GameObject gameEndScreen;

    [Header("Music")]
    public AudioSource backgroundAudioSource;
    public AudioSource winnerAudioSource;

    public void ShowImageNote(Texture2D texture, string dialogMessage = "")
    {
        if (!texture) return;
        imageNoteScreen.SetActive(true);
        mainScreen.SetActive(false);

        imageNote.texture = texture;
        this.dialogMessage = dialogMessage;

        gameController.playerController.canControl = false;
        gameController.playerController.mouseLook = false;
    }

    public void HideImageNote()
    {
        imageNoteScreen.SetActive(false);
        mainScreen.SetActive(true);

        if (dialogMessage != "")
        {
            ShowDialog(dialogMessage);
        }

        imageNote.texture = null;
        dialogMessage = "";

        gameController.playerController.canControl = true;
        gameController.playerController.mouseLook = true;
    }

    public void UpdateActionStatusBar(string action = "", bool enabled = false)
    {
        if (enabled)
        {
            if (!actionStatusBar.activeSelf)
            {
                actionStatusBar.SetActive(true);
                actionLabel.text = action;
            }
        }
        else
        {
            if (actionStatusBar.activeSelf)
            {
                actionStatusBar.SetActive(false);
                actionLabel.text = "";
            }
        }
    }

    public void ShowDialog(string text)
    {
        if (!gameObject.activeSelf)
            return;

        dialogLabel.text = text;

        if (_dialogCoroutine != null)
            StopCoroutine(_dialogCoroutine);

        _dialogCoroutine = StartCoroutine(
            UpdateDialogCoroutine()
        );
    }

    private IEnumerator UpdateDialogCoroutine()
    {
        float elapsed = 0f;

        dialogBar.SetActive(true);

        Color transparent = Color.white;
        transparent.a = 0;

        while (elapsed < iconFadeDuration)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / (iconFadeDuration);

            dialogLabel.color = Color.Lerp(
                transparent,
                Color.white,
                t
            );

            yield return null;
        }

        elapsed = -dialogShowTime;

        while (elapsed < iconFadeDuration)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / (iconFadeDuration);

            dialogLabel.color = Color.Lerp(
                Color.white,
                transparent,
                t
            );

            yield return null;
        }

        dialogLabel.color = transparent;
        dialogLabel.text = "";
        dialogBar.SetActive(false);
        _dialogCoroutine = null;
    }

    private float CurrentVignetteAlpha()
    {
        float alpha = Mathf.Lerp(
            vignetteBaseAlpha,
            0f,
            Mathf.Clamp01(Mathf.Max(gameController.playerController.health, 0.001f) / 100.0f)
        );

        //Debug.Log(alpha);

        return alpha;
    }

    public void TakeDamage()
    {
        if (!gameObject.activeSelf)
            return;

        if (_vignetteCoroutine != null)
            StopCoroutine(_vignetteCoroutine);

        _vignetteCoroutine = StartCoroutine(
            UpdateVignetteCoroutine()
        );
    }

    private IEnumerator UpdateVignetteCoroutine()
    {
        float baseAlpha = CurrentVignetteAlpha();
        float damageAlpha = Mathf.Clamp01(baseAlpha + 0.25f);

        float timer = 0f;

        while (timer < iconFadeDuration)
        {
            timer += Time.deltaTime;

            Color color = vignetteImage.color;
            color.a = Mathf.Lerp(
                baseAlpha,
                damageAlpha,
                Mathf.Clamp01(timer / iconFadeDuration)
            );

            vignetteImage.color = color;

            yield return null;
        }

        timer = 0f;

        while (timer < iconFadeDuration)
        {
            timer += Time.deltaTime;

            Color color = vignetteImage.color;
            color.a = Mathf.Lerp(
                damageAlpha,
                baseAlpha,
                Mathf.Clamp01(timer / iconFadeDuration)
            );

            vignetteImage.color = color;

            yield return null;
        }

        Color finalColor = vignetteImage.color;
        finalColor.a = baseAlpha;
        vignetteImage.color = finalColor;

        _vignetteCoroutine = null;
    }

    public void UpdateHealth(float health)
    {
        if (!gameObject.activeSelf) return;

        healthLabel.text = ((int)health).ToString();

        if (_vignetteCoroutine == null)
        {
            Color color = vignetteImage.color;
            color.a = CurrentVignetteAlpha();
            vignetteImage.color = color;
        }

        if (health < 1.0f)
        {
            ShowDeathScreen();
        }

        if (_healthCoroutine != null)
            StopCoroutine(_healthCoroutine);

        _healthCoroutine = StartCoroutine(
            UpdateHealthCoroutine()
        );
    }

    private IEnumerator UpdateHealthCoroutine()
    {
        float elapsed = 0f;

        // Переход к красному
        while (elapsed < iconFadeDuration)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / (iconFadeDuration);

            healthbarImage.color = Color.Lerp(
                _defaultHealthColor,
                damageColor,
                t
            );

            yield return null;
        }

        elapsed = 0f;

        // Возвращение исходного цвета
        while (elapsed < iconFadeDuration)
        {
            elapsed += Time.deltaTime;

            float t = elapsed / (iconFadeDuration);

            healthbarImage.color = Color.Lerp(
                damageColor,
                _defaultHealthColor,
                t
            );

            yield return null;
        }

        healthbarImage.color = _defaultHealthColor;

        _healthCoroutine = null;
    }

    public void ShowDeathScreen()
    {
        if (!gameObject.activeSelf) return;

        Cursor.lockState = CursorLockMode.None;
        deathScreen.SetActive(true);
        mainScreen.SetActive(false);
        imageNoteScreen.SetActive(false);

        gameController.playerController.mouseLook = false;
        gameController.playerController.canControl = false;
    }

    public void ShowGameEndScreen()
    {
        if (!gameObject.activeSelf) return;

        Cursor.lockState = CursorLockMode.None;
        gameEndScreen.SetActive(true);
        mainScreen.SetActive(false);
        imageNoteScreen.SetActive(false);

        gameController.playerController.mouseLook = false;
        gameController.playerController.canControl = false;

        winnerAudioSource.Play();
        backgroundAudioSource.Stop();
    }

    public void UpdatePoseStatusBar(bool isStanding)
    {
        if (!gameObject.activeSelf) return;

        //Debug.Log(isStanding);
        poseImage.sprite = isStanding ? standingPoseSprite : crouchingPoseSprite;

        if (_poseFadeCoroutine != null)
            StopCoroutine(_poseFadeCoroutine);

        _poseFadeCoroutine = StartCoroutine(
            UpdatePoseStatusBarCoroutine(isStanding)
        );
    }

    private IEnumerator UpdatePoseStatusBarCoroutine(bool isStanding)
    {
        float startAlpha = poseImage.color.a;
        float targetAlpha = isStanding ? 0f : iconBaseAlpha;

        float timer = 0f;

        while (timer < iconFadeDuration)
        {
            timer += Time.deltaTime;

            Color color = poseImage.color;
            color.a = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                Mathf.Clamp01(timer / iconFadeDuration)
            );

            poseImage.color = color;

            yield return null;
        }

        Color finalColor = poseImage.color;
        finalColor.a = targetAlpha;
        poseImage.color = finalColor;

        _poseFadeCoroutine = null;
    }

    public void UpdateTorchStatusBar(bool isOn)
    {
        if (!gameObject.activeSelf) return;

        torchImage.sprite = isOn ? torchFlashlightSprite : torchDefaultSprite;

        if (_torchFadeCoroutine != null)
            StopCoroutine(_torchFadeCoroutine);

        _torchFadeCoroutine = StartCoroutine(
            UpdateTorchStatusBarCoroutine(isOn)
        );
    }

    private IEnumerator UpdateTorchStatusBarCoroutine(bool isOn)
    {
        float startAlpha = torchImage.color.a;
        float targetAlpha = isOn ? iconBaseAlpha : 0f;

        float timer = 0f;

        while (timer < iconFadeDuration)
        {
            timer += Time.deltaTime;

            Color color = torchImage.color;
            color.a = Mathf.Lerp(
                startAlpha,
                targetAlpha,
                Mathf.Clamp01(timer / iconFadeDuration)
            );

            torchImage.color = color;

            yield return null;
        }

        Color finalColor = torchImage.color;
        finalColor.a = targetAlpha;
        torchImage.color = finalColor;

        _torchFadeCoroutine = null;
    }

    public override void Show()
    {
        base.Show();

        UpdatePoseStatusBar(!gameController.playerController.IsCrouching());
        UpdateTorchStatusBar(gameController.playerController.FlashlightIsOn());
        UpdateHealth(gameController.playerController.health);

        imageNoteScreen.SetActive(false);

        actionStatusBar.SetActive(false);
        actionLabel.text = "";

        dialogBar.SetActive(false);
        dialogLabel.text = "";

        HideInGameMenu();
        deathScreen.SetActive(false);
        gameEndScreen.SetActive(false);
        mainScreen.SetActive(true);

        winnerAudioSource.Stop();
        backgroundAudioSource.Play();

        //gameController.musicBackground.Play();
    }

    public override void Hide()
    {
        base.Hide();
        //gameController.musicBackground.Stop();
    }

    void Awake()
    {
        _defaultHealthColor = healthbarImage.color;
    }

    void Start()
    {

    }


    public void ToggleInGameMenu()
    {
        if (inGameMenu.activeSelf)
        {
            HideInGameMenu();
        }
        else
        {
            ShowInGameMenu();
        }
    }

    public void ShowInGameMenu()
    {
        inGameMenu.SetActive(true);
        Cursor.lockState = CursorLockMode.None;
        gameController.playerController.mouseLook = false;
        gameController.playerController.canControl = false;
    }

    public void HideInGameMenu()
    {
        inGameMenu.SetActive(false);
        Cursor.lockState = CursorLockMode.Locked;
        gameController.playerController.mouseLook = true;
        gameController.playerController.canControl = true;
    }

    public void OnResumeButtonClick()
    {
        HideInGameMenu();
    }

    public void OnSaveGameButtonClick()
    {
        //uiController.ShowLayer(uiController.mainMenuUiLayer);
        gameController.SaveGame();
        HideInGameMenu();
    }

    public void OnLoadGameButtonClick()
    {
        uiController.ShowLayer(uiController.loadGameLayer, true);
    }

    public void OnToMainMenuButtonClick()
    {
        gameController.CleanupScene();
        uiController.ShowLayer(uiController.mainMenuUiLayer);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!imageNoteScreen.activeSelf)
            {
                ToggleInGameMenu();
            }
            else
            {
                HideImageNote();
            }
        }
    }
}
