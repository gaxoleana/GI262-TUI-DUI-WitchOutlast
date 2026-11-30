using UnityEngine;

public class AcidGlob : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float flightDuration = 0.4f;
    [SerializeField, Min(0f)] private float arcHeight = 1f;
    private AcidSpit owner;
    private Vector3 start;
    private Vector3 destination;
    private float elapsedTime;
    private int damage;
    private float radius;
    private float poolDuration;

    public void Initialize(AcidSpit weapon, Vector2 target, int tickDamage, float areaRadius, float duration)
    {
        owner = weapon;
        start = transform.position;
        destination = new Vector3(target.x, target.y, start.z);
        damage = tickDamage;
        radius = areaRadius;
        poolDuration = duration;
    }

    private void Update()
    {
        if (owner == null || !owner.isActiveAndEnabled)
        {
            Destroy(gameObject);
            return;
        }

        if (Time.timeScale <= 0f)
        {
            return;
        }

        elapsedTime += Time.deltaTime;
        float progress = Mathf.Clamp01(elapsedTime / flightDuration);
        Vector3 arc = Vector3.up * Mathf.Sin(progress * Mathf.PI) * arcHeight;
        transform.position = Vector3.Lerp(start, destination, progress) + arc;

        if (progress >= 1f)
        {
            owner.CreatePool(destination, damage, radius, poolDuration);
            Destroy(gameObject);
        }
    }
}
