# 🦕 Micromuseo VR de Fauna Extinta y Amenazada (Unity — Meta Quest 2)

Proyecto de Realidad Virtual desarrollado en **Unity** con **URP**, **XR Interaction Toolkit** y **OpenXR** para **Meta Quest 2**, donde el visitante recorre una galería 3D, interactúa con tres especies —**Cuaga**, **Ballena Azul** y **Rinoceronte**— mediante rayos de control, consulta carteles informativos independientes y sigue su avance en un panel general (`Explorados: X/3`).

---

## ✨ Características principales

* **Exploración y locomoción en VR:** Desplazamiento suave con palanca izquierda (`Continuous Move Provider`) y giro continuo con palanca derecha (`Continuous Turn Provider`) configurados sobre `XR Origin (XR Rig)`.
* **Interacción por rayos:** Cada animal cuenta con colisionador y `XR Simple Interactable` enlazados a `MuseoManager` con índices `0`, `1` y `2`, además de soporte para interfaz en espacio mundial mediante `XR UI Input Module`.
* **Lógica centralizada (`MuseoManager`):**
  * Lleva el conteo de especies visitadas sin duplicados (`Explorados: 0/3` a `3/3`) y muestra un mensaje al completar el recorrido.
  * Abre y cierra carteles independientes (`CartelAnimal1`, `CartelAnimal2`, `CartelAnimal3`).
  * Gestiona audio ambiental (`AudioAmbiente`), efectos de interacción (`AudioInteraccion`), silencio y reinicio del recorrido.
* **Soporte de modelos `.glb`:** Importación de activos 3D en formato `.glb` mediante `glTFast`.

---

## 🛠️ Herramientas y entorno

* **Sistema operativo:** Windows 11.
* **Motor y renderizado:** Unity 6 con Universal Render Pipeline (**URP**).
* **XR:** **XR Interaction Toolkit** (componentes y *Starter Assets* 3.x) + **OpenXR** (con perfil de interacción *Oculus Touch* habilitado para Android).
* **Hardware y despliegue:** **Meta Quest 2** y **Meta VR Developer Hub** (**Device manager**) para instalación y pruebas de `.apk`.

---

## 📁 Estructura del proyecto

```text
proyecto-unity/
├── Assets/
│   ├── Scenes/          # Escena principal (TerminalScene)
│   ├── Scripts/         # MuseoManager y lógica de interacción
│   ├── Models/          # Modelos 3D en formato .glb (Cuaga, Ballena Azul, Rinoceronte)
│   └── Audio/           # Pistas y efectos de sonido
├── Packages/            # Dependencias del paquete (URP, XRI, OpenXR, glTFast)
├── ProjectSettings/     # Configuración de XR Plug-in Management, Quality y Android
└── README.md
