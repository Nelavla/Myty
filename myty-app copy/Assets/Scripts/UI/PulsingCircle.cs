using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Creates a pulsating circle effect around a player location marker.
/// Attach to a child Image of the player marker.
/// </summary>
public class PulsingCircle : MonoBehaviour
{
    [Header("Animation Settings")]
    [SerializeField] private float minScale = 0.5f;
    [SerializeField] private float maxScale = 2f;
    [SerializeField] private float pulseDuration = 1.5f;

    [Header("Fade Settings")]
    [SerializeField] private float startAlpha = 0.6f;
    [SerializeField] private float endAlpha = 0f;

    [Header("Color")]
    [SerializeField] private Color pulseColor = new Color(0.2f, 0.5f, 1f, 1f);

    private Image _image;
    private RectTransform _rectTransform;
    private float _timer;

    private void Awake()
    {
        _image = GetComponent<Image>();
        _rectTransform = GetComponent<RectTransform>();

        if (_image != null)
        {
            _image.color = pulseColor;
            // Don't block clicks on markers underneath
            _image.raycastTarget = false;
        }
    }

    private void Update()
    {
        _timer += Time.deltaTime;

        // Calculate progress (0 to 1)
        float progress = (_timer % pulseDuration) / pulseDuration;

        // Scale: eases out for natural feel
        float scale = Mathf.Lerp(minScale, maxScale, EaseOutQuad(progress));
        _rectTransform.localScale = new Vector3(scale, scale, 1f);

        // Alpha: fade out as it expands
        float alpha = Mathf.Lerp(startAlpha, endAlpha, progress);
        if (_image != null)
        {
            Color c = pulseColor;
            c.a = alpha;
            _image.color = c;
        }
    }

    private float EaseOutQuad(float t)
    {
        return 1f - (1f - t) * (1f - t);
    }
}
