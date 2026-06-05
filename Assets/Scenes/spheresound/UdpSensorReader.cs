using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;

public class UdpSensorReader : MonoBehaviour
{
    [Header("Configuracion UDP")]
    public int listenPort = 4210;

    [Header("Datos del sensor")]
    public float pitch;
    public float roll;
    public float speed;
    public string lastRawLine;
    public string remoteEndpoint;
    public string status = "UDP sin iniciar";
    public bool hasReceivedData = false;

    private UdpClient udpClient;
    private Thread receiveThread;
    private volatile bool isRunning = false;
    private string latestData = "";
    private string latestRemoteEndpoint = "";
    private readonly object latestDataLock = new object();

    void Start()
    {
        StartUdp();
    }

    void Update()
    {
        string dataLine;
        string endpointLine;

        lock (latestDataLock)
        {
            dataLine = latestData;
            endpointLine = latestRemoteEndpoint;
            latestData = "";
        }

        if (string.IsNullOrEmpty(dataLine))
            return;

        try
        {
            lastRawLine = dataLine;
            remoteEndpoint = endpointLine;

            SensorData data = JsonUtility.FromJson<SensorData>(dataLine);
            pitch = data.pitch;
            roll = data.roll;
            speed = data.speed;
            hasReceivedData = true;
            status = "UDP datos recibidos";
        }
        catch (Exception exception)
        {
            status = "Dato UDP invalido: " + exception.Message;
        }
    }

    void StartUdp()
    {
        try
        {
            udpClient = new UdpClient(listenPort);
            udpClient.Client.ReceiveTimeout = 100;
            isRunning = true;

            receiveThread = new Thread(ReadUdp);
            receiveThread.IsBackground = true;
            receiveThread.Start();

            status = "UDP escuchando puerto " + listenPort;
            Debug.Log(status);
        }
        catch (Exception exception)
        {
            status = "Error abriendo UDP: " + exception.Message;
            Debug.LogError(status);
            StopUdp();
        }
    }

    void ReadUdp()
    {
        IPEndPoint remote = new IPEndPoint(IPAddress.Any, 0);

        while (isRunning)
        {
            try
            {
                byte[] bytes = udpClient.Receive(ref remote);
                string line = Encoding.UTF8.GetString(bytes);

                lock (latestDataLock)
                {
                    latestData = line;
                    latestRemoteEndpoint = remote.ToString();
                }
            }
            catch (SocketException)
            {
            }
            catch (ObjectDisposedException)
            {
                break;
            }
            catch (Exception exception)
            {
                lock (latestDataLock)
                {
                    latestData = "";
                }

                Debug.LogWarning("UDP read failed: " + exception.Message);
            }
        }
    }

    void OnApplicationQuit()
    {
        StopUdp();
    }

    void OnDestroy()
    {
        StopUdp();
    }

    void StopUdp()
    {
        isRunning = false;

        try
        {
            udpClient?.Close();
        }
        catch
        {
        }

        udpClient = null;
    }
}
