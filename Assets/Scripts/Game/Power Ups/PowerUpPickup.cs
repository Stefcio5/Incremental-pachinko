using System;
using UnityEngine;
using UnityEngine.UI;

public class PowerUpPickup : MonoBehaviour
{
    [SerializeField] private PowerUpConfig _powerUpConfig;
    [SerializeField] private Image _lifetimeRing;
    private float _lifetime;
    private double _expiresAt;

    public event Action<PowerUpPickup> Despawned;

    public void Init(PowerUpConfig config)
    {
        _powerUpConfig = config;
        _lifetime = config is not null ? config.PickupLifetime : PowerUpConfig.DefaultPickupLifetime;
        _expiresAt = Time.timeAsDouble + _lifetime;
        if (_lifetimeRing != null) _lifetimeRing.fillAmount = 1f;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<Ball>(out _))
        {
            if (PowerUpController.HasInstance)
            {
                PowerUpController.Instance.ActivatePowerUp(_powerUpConfig);
            }

            Destroy(gameObject);
        }
    }

    private void Update()
    {
        if (_lifetime <= 0f) return;
        float remaining = (float)(_expiresAt - Time.timeAsDouble);
        if (_lifetimeRing != null) _lifetimeRing.fillAmount = Mathf.Clamp01(remaining / _lifetime);
        if (remaining <= 0f) Destroy(gameObject);
    }

    private void OnDestroy()
    {
        Despawned?.Invoke(this);
        Despawned = null;
    }
}
