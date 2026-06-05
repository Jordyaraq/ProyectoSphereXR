using UnityEngine;
using UnityEngine.XR;
using System.Collections.Generic;

public class SphereXRQuestVrConfigurator : MonoBehaviour
{
    [Header("Camera Placement")]
    public Camera targetCamera;
    public bool applyCameraPoseOnStart = true;
    public Vector3 cameraPosition = new Vector3(0f, 2.35f, -4.1f);
    public Vector3 cameraEulerAngles = Vector3.zero;
    public float nearClipPlane = 0.05f;
    public float farClipPlane = 1000f;

    [Header("Quest Runtime")]
    public bool optimizeForQuest = true;
    public int targetFrameRate = 90;
    public float eyeTextureResolutionScale = 1f;

    [Header("Head Tracking")]
    public bool driveCameraFromHeadTracking = true;
    public bool allowPositionalHeadTracking = true;

    private static readonly List<XRNodeState> nodeStates = new List<XRNodeState>();
    private Camera configuredCamera;
    private Quaternion baseRotation;

    void Awake()
    {
        ApplySettings();
    }

    void Start()
    {
        ApplySettings();
    }

    void LateUpdate()
    {
        if (driveCameraFromHeadTracking)
        {
            ApplyHeadTrackingPose();
        }
    }

    public void ApplySettings()
    {
        Camera cameraToConfigure = targetCamera != null ? targetCamera : Camera.main;
        if (cameraToConfigure == null)
        {
            cameraToConfigure = GetComponent<Camera>();
        }

        if (cameraToConfigure != null)
        {
            configuredCamera = cameraToConfigure;
            baseRotation = Quaternion.Euler(cameraEulerAngles);

            cameraToConfigure.stereoTargetEye = StereoTargetEyeMask.Both;
            cameraToConfigure.nearClipPlane = nearClipPlane;
            cameraToConfigure.farClipPlane = farClipPlane;

            if (applyCameraPoseOnStart)
            {
                cameraToConfigure.transform.SetPositionAndRotation(cameraPosition, Quaternion.Euler(cameraEulerAngles));
            }
        }

        if (!optimizeForQuest)
            return;

        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = targetFrameRate;
        XRSettings.eyeTextureResolutionScale = eyeTextureResolutionScale;
    }

    private void ApplyHeadTrackingPose()
    {
        if (configuredCamera == null)
        {
            configuredCamera = targetCamera != null ? targetCamera : Camera.main;
        }

        if (configuredCamera == null)
            return;

        nodeStates.Clear();
        InputTracking.GetNodeStates(nodeStates);

        for (int i = 0; i < nodeStates.Count; i++)
        {
            XRNodeState state = nodeStates[i];
            if (state.nodeType != XRNode.Head)
                continue;

            Quaternion headRotation;
            if (state.TryGetRotation(out headRotation))
            {
                configuredCamera.transform.rotation = baseRotation * headRotation;
            }

            Vector3 headPosition;
            if (allowPositionalHeadTracking && state.TryGetPosition(out headPosition))
            {
                configuredCamera.transform.position = cameraPosition + baseRotation * headPosition;
            }

            return;
        }
    }
}
