# PICO Spatial XR (`pico-spatial-xr`)

Spatial computing application built in **Unity (Track B)** for the **PICO Space Program**.

## Overview

`pico-spatial-xr` is a mixed-reality / spatial workspace application targeting **PICO OS (PICO 4 Ultra / PICO Spatial OS)** using Unity XR Interaction Toolkit, OpenXR, and the PICO Unity OpenXR SDK.

### Core Features (In Progress)
- **Passthrough & Mixed Reality Session Management:** Configures PICO Video See-Through (VST) passthrough, spatial anchor lifecycle, and boundary-free MR tracking.
- **Spatial Panel System:** Floating, gaze- and hand-tracked interactive panels that smoothly follow or anchor in 3D space.
- **Hand-Tracking & Pinch Interaction:** Direct pinch-to-grab and distance ray interaction compatible with PICO hand tracking and controllers.

## Tech Stack
- **Engine:** Unity 6 (6000.0 LTS) / Unity 2022.3 LTS (URP)
- **XR SDKs:** PICO Unity OpenXR SDK (`Unity.XR.PXR`), Unity OpenXR Plugin (`com.unity.xr.openxr`), XR Interaction Toolkit (`com.unity.xr.interaction.toolkit`), XR Hands (`com.unity.xr.hands`)
- **Target Platform:** Android (ARM64, OpenGLES3 / Vulkan) for PICO headsets

## Getting Started
1. Clone this repository and open it in **Unity 6 (6000.0 LTS)** or **Unity 2022.3 LTS**.
2. Import the **PICO Unity Integration / OpenXR SDK** package.
3. Switch Build Target to **Android** (`IL2CPP`, `ARM64`) and enable **OpenXR** + **PICO XR feature group** in *Project Settings > XR Plug-in Management*.
4. Connect your PICO headset via USB/ADB and build & run.

## Roadmap
- [x] Initial Unity XR + PICO spatial architecture & core scripts
- [ ] Passthrough scene & spatial anchor persistence
- [ ] Hand-tracked spatial toolbelt & AI assistant panel
- [ ] On-device performance profiling (90 Hz) & Devpost demo video

## License
MIT
