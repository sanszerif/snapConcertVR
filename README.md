# snapConcertVR

A Unity VR stage-lighting prototype where users interact in a concert environment and snap/spawn stage lights into designated collider attach points.

## Overview

Built in **Unity 2023.1.8f1** using the **XR Interaction Toolkit (2.4.3)** and **OpenXR (1.8.2)**, this project establishes the initial VR concert space and snap-based lighting rig placement system.

## Key Features & Assets

- **VR Stage Scenes** (`Assets/Scenes/`):
  - `STAGE1.unity` — Primary VR concert stage environment.
  - `STAGE 2 IDEM.unity` — Alternate stage setup.
- **Snap-to-Collider Light Spawning**:
  - `Assets/beamSpawner.cs` (`beamSpawner`) — Instantiates light beam prefabs (`SpawnBeams()`).
  - `Assets/AttachPoint.prefab` — Designated collider attach points for snapping lighting rigs.
  - `Assets/LightBeamCube.prefab` — Spawnable stage light beam prefab.
- **Materials & Textures** (`Assets/Materials/`):
  - Custom stage materials (`LightBeamMat.mat`, `MatteBlackMat.mat`, `MetalBlackMat.mat`, `OakMat.mat`) and 2K PBR metal/wood textures.

## Tech Stack

- **Engine**: Unity `2023.1.8f1`
- **XR**: `com.unity.xr.interaction.toolkit` `2.4.3`, `com.unity.xr.openxr` `1.8.2`
- **UI**: `com.unity.textmeshpro` `3.0.6`, `com.unity.ugui`
- **Scripting**: C# (`Assets/beamSpawner.cs`)

## Getting Started

1. Open the project in **Unity Hub** using Unity **2023.1.8f1**.
2. Let Unity regenerate `Library/` and resolve packages from `Packages/manifest.json`.
3. Open `Assets/Scenes/STAGE1.unity` or `Assets/Scenes/STAGE 2 IDEM.unity` and press **Play** (XR Device Simulator is included under `Assets/Samples/XR Interaction Toolkit/2.4.3/`).
