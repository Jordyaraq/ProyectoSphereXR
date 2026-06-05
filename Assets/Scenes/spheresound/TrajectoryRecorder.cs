using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class TrajectoryRecorder : MonoBehaviour
{
    [Header("Referencia al sensor")]
    public SerialReader serialReader;

    [Header("Configuracion")]
    public float restThreshold = 1.5f;
    public float restTimeRequired = 2f;
    public float replaySpeed = 1f;

    private List<Vector3> trajectory = new List<Vector3>();
    private float restTimer = 0f;
    private bool isReplaying = false;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (isReplaying) return;

        float speed = serialReader.speed;

        if (speed < restThreshold)
        {
            restTimer += Time.deltaTime;

            if (restTimer >= restTimeRequired && trajectory.Count > 0)
            {
                StartCoroutine(ReplayTrajectory());
            }
        }
        else
        {
            restTimer = 0f;
            trajectory.Add(transform.position);
        }
    }

    IEnumerator ReplayTrajectory()
    {
        isReplaying = true;
        Debug.Log("Reproduciendo trayectoria: " + trajectory.Count + " puntos");

        List<Vector3> snapshot = new List<Vector3>(trajectory);
        trajectory.Clear();

        foreach (Vector3 point in snapshot)
        {
            transform.position = Vector3.Lerp(transform.position, point, Time.deltaTime * 5f);
            yield return new WaitForSeconds(0.05f / replaySpeed);
        }

        isReplaying = false;
        Debug.Log("Replay completado");
    }
}
