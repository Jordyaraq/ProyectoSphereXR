using UnityEngine;
using System.IO.Ports;
using System.Threading;

public class SerialReader : MonoBehaviour
{
    [Header("Configuración Serial")]
    public string portName = "COM7";
    public int baudRate = 115200;

    [Header("Datos del sensor")]
    public float pitch;
    public float roll;
    public float speed;
    public string lastRawLine;
    public string status = "Serial sin iniciar";
    public bool hasReceivedData = false;

    private SerialPort serialPort;
    private Thread readThread;
    private volatile bool isRunning = false;
    private string latestData = "";
    private readonly object latestDataLock = new object();

    void Start()
    {
        try
        {
            serialPort = new SerialPort(portName, baudRate);
            serialPort.ReadTimeout = 100;
            serialPort.Open();
            isRunning = true;
            readThread = new Thread(ReadSerial);
            readThread.IsBackground = true;
            readThread.Start();
            status = "Puerto " + portName + " abierto correctamente";
            Debug.Log(status);
        }
        catch (System.Exception e)
        {
            status = "Error abriendo puerto: " + e.Message;
            Debug.LogError(status);
        }
    }

    void ReadSerial()
    {
        while (isRunning)
        {
            try
            {
                string line = serialPort.ReadLine();
                lock (latestDataLock)
                {
                    latestData = line;
                }
            }
            catch { }
        }
    }
    void Update()
    {
        string dataLine;
        lock (latestDataLock)
        {
            dataLine = latestData;
            latestData = "";
        }

        if (string.IsNullOrEmpty(dataLine)) return;

        try
        {
            lastRawLine = dataLine;
            SensorData data = JsonUtility.FromJson<SensorData>(dataLine);
            pitch = data.pitch;
            roll = data.roll;
            speed = data.speed;
            hasReceivedData = true;
            status = "Datos recibidos";
        }
        catch (System.Exception e)
        {
            status = "Dato serial inválido: " + e.Message;
        }
    }

    void OnApplicationQuit()
    {
        StopSerial();
    }

    void OnDestroy()
    {
        StopSerial();
    }

    void StopSerial()
    {
        isRunning = false;
        try
        {
            if (serialPort != null && serialPort.IsOpen)
            {
                serialPort.Close();
            }
        }
        catch { }
    }
}

[System.Serializable]
public class SensorData
{
    public float ax;
    public float ay;
    public float az;
    public float pitch;
    public float roll;
    public float speed;
}
