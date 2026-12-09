using BreakInfinity;
using UnityEngine;

public class Counter : UpgradeReceiver
{
    [SerializeField] private FloatingTextFlyweightSettings _floatingTextSettings;
    [SerializeField] private BallSpawnCounterSO _spawnCounter;

    private void OnTriggerEnter(Collider collider)
    {
        bool isBall = collider.gameObject.TryGetComponent<Ball>(out var ball);

        // Handle regular balls
        if (isBall)
        {
            BigDouble finalValue = GetFinalValue(ball);
            DataController.Instance.AddPoints(finalValue);
            ShowFloatingText(collider, ball.BallColor, finalValue, ball.BallID);
        }

        // Handle pooled flyweight objects
        if (collider.gameObject.TryGetComponent<Flyweight>(out var flyweight))
        {
            flyweight.Despawn();
            _spawnCounter.Remove(1);

            // The drop roll belongs to the ball, not to any flyweight that reaches the counter.
            if (isBall)
            {
                PowerUpController.Instance.OnBallDespawn();
            }
        }
    }

    private BigDouble GetFinalValue(Ball ball)
    {
        return ball.GetUpgradeValue() * upgradePower.FinalValue;
    }

    private void ShowFloatingText(Collider collider, Color color, BigDouble value, int size)
    {
        var floatingText = (FloatingTextFlyweight)FlyweightFactory.Spawn(_floatingTextSettings);
        var spawnLocation = collider.transform.position;
        floatingText.SetText(value.Notate(), color);
        floatingText.AnimateFloatingText(spawnLocation, size);
    }
}
