using UnityEngine;
using UnityEngine.UI;

public class PerformanceMetrics : MonoBehaviour
{
    [Header("Referencia al sensor")]
    public SerialReader serialReader;

    [Header("UI")]
    public Text fpsText;
    public Text latencyText;
    public Text speedText;

    private float deltaTime = 0f;
    private float lastDataTime = 0f;
    private float latency = 0f;

    void Update()
    {
        if (serialReader == null) return;

        // FPS
        deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.1f;
        float fps = 1.0f / deltaTime;

        // Latencia aproximada
        if (serialReader.speed > 0)
        {
            latency = (Time.time - lastDataTime) * 1000f;
            lastDataTime = Time.time;
        }

        // Actualizar UI
        if (fpsText != null)
            fpsText.text = "FPS: " + Mathf.Round(fps).ToString();

        if (latencyText != null)
            latencyText.text = "Latencia: " + Mathf.Round(latency).ToString() + " ms";

        if (speedText != null)
            speedText.text = "Speed: " + serialReader.speed.ToString("F2");
    }
}