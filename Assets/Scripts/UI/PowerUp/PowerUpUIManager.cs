using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpUIManager : MonoBehaviour
{
    [SerializeField] private Transform _uiHolder;
    [SerializeField] private PowerUpUIElement _uiElementPrefab;
    [SerializeField] private TMPro.TMP_Text _heading;

    private readonly Dictionary<PowerUpConfig, PowerUpUIElement> _activeElements = new();
    private Coroutine _subscribeRoutine;
    private bool _subscribed;

    private void OnEnable()
    {
        if (!TrySubscribe())
        {
            _subscribeRoutine = StartCoroutine(SubscribeWhenControllerReady());
        }
    }

    private void OnDisable()
    {
        if (_subscribeRoutine != null)
        {
            StopCoroutine(_subscribeRoutine);
            _subscribeRoutine = null;
        }

        Unsubscribe();
        foreach (var element in _activeElements.Values)
            Destroy(element.gameObject);
        _activeElements.Clear();
    }

    private IEnumerator SubscribeWhenControllerReady()
    {
        yield return new WaitUntil(() => PowerUpController.HasInstance);
        _subscribeRoutine = null;
        TrySubscribe();
    }

    private bool TrySubscribe()
    {
        if (_subscribed) return true;

        var controller = PowerUpController.TryGetInstance();
        if (controller is null) return false;

        controller.OnPowerUpActivated += HandleActivated;
        controller.OnPowerUpDeactivated += HandleDeactivated;
        _subscribed = true;
        foreach (var config in controller.ActiveConfigs)
            HandleActivated(config);
        UpdateHeading();
        return true;
    }

    private void Unsubscribe()
    {
        if (!_subscribed) return;

        var controller = PowerUpController.TryGetInstance();
        if (controller is not null)
        {
            controller.OnPowerUpActivated -= HandleActivated;
            controller.OnPowerUpDeactivated -= HandleDeactivated;
        }

        _subscribed = false;
    }

    private void HandleActivated(PowerUpConfig config)
    {
        var controller = PowerUpController.TryGetInstance();
        float duration = controller is not null ? controller.GetEffectiveDuration(config) : config.Duration;

        if (!_activeElements.TryGetValue(config, out var element))
        {
            element = Instantiate(_uiElementPrefab, _uiHolder);
            _activeElements[config] = element;
        }

        element.Initialize(config, controller, duration);
        UpdateHeading();
    }

    private void HandleDeactivated(PowerUpConfig config)
    {
        if (_activeElements.Remove(config, out var element))
        {
            Destroy(element.gameObject);
            UpdateHeading();
        }
    }

    private void UpdateHeading()
    {
        _heading.text = $"Power Ups    {_activeElements.Count}";
    }
}
