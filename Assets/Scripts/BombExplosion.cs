using UnityEngine;

public class BombExplosion : MonoBehaviour
{
    private LineRenderer ring;
    private Material ringMaterial;
    private float remainingTime = 0.3f;

    public void Show(Vector2 position, float radius)
    {
        ring = gameObject.AddComponent<LineRenderer>();
        ringMaterial = new Material(Shader.Find("Sprites/Default"));
        ring.sharedMaterial = ringMaterial;
        ring.loop = true;
        ring.positionCount = 64;
        ring.widthMultiplier = 0.08f;
        ring.sortingOrder = 40;

        for (int i = 0; i < ring.positionCount; i++)
        {
            float angle = i * Mathf.PI * 2f / ring.positionCount;
            Vector2 point = position + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
            ring.SetPosition(i, new Vector3(point.x, point.y, -0.1f));
        }
    }

    private void Update()
    {
        remainingTime -= Time.deltaTime;
        float alpha = Mathf.Clamp01(remainingTime / 0.3f);
        Color color = new Color(1f, 0.65f, 0.1f, alpha);
        ring.startColor = color;
        ring.endColor = color;

        if (remainingTime <= 0f)
        {
            Destroy(gameObject);
        }
    }

    private void OnDestroy()
    {
        if (ringMaterial != null)
        {
            Destroy(ringMaterial);
        }
    }
}
