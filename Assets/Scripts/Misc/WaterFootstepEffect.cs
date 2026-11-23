
using UnityEngine;

public class WaterFootstepEffect : MonoBehaviour
{
    [Header("Animation")]
    //public Texture2D[] textures;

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

        //_material.SetTexture("_MainTex", textures[Random.Range(0, textures.Length)]);

        transform.localScale = Vector3.one * CustomRandom.Range(startSize * 0.7f, startSize * 1.0f);
        transform.localEulerAngles += Vector3.up * CustomRandom.Rotation(0f, 360.0f, 20.0f);

        UpdateAlpha(CustomRandom.Range(startAlpha * 0.7f, startAlpha * 1.0f));
    }

    void Update()
    {
        _timer += Time.deltaTime;

        float progress = Mathf.Clamp01(_timer / lifetime);

        float size = Mathf.Lerp(transform.localScale.x, endSize, progress);
        float alpha = Mathf.Lerp(_color.a, endAlpha, progress);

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
