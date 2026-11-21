using UnityEngine;
using UnityEngine.UI;
using System.Collections;

[RequireComponent(typeof(Image))]
public class FadeOverlayUiLayer : MonoBehaviour
{
    private Image _image;
    public float duration = 0.5f;

    private Coroutine _fadeRoutine;

    private bool _isFirstStart = true;

    public IEnumerator FadeOut()
    {
        _image.raycastTarget = true;
        if (!_isFirstStart)
        {
            yield return Fade(0f, 1f);
        }
        else
        {
            _isFirstStart = false;
            yield return Fade(1f, 1f);
        }
    }

    public IEnumerator FadeIn()
    {
        //_image.raycastTarget = false;
        yield return Fade(1f, 0f);
    }

    private IEnumerator Fade(float from, float to)
    {
        if (_fadeRoutine != null)
            StopCoroutine(_fadeRoutine);

        float time = 0f;
        Color color = _image.color;
        color.a = from;
        _image.color = color;

        while (time < duration)
        {
            time += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(time / duration);
            color.a = Mathf.Lerp(from, to, t);
            _image.color = color;

            yield return null;
        }

        color.a = to;
        if (to <= 0.5f)
        {
            _image.raycastTarget = false;
        }
        _image.color = color;
    }

    void Awake()
    {
        _image = GetComponent<Image>();
    }


    void Update()
    {

    }
}
