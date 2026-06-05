# ESP32 Quest UDP Sensor

Este sketch permite usar el ESP32 + MPU6050 sin PC. El ESP32 crea una red Wi-Fi propia y envia datos JSON por UDP a Unity.

## Conexion MPU6050

- VCC -> 3.3V
- GND -> GND
- SDA -> GPIO 21
- SCL -> GPIO 22

## Red Wi-Fi

- SSID: `SphereXR-ESP32`
- Password: `spherexr123`
- Puerto UDP: `4210`

## Pasos

1. Abre `ESP32_QuestUdpSensor.ino` en Arduino IDE.
2. Selecciona tu placa ESP32 y carga el sketch.
3. En las Meta Quest, conectate a la red Wi-Fi `SphereXR-ESP32`.
4. Abre la app de Unity instalada en las Quest.
5. Deja quieta la esfera durante el primer segundo para que Unity calibre el centro.

## Si las direcciones salen invertidas

En Unity, ajusta estos campos en `EnergySphere > SphereController`:

- `swapPitchAndRoll`: intercambia arriba/abajo con izquierda/derecha.
- `invertPitch`: invierte arriba/abajo.
- `invertRoll`: invierte izquierda/derecha.
