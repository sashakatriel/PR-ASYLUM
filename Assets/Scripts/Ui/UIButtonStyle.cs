using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Button))]
public class UIButtonStyle : MonoBehaviour,
    IPointerEnterHandler,
    IPointerExitHandler,
    IPointerDownHandler,
    IPointerUpHandler,
    ISelectHandler,
    IDeselectHandler,
    IPointerClickHandler
{
    //private AudioSource _audioSource = null;

    public GameController gameController;

    /*[System.Serializable]
    public class AudioClipEffect
    {
        public AudioClip audioClip = null;
        public float volume = 1.0f;
        public float pitch = 1.0f;
    }*/

    [Header("Highlighted Audio Effect")]
    public AudioClipEffect highlighted_clip;
    [Header("Click Audio Effect")]
    public AudioClipEffect click_clip;

    public TMP_Text targetText;

    [System.Serializable]
    public class TextStyle
    {
        public Color color = Color.white;

        public float fontSize = 24f;

        public FontStyles fontStyle = FontStyles.Normal;

        public bool underline = false;
    }

    [Header("Normal Style")]
    public TextStyle normal;

    [Header("Highlighted Style")]
    public TextStyle highlighted;

    [Header("Pressed Style")]
    public TextStyle pressed;

    [Header("Selected Style")]
    public TextStyle selected;

    [Header("Disabled Style")]
    public TextStyle disabled;

    public bool resetSelectedOnMouseExit = true;

    private Button _button;
    private TextStyle _currentStyle;

    private enum State
    {
        Normal,
        Highlighted,
        Pressed,
        Selected,
        Disabled
    }

    private State _state = State.Normal;



    private void Start()
    {
        gameController = FindAnyObjectByType<GameController>();

        _button = GetComponent<Button>();
        //_audioSource = GetComponent<AudioSource>();

        if (targetText == null)
        {
            this.enabled = false;
            return;
        }

        ApplyCurrentState();
    }

    private void Update()
    {
        if (_button == null)
            return;

        if (!_button.interactable)
        {
            SetState(State.Disabled);
        }
        else if (_state == State.Disabled)
        {
            SetState(State.Normal);
        }
    }

    /*private void PlayAudioEffect(AudioClipEffect audioClipEffect)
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
    }*/

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!CanInteract()) return;

        SetState(State.Highlighted);

        if (gameController)
            gameController.PlayAudioClipEffect(highlighted_clip);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (!CanInteract()) return;

        if (_state == State.Selected && !resetSelectedOnMouseExit)
            return;

        SetState(State.Normal);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!CanInteract()) return;

        SetState(State.Pressed);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (!CanInteract()) return;

        SetState(eventData.pointerEnter == gameObject ? State.Highlighted : State.Normal);
    }

    public void OnSelect(BaseEventData eventData)
    {
        if (!CanInteract()) return;

        SetState(State.Selected);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!CanInteract()) return;
        
        if (gameController)
            gameController.PlayAudioClipEffect(click_clip);
    }

    public void OnDeselect(BaseEventData eventData)
    {
        if (!CanInteract()) return;

        SetState(
            RectTransformUtility.RectangleContainsScreenPoint(
                transform as RectTransform,
                Input.mousePosition,
                null
            ) ? State.Highlighted : State.Normal
        );
    }

    private bool CanInteract()
    {
        return _button != null && _button.interactable;
    }

    private void SetState(State newState)
    {
        if (_state == newState) return;

        _state = newState;
        ApplyCurrentState();
    }

    private void ApplyCurrentState()
    {
        if (targetText == null)
            return;

        if (_button == null)
            _button = GetComponent<Button>();

        if (_button != null && !_button.interactable)
            _state = State.Disabled;

        switch (_state)
        {
            case State.Normal:
                _currentStyle = normal;
                break;
            case State.Highlighted:
                _currentStyle = highlighted;
                break;
            case State.Pressed:
                _currentStyle = pressed;
                break;
            case State.Selected:
                _currentStyle = selected;
                break;
            case State.Disabled:
                _currentStyle = disabled;
                break;
            default:
                _currentStyle = normal;
                break;
        }

        if (_currentStyle == null)
        {
            return;
        }

        targetText.color = _currentStyle.color;
        targetText.fontSize = _currentStyle.fontSize;

        targetText.fontStyle = _currentStyle.underline ?
            _currentStyle.fontStyle | FontStyles.Underline : _currentStyle.fontStyle & ~FontStyles.Underline;
    }
}
