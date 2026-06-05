#include <WiFi.h>
#include <WiFiUdp.h>
#include <Wire.h>

const char* AP_SSID = "SphereXR-ESP32";
const char* AP_PASSWORD = "spherexr123";

const uint16_t UDP_PORT = 4210;
const IPAddress BROADCAST_IP(192, 168, 4, 255);
const byte MPU_ADDRESS = 0x68;

WiFiUDP udp;

const int SDA_PIN = 21;
const int SCL_PIN = 22;
const unsigned long SEND_INTERVAL_MS = 33;

unsigned long lastSendTime = 0;
float lastPitch = 0.0f;
float lastRoll = 0.0f;

void setup() {
  Serial.begin(115200);
  delay(300);

  Wire.begin(SDA_PIN, SCL_PIN);
  Wire.setClock(400000);
  wakeMpu6050();

  WiFi.mode(WIFI_AP);
  WiFi.softAP(AP_SSID, AP_PASSWORD);

  udp.begin(UDP_PORT);

  Serial.println("SphereXR ESP32 UDP sensor listo");
  Serial.print("Red WiFi: ");
  Serial.println(AP_SSID);
  Serial.print("IP ESP32: ");
  Serial.println(WiFi.softAPIP());
  Serial.print("UDP destino: ");
  Serial.println(UDP_PORT);
}

void loop() {
  if (millis() - lastSendTime < SEND_INTERVAL_MS) {
    return;
  }

  lastSendTime = millis();

  int16_t axRaw, ayRaw, azRaw;
  if (!readAcceleration(axRaw, ayRaw, azRaw)) {
    Serial.println("No se pudo leer MPU6050");
    return;
  }

  float ax = axRaw / 16384.0f;
  float ay = ayRaw / 16384.0f;
  float az = azRaw / 16384.0f;

  float pitch = atan2(-ax, sqrt((ay * ay) + (az * az))) * RAD_TO_DEG;
  float roll = atan2(ay, az) * RAD_TO_DEG;
  float speed = sqrt(sq(pitch - lastPitch) + sq(roll - lastRoll));

  lastPitch = pitch;
  lastRoll = roll;

  char payload[128];
  snprintf(
    payload,
    sizeof(payload),
    "{\"ax\":%.3f,\"ay\":%.3f,\"az\":%.3f,\"pitch\":%.2f,\"roll\":%.2f,\"speed\":%.2f}",
    ax,
    ay,
    az,
    pitch,
    roll,
    speed
  );

  udp.beginPacket(BROADCAST_IP, UDP_PORT);
  udp.print(payload);
  udp.endPacket();

  Serial.println(payload);
}

void wakeMpu6050() {
  Wire.beginTransmission(MPU_ADDRESS);
  Wire.write(0x6B);
  Wire.write(0x00);
  Wire.endTransmission(true);
}

bool readAcceleration(int16_t& ax, int16_t& ay, int16_t& az) {
  Wire.beginTransmission(MPU_ADDRESS);
  Wire.write(0x3B);

  if (Wire.endTransmission(false) != 0) {
    return false;
  }

  if (Wire.requestFrom(MPU_ADDRESS, (uint8_t)6, (uint8_t)true) != 6) {
    return false;
  }

  ax = (Wire.read() << 8) | Wire.read();
  ay = (Wire.read() << 8) | Wire.read();
  az = (Wire.read() << 8) | Wire.read();

  return true;
}
