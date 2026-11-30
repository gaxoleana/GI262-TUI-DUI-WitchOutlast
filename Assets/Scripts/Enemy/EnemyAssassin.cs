public class EnemyAssassin : Enemy
{
    public override float HealthMultiplier => 0.5f;

    private void FixedUpdate()
    {
        ChasePlayer();
    }
}
