# Medical Equipment Inspector & Vision Simulator

A cross-platform (PC & Mobile) interactive medical simulation built in Unity. This application allows users to examine high-fidelity 3D medical equipment (such as a Slit Lamp) and features an immersive Vision Simulator that replicates optical pathologies like Cataracts and Glaucoma.

## 🌟 Core Features

*   **Hybrid Inspection System:** A custom-built 3D model viewer that seamlessly combines physical mobile Gyroscope rotation with touchscreen Swipe controls and Pinch-to-Zoom, without sensor conflict.
*   **Vision Pathology Simulator:** Utilizes Unity's Universal Render Pipeline (URP) Global Volumes to dynamically interpolate post-processing effects, simulating various eye diseases in real-time with zero frame drops.
*   **Cross-Platform Input Architecture:** Automatically detects the build platform, seamlessly switching between PC controls (WASD, Mouse Drag/Scroll) and Mobile controls (On-screen Joystick, Touch, Gyro).
*   **Minimalist UI/UX:** Features a clean, dark-themed (slate/zinc) user interface built with non-gradient, high-contrast design principles.

## 🏗️ Architecture & Technical Highlights

*   **Interface-Driven Interactions:** All interactable objects implement a standardized `IInteractable` interface, completely decoupling the raycast detection from the unique mechanical logic of each object.
*   **Decoupled Visual Feedback:** A dedicated `InteractableHighlight` component dynamically injects `_EMISSION` keywords into URP materials at runtime, providing a premium visual glow on focus while minimizing memory allocation.
*   **State-Machine GameManager:** A centralized Singleton manager dictates application states (Exploring vs. ViewingInfo), handling input freezing and camera locks effortlessly.
*   **Hardware Wake-Up Override:** Implements a custom hardware ping to the legacy Unity Input system during `Awake()` to bypass aggressive mobile OS battery optimizers, guaranteeing Gyroscope initialization on Android and iOS.

## 🎮 Controls

**PC / Editor:**
*   **Movement:** `W` `A` `S` `D`
*   **Interact:** `Left Click`
*   **Inspect Rotation:** `Click & Drag`
*   **Inspect Zoom:** `Mouse Scroll Wheel`

**Mobile (Android / iOS):**
*   **Movement:** On-screen virtual joystick
*   **Interact:** Screen `Tap`
*   **Inspect Rotation:** Physical `Phone Tilt` (Gyroscope) + `Screen Swipe`
*   **Inspect Zoom:** `Pinch-to-Zoom`

## 🛠️ Built With

*   **Engine:** Unity 2022+ (Universal Render Pipeline)
*   **Language:** C#
*   **Input:** Unity New Input System

## 🚀 Getting Started

1. Clone this repository.
2. Open the project in Unity Hub (Ensure you have the Universal Render Pipeline package installed).
3. Open the `MainScene` located in the `Scenes` folder.
4. **Note for Mobile Testing:** To test Gyroscope functionality, the project must be built to a physical Android or iOS device. The Unity Remote app does not accurately pass New Input System AttitudeSensor data.
