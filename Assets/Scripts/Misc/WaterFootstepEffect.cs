
using UnityEngine;

public class WaterFootstepEffect : MonoBehaviour
{
    [Header("Animation")]
    public float lifetime = 0.6f;

    public float startSize = 0.2f;
    public float endSize = 1.0f;

    public float startAlpha = 0.7f;
    public float endAlpha = 0.0f;

    private Material _material;
    private Color _color;
    private float _timer = 0f;

    void Start()
    {
        Renderer renderer = GetComponent<Renderer>();

        _material = renderer.material;
        _color = _material.color;

        transform.localScale = Vector3.one * startSize;
        UpdateAlpha(startAlpha);
    }

    void Update()
    {
        _timer += Time.deltaTime;

        float progress = Mathf.Clamp01(_timer / lifetime);

        float size = Mathf.Lerp(startSize, endSize, progress);
        float alpha = Mathf.Lerp(startAlpha, endAlpha, progress);

        transform.localScale = Vector3.one * size;

        UpdateAlpha(alpha);

        if (progress >= 1f)
        {
            Destroy(gameObject);
        }
    }

    private void UpdateAlpha(float alpha)
    {
        _color.a = alpha;
        _material.color = _color;
    }
}
