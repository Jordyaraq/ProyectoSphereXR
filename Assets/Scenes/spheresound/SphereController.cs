using UnityEngine;

public class SphereController : MonoBehaviour
{
    public enum SensorSourceMode
    {
        Auto,
        Serial,
        Udp
    }

    [Header("Referencia al sensor")]
    public SensorSourceMode sensorSource = SensorSourceMode.Auto;
    public SerialReader serialReader;
    public UdpSensorReader udpReader;

    [Header("Movimiento visual")]
    public float moveSpeed = 0.025f;
    public float maxPosition = 5f;
    public float smoothing = 3f;

    [Header("Comandos del juego")]
    public bool submitGameCommands = true;
    public MovementSequenceManager sequenceManager;
    public float directionThreshold = 24f;
    public float releaseThreshold = 12f;
    public float commandCooldown = 0.45f;

    [Header("Rectificación de ejes")]
    public bool calibrateNeutralOnStart = true;
    public float calibrationDuration = 0.75f;
    public bool swapPitchAndRoll = false;
    public bool invertPitch = false;
    public bool invertRoll = false;
    public float neutralPitch = 0f;
    public float neutralRoll = 0f;

    [Header("Debug")]
    public string currentTiltDirection = "";
    public string lastSubmittedDirection = "";
    public float correctedPitch = 0f;
    public float correctedRoll = 0f;

    private Vector3 targetPosition;
    private Vector3 startPosition;
    private string heldDirection = "";
    private float nextCommandTime = 0f;
    private float calibrationTimeLeft = 0f;
    private float calibrationPitchSum = 0f;
    private float calibrationRollSum = 0f;
    private int calibrationSamples = 0;

    void Start()
    {
        startPosition = transform.position;
        targetPosition = transform.position;
        calibrationTimeLeft = calibrateNeutralOnStart ? calibrationDuration : 0f;

        if (serialReader == null)
        {
            serialReader = FindAnyObjectByType<SerialReader>(FindObjectsInactive.Include);
        }

        if (udpReader == null)
        {
            udpReader = FindAnyObjectByType<UdpSensorReader>(FindObjectsInactive.Include);
        }

        if (sequenceManager == null)
        {
            sequenceManager = FindAnyObjectByType<MovementSequenceManager>(FindObjectsInactive.Include);
        }
    }

    void Update()
    {
        if (!TryGetSensorValues(out float rawPitch, out float rawRoll))
            return;

        if (calibrationTimeLeft > 0f)
        {
            calibrationTimeLeft -= Time.deltaTime;
            calibrationPitchSum += rawPitch;
            calibrationRollSum += rawRoll;
            calibrationSamples++;
            currentTiltDirection = "CALIBRANDO";

            if (calibrationTimeLeft <= 0f && calibrationSamples > 0)
            {
                neutralPitch = calibrationPitchSum / calibrationSamples;
                neutralRoll = calibrationRollSum / calibrationSamples;
                currentTiltDirection = "";
            }

            return;
        }

        float pitch = rawPitch - neutralPitch;
        float roll = rawRoll - neutralRoll;

        if (swapPitchAndRoll)
        {
            float previousPitch = pitch;
            pitch = roll;
            roll = previousPitch;
        }

        correctedPitch = invertPitch ? -pitch : pitch;
        correctedRoll = invertRoll ? -roll : roll;

        // Mover la esfera según inclinación
        float moveX = Mathf.Clamp(correctedRoll * moveSpeed, -maxPosition, maxPosition);
        float moveZ = Mathf.Clamp(correctedPitch * moveSpeed, -maxPosition, maxPosition);

        targetPosition = startPosition + new Vector3(moveX, 0f, moveZ);

        // Suavizar el movimiento
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * smoothing);

        if (submitGameCommands)
        {
            SubmitDirectionFromTilt(correctedPitch, correctedRoll);
        }
    }

    void SubmitDirectionFromTilt(float pitch, float roll)
    {
        if (sequenceManager == null)
        {
            sequenceManager = FindAnyObjectByType<MovementSequenceManager>(FindObjectsInactive.Include);
            if (sequenceManager == null)
                return;
        }

        string direction = GetDominantDirection(pitch, roll);
        currentTiltDirection = direction;

        if (string.IsNullOrEmpty(direction))
        {
            heldDirection = "";
            return;
        }

        if (direction == heldDirection || Time.unscaledTime < nextCommandTime)
            return;

        heldDirection = direction;
        lastSubmittedDirection = direction;
        nextCommandTime = Time.unscaledTime + commandCooldown;
        sequenceManager.SubmitExternalInput(direction);
    }

    string GetDominantDirection(float pitch, float roll)
    {
        float absPitch = Mathf.Abs(pitch);
        float absRoll = Mathf.Abs(roll);

        if (absPitch < releaseThreshold && absRoll < releaseThreshold)
            return "";

        if (absPitch < directionThreshold && absRoll < directionThreshold)
            return heldDirection;

        if (absRoll > absPitch)
            return roll > 0f ? "RIGHT" : "LEFT";

        return pitch > 0f ? "UP" : "DOWN";
    }

    bool TryGetSensorValues(out float rawPitch, out float rawRoll)
    {
        rawPitch = 0f;
        rawRoll = 0f;

        if (sensorSource == SensorSourceMode.Udp)
            return TryGetUdpValues(out rawPitch, out rawRoll);

        if (sensorSource == SensorSourceMode.Serial)
            return TryGetSerialValues(out rawPitch, out rawRoll);

        if (TryGetUdpValues(out rawPitch, out rawRoll))
            return true;

        return TryGetSerialValues(out rawPitch, out rawRoll);
    }

    bool TryGetUdpValues(out float rawPitch, out float rawRoll)
    {
        rawPitch = 0f;
        rawRoll = 0f;

        if (udpReader == null)
        {
            udpReader = FindAnyObjectByType<UdpSensorReader>(FindObjectsInactive.Include);
        }

        if (udpReader == null || !udpReader.hasReceivedData)
            return false;

        rawPitch = udpReader.pitch;
        rawRoll = udpReader.roll;
        return true;
    }

    bool TryGetSerialValues(out float rawPitch, out float rawRoll)
    {
        rawPitch = 0f;
        rawRoll = 0f;

        if (serialReader == null)
        {
            serialReader = FindAnyObjectByType<SerialReader>(FindObjectsInactive.Include);
        }

        if (serialReader == null || !serialReader.hasReceivedData)
            return false;

        rawPitch = serialReader.pitch;
        rawRoll = serialReader.roll;
        return true;
    }
}
