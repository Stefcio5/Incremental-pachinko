using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpUIManager : MonoBehaviour
{
    [SerializeField] private Transform _uiHolder;
    [SerializeField] private PowerUpUIElement _uiElementPrefab;
    [SerializeField] private TMPro.TMP_Text _heading;

    private readonly Dictionary<PowerUpConfig, PowerUpUIElement> _activeElements = new();
    private readonly Queue<PowerUpUIElement> _freeSlots = new();
    private Coroutine _subscribeRoutine;
    private bool _subscribed;

    private void Awake()
    {
        for (int i = 0; i < 2; i++)
        {
            var slot = Instantiate(_uiElementPrefab, _uiHolder);
            slot.ShowEmpty();
            _freeSlots.Enqueue(slot);
        }
    }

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
            element = _freeSlots.Count > 0 ? _freeSlots.Dequeue() : Instantiate(_uiElementPrefab, _uiHolder);
            element.transform.SetSiblingIndex(_activeElements.Count);
            _activeElements[config] = element;
        }

        element.Initialize(config, controller, duration);
        _heading.text = $"POWER-UPS    {_activeElements.Count} / 2";
    }

    private void HandleDeactivated(PowerUpConfig config)
    {
        if (_activeElements.TryGetValue(config, out var element))
        {
            element.ShowEmpty();
            element.transform.SetAsLastSibling();
            _freeSlots.Enqueue(element);
            _activeElements.Remove(config);
            _heading.text = $"POWER-UPS    {_activeElements.Count} / 2";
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
