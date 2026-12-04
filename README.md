# 🥽 Nombre del Proyecto (Unity / WebXR)

> Experiencia interactiva en 3D desarrollada en Unity con soporte para **WebXR**, exploración espacial e interacción con objetos dentro de la escena.

---

## ✨ Características principales

- 🌐 **Compatibilidad WebXR:** Ejecutable directamente desde navegadores compatibles en PC, dispositivos móviles y visores VR.
- 🏛️ **Entorno 3D Interactivo:** Recorrido libre por la habitación/escena con puntos de interés seleccionables.
- 🎯 **Interacción y Raycast:** Selección de espacios y elementos mediante puntero, controladores XR o toque en pantalla.
- ⚡ **Optimizado para WebGL:** Recursos, iluminación y colisiones configurados para carga rápida en web.

---

## 🛠️ Tecnologías utilizadas

| Herramienta / Paquete | Uso |
| :--- | :--- |
| **Unity** (`2022.3 LTS` / `6.x`) | Motor principal de desarrollo 3D |
| **C#** | Lógica de interacción, raycasting y eventos |
| **WebGL / WebXR Export** | Compilación y despliegue en navegador |
| **XR Interaction Toolkit** *(si aplica)* | Manejo de rayos, selección e input XR |

---

## 📁 Estructura del repositorio

```text
├── Assets/
│   ├── Scenes/          # Escenas principales del proyecto
│   ├── Scripts/         # Scripts en C# (interacción, UI, controladores)
│   ├── Prefabs/         # Objetos reutilizables de la escena
│   ├── Materials/       # Materiales y texturas
│   └── Models/          # Modelos 3D importados
├── Packages/            # Dependencias y manifiesto de Unity
├── ProjectSettings/     # Configuración del proyecto y capas (Layers/Tags)
└── .gitignore           # Exclusión de carpetas temporales (Library, Temp, Builds)
