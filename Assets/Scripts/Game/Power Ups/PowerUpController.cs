using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class PowerUpController : PersistentSingleton<PowerUpController>
{
    private const float DefaultDropChance = 0.1f;

    [SerializeField] private List<PowerUpConfig> _powerUps = new();
    [SerializeField] private PowerUpPickup _powerUpPrefab;
    [SerializeField] private PowerUpSpawnPositionFinder _spawnPositionFinder;

    [Header("Stats")]
    [Tooltip("Absolute chance (0-1) that a Ball Despawn rolls a pickup.")]
    [SerializeField] private BigDoubleSO _dropChanceStat;

    [Header("Limits")]
    [Tooltip("Safety cap on simultaneously existing pickups.")]
    [SerializeField, Min(0)] private int _maxActivePickups = 3;

    /// <summary>Active powerup modifiers keyed by config. Each config can have multiple effects.</summary>
    private readonly Dictionary<PowerUpConfig, List<(BigDoubleSO target, StatModifier modifier)>> _activePowerUps = new();
    private readonly Dictionary<PowerUpConfig, CancellationTokenSource> _durationTokens = new();
    private readonly HashSet<PowerUpPickup> _activePickups = new();

    private bool _warnedMissingDropChance;

    public event Action<PowerUpConfig> OnPowerUpActivated;
    public event Action<PowerUpConfig> OnPowerUpDeactivated;

    public int ActivePickupCount => _activePickups.Count;
    public int MaxActivePickups => _maxActivePickups;

    private void OnEnable()
    {
        var dataController = DataController.TryGetInstance();
        if (dataController != null)
        {
            dataController.OnGameReset += HandleGameReset;
        }
    }

    private void OnDisable()
    {
        var dataController = DataController.TryGetInstance();
        if (dataController != null)
        {
            dataController.OnGameReset -= HandleGameReset;
        }
    }

    /// <summary>
    /// Single entry point for the drop roll, called when a ball despawns.
    /// Returns true when a pickup was successfully instantiated.
    /// </summary>
    public bool OnBallDespawn()
    {
        if (_activePickups.Count >= _maxActivePickups) return false;
        if (UnityEngine.Random.value > GetDropChance()) return false;
        if (_powerUps.Count == 0 || _spawnPositionFinder is null || _powerUpPrefab is null) return false;

        int index = UnityEngine.Random.Range(0, _powerUps.Count);
        PowerUpConfig selectedPowerUp = _powerUps[index];
        Vector3 spawnPosition = _spawnPositionFinder.GetPowerUpSpawnPosition();
        var pickup = Instantiate(_powerUpPrefab, spawnPosition, Quaternion.Euler(0, 0, 90));
        pickup.Init(selectedPowerUp);
        RegisterPickup(pickup);

        return true;
    }

    private float GetDropChance()
    {
        if (_dropChanceStat is null)
        {
            if (!_warnedMissingDropChance)
            {
                Debug.LogWarning($"[{nameof(PowerUpController)}] {nameof(_dropChanceStat)} is not assigned; using {DefaultDropChance}.");
                _warnedMissingDropChance = true;
            }

            return DefaultDropChance;
        }

        return Mathf.Clamp01((float)_dropChanceStat.FinalValue.ToDouble());
    }

    private void RegisterPickup(PowerUpPickup pickup)
    {
        if (pickup is null) return;

        _activePickups.Add(pickup);
        pickup.Despawned += HandlePickupDespawned;
    }

    private void HandlePickupDespawned(PowerUpPickup pickup)
    {
        if (pickup is null) return;

        pickup.Despawned -= HandlePickupDespawned;
        _activePickups.Remove(pickup);
    }

    /// <summary>
    /// Activate a PowerUp, registering all its stat modifiers.
    /// If already active, the duration is refreshed.
    /// </summary>
    public void ActivatePowerUp(PowerUpConfig config)
    {
        if (config is null) return;

        if (_activePowerUps.ContainsKey(config))
        {
            RefreshDuration(config);
            OnPowerUpActivated?.Invoke(config);
            return;
        }

        var registered = new List<(BigDoubleSO target, StatModifier modifier)>();

        foreach (var effect in config.Effects)
        {
            if (effect.Target is null) continue;

            var modifier = new StatModifier(effect.ModifierType, ModifierSource.PowerUp, config.Name, effect.Value);
            effect.Target.AddModifier(modifier);
            registered.Add((effect.Target, modifier));
        }

        _activePowerUps[config] = registered;
        Debug.Log($"[PowerUpController] Activated: {config.Name}");
        OnPowerUpActivated?.Invoke(config);
        StartDurationTask(config);
    }

    private async UniTask PowerUpDurationTask(PowerUpConfig config, CancellationToken cancellationToken)
    {
        await UniTask.WaitForSeconds(config.Duration, cancellationToken: cancellationToken);
        RemovePowerUp(config);
    }

    /// <summary>Deactivate a PowerUp and unregister all its stat modifiers.</summary>
    private void RemovePowerUp(PowerUpConfig config)
    {
        if (config is null || !_activePowerUps.TryGetValue(config, out var registered)) return;

        StopDurationTask(config);

        foreach (var (target, modifier) in registered)
        {
            target.RemoveModifier(modifier);
        }

        _activePowerUps.Remove(config);
        Debug.Log($"[PowerUpController] Deactivated: {config.Name}");
        OnPowerUpDeactivated?.Invoke(config);
    }

    private void StartDurationTask(PowerUpConfig config)
    {
        StopDurationTask(config);
        var cts = new CancellationTokenSource();
        _ = PowerUpDurationTask(config, cts.Token);
        _durationTokens[config] = cts;
    }

    private void StopDurationTask(PowerUpConfig config)
    {
        if (config is null) return;

        if (_durationTokens.TryGetValue(config, out var cts))
        {
            cts?.Cancel();
            cts?.Dispose();
            _durationTokens.Remove(config);
        }
    }

    private void RefreshDuration(PowerUpConfig config)
    {
        StartDurationTask(config);
    }

    private void HandleGameReset()
    {
        ClearActivePowerUps();
        ClearAllPickups();
    }

    private void ClearActivePowerUps()
    {
        var activeConfigs = new List<PowerUpConfig>(_activePowerUps.Keys);
        foreach (var config in activeConfigs)
        {
            RemovePowerUp(config);
        }
    }

    private void ClearAllPickups()
    {
        var pickups = FindObjectsByType<PowerUpPickup>();
        foreach (var pickup in pickups)
        {
            if (pickup is null) continue;

            pickup.Despawned -= HandlePickupDespawned;
            Destroy(pickup.gameObject);
        }

        _activePickups.Clear();
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();

        foreach (var cts in _durationTokens.Values)
        {
            cts?.Cancel();
            cts?.Dispose();
        }

        _durationTokens.Clear();
        _activePowerUps.Clear();
        _activePickups.Clear();
    }
}
