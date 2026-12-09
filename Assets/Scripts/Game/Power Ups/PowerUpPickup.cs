using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class PowerUpPickup : MonoBehaviour
{
    private const float DefaultLifetime = 30f;

    [SerializeField] private PowerUpConfig _powerUpConfig;

    public event Action<PowerUpPickup> Despawned;

    public void Init(PowerUpConfig config)
    {
        _powerUpConfig = config;
        float lifetime = config is not null ? config.PickupLifetime : DefaultLifetime;
        _ = SelfDestructTask(lifetime, this.GetCancellationTokenOnDestroy());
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

    private async UniTask SelfDestructTask(float lifetime, CancellationToken cancellationToken)
    {
        bool canceled = await UniTask
            .Delay(TimeSpan.FromSeconds(lifetime), cancellationToken: cancellationToken)
            .SuppressCancellationThrow();

        if (canceled) return;
        if (this != null) Destroy(gameObject);
    }

    private void OnDestroy()
    {
        Despawned?.Invoke(this);
        Despawned = null;
    }
}
