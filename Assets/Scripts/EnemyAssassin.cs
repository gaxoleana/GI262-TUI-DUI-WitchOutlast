public class EnemyAssassin : Enemy
{
    public override float HealthMultiplier
    {
        get { return 0.5f; }
    }

    private void FixedUpdate()
    {
        ChasePlayer();
    }
}
