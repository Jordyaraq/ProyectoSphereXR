using UnityEngine;

public class SphereVisual : MonoBehaviour
{
    [Header("Referencia al sensor")]
    public SerialReader serialReader;

    [Header("Colores")]
    public Color slowColor = Color.blue;
    public Color fastColor = Color.red;

    [Header("Velocidad maxima referencia")]
    public float maxSpeed = 50f;

    private Renderer sphereRenderer;
    private TrailRenderer trailRenderer;

    void Start()
    {
        sphereRenderer = GetComponent<Renderer>();
        trailRenderer = GetComponent<TrailRenderer>();
    }

    void Update()
    {
        if (serialReader == null) return;

        float speed = serialReader.speed;
        float normalized = Mathf.Clamp01(speed / maxSpeed);

        // Cambiar color de la esfera
        Color currentColor = Color.Lerp(slowColor, fastColor, normalized);
        sphereRenderer.material.color = currentColor;

        // Cambiar color del trail
        if (trailRenderer != null)
        {
            trailRenderer.startColor = currentColor;
            trailRenderer.endColor = new Color(currentColor.r, currentColor.g, currentColor.b, 0f);
        }
    }
}