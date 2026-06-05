using UnityEngine;

public class AudioController : MonoBehaviour
{
    [Header("Referencia al sensor")]
    public SerialReader serialReader;

    [Header("Configuracion de audio")]
    public float minPitch = 0.5f;
    public float maxPitch = 2.0f;
    public float minVolume = 0.1f;
    public float maxVolume = 1.0f;
    public float maxSpeed = 50f;

    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (serialReader == null) return;

        float speed = serialReader.speed;

        // Pitch sube con la velocidad
        float normalizedSpeed = Mathf.Clamp01(speed / maxSpeed);
        audioSource.pitch = Mathf.Lerp(minPitch, maxPitch, normalizedSpeed);

        // Volumen sube con la velocidad
        audioSource.volume = Mathf.Lerp(minVolume, maxVolume, normalizedSpeed);
    }
}