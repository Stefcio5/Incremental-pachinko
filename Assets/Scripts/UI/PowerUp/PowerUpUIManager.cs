using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpUIManager : MonoBehaviour
{
    [SerializeField] private Transform _uiHolder;
    [SerializeField] private PowerUpUIElement _uiElementPrefab;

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

        if (!_activeElements.TryGetValue(config, out var element) || element is null)
        {
            element = Instantiate(_uiElementPrefab, _uiHolder);
            _activeElements[config] = element;
        }

        element.Initialize(config, controller, duration);
    }

    private void HandleDeactivated(PowerUpConfig config)
    {
        if (_activeElements.TryGetValue(config, out var element))
        {
            Destroy(element.gameObject);
            _activeElements.Remove(config);
        }
    }

    private void OnDestroy()
    {
        foreach (var kvp in _activeElements)
        {
            if (kvp.Value != null) Destroy(kvp.Value.gameObject);
        }
        _activeElements.Clear();
    }
}
