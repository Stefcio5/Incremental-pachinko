using System.Collections;
using System.Text;
using BreakInfinity;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PowerUpUIElement : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _multiplierText;
    [SerializeField] private TextMeshProUGUI _timerText;
    [SerializeField] private Image _fillImage;

    private PowerUpConfig _config;
    private PowerUpController _controller;
    private float _duration;
    private Coroutine _updateRoutine;

    public void Initialize(PowerUpConfig config, PowerUpController controller, float duration)
    {
        _config = config;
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
            _timerText.text = remaining.ToString("F1") + "s";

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

    private void OnDestroy()
    {
        if (_updateRoutine != null) StopCoroutine(_updateRoutine);
    }
}
