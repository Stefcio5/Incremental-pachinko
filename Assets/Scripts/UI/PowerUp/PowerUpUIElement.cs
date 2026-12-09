using System.Collections;
using System.Text;
using BreakInfinity;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PowerUpUIElement : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _multiplierText;
    [SerializeField] private TextMeshProUGUI _timerText;
    [SerializeField] private Image _fillImage;

    [SerializeField] private Image _track;
    [SerializeField] private Image _icon;
    [SerializeField] private Sprite _pointsIcon, _spawnIcon;
    [SerializeField] private CanvasGroup _surface;
    private static readonly Color32 Points = new(255, 206, 118, 255);
    private static readonly Color32 Spawn = new(137, 225, 203, 255);
    private static readonly Color32 Urgent = new(255, 154, 137, 255);
    private PowerUpConfig _config;
    private PowerUpController _controller;
    private float _duration;
    private Coroutine _updateRoutine;

    public void Initialize(PowerUpConfig config, PowerUpController controller, float duration)
    {
        bool entering = _config == null;
        _config = config;
        bool spawn = config.Icon == PowerUpConfig.IconType.SpawnInterval;
        Color accent = spawn ? Spawn : Points;
        _icon.sprite = spawn ? _spawnIcon : _pointsIcon;
        _icon.color = _fillImage.color = _multiplierText.color = accent;
        _icon.enabled = _track.enabled = _fillImage.enabled = true;
        _nameText.color = Color.white;
        if (entering)
        {
            _surface.DOKill();
            _surface.alpha = 0f;
            _surface.DOFade(1f, 0.16f);
        }
        _controller = controller;
        _duration = Mathf.Max(0.01f, duration);

        _nameText.text = config.Name;
        _multiplierText.text = BuildEffectSummary(config, controller);

        if (_updateRoutine != null) StopCoroutine(_updateRoutine);
        _updateRoutine = StartCoroutine(UpdateTimerRoutine());
    }

    private IEnumerator UpdateTimerRoutine()
    {
        while (true)
        {
            float remaining = GetRemainingDuration();
            bool urgent = remaining < 5f;
            _timerText.color = urgent ? (Color)Urgent : Color.white;
            _timerText.SetText(urgent ? "! {0:1}s" : "{0:1}s", remaining);

            if (_fillImage != null)
            {
                _fillImage.fillAmount = Mathf.Clamp01(remaining / _duration);
            }

            if (remaining <= 0f) break;
            yield return null;
        }

        _timerText.text = "0.0s";
        if (_fillImage != null) _fillImage.fillAmount = 0f;
    }

    private float GetRemainingDuration()
    {
        if (_controller is not null &&
            _controller.TryGetRemainingDuration(_config, out float remaining))
        {
            return remaining;
        }

        return 0f;
    }

    private static string BuildEffectSummary(PowerUpConfig config, PowerUpController controller)
    {
        if (config.Effects == null || config.Effects.Count == 0)
            return string.Empty;

        var parts = new StringBuilder();

        foreach (var effect in config.Effects)
        {
            if (parts.Length > 0) parts.Append(", ");
            BigDouble value = controller is not null ? controller.GetEffectValue(config, effect) : effect.Value;
            parts.Append(effect.ModifierType == ModifierType.Multiplicative ? "x" : "+");
            parts.Append(value);
        }

        return parts.ToString();
    }

    public void ShowEmpty()
    {
        if (_updateRoutine != null) StopCoroutine(_updateRoutine);
        _updateRoutine = null;
        _config = null;
        _surface.DOKill();
        _surface.alpha = 1f;
        _icon.enabled = _track.enabled = _fillImage.enabled = false;
        _nameText.text = "Empty slot";
        _nameText.color = new Color32(176, 190, 193, 255);
        _multiplierText.text = _timerText.text = string.Empty;
    }

    private void OnDestroy()
    {
        _surface.DOKill();
        if (_updateRoutine != null) StopCoroutine(_updateRoutine);
    }
}
