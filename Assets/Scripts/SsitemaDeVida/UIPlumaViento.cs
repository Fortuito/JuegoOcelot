using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public class UIPlumaViento : MonoBehaviour
{
    [Header("Movimiento vertical")]
    public float amplitude = 6f;      // Qué tanto sube/baja (pixeles)
    public float speed = 2f;          // Velocidad de flotación

    [Header("Rotación (viento)")]
    public float rotationAmplitude = 8f; // Grados máximos
    public float rotationSpeed = 1.5f;   // Velocidad de giro

    RectTransform rt;
    Vector2 startPos;
    float randomOffset;

    void OnEnable()
    {
        rt = GetComponent<RectTransform>();
        startPos = rt.anchoredPosition;

        // Offset distinto para cada pluma
        randomOffset = Random.Range(0f, 100f);
    }

    void Update()
    {
        if (rt == null) return;

        float t = Time.unscaledTime + randomOffset;

        // Movimiento vertical
        float y = Mathf.Sin(t * speed) * amplitude;

        // Rotación tipo viento
        float rot = Mathf.Sin(t * rotationSpeed) * rotationAmplitude;

        rt.anchoredPosition = startPos + new Vector2(0f, y);
        rt.localRotation = Quaternion.Euler(0f, 0f, rot);
    }

    void OnDisable()
    {
        if (rt != null)
        {
            rt.anchoredPosition = startPos;
            rt.localRotation = Quaternion.identity;
        }
    }
}
