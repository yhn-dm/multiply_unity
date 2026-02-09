# multiply_unity

[![Unity](https://img.shields.io/badge/Unity-6000.3-000000?logo=unity)](https://unity.com)
[![C#](https://img.shields.io/badge/C%23-239120?logo=c-sharp&logoColor=white)](https://docs.microsoft.com/en-us/dotnet/csharp/)

**Procedural 3D cross builder** — Press **S** to spawn a diagonal cross (X shape) made of cubes. End cubes get random colors, then explode from the center after a short delay.

---

## Goal & usage

| Goal | Build a cross on demand. Watch cubes appear along the four diagonal branches, with colored tips that explode outward. |
|------|----------------------------------------------------------------------------------------------------------------------|
| **Build cross** | **S** (keyboard) |

- **One shot per run** — Press **S** once to start; the cross builds branch by branch with a configurable delay between cubes.
- **Center + 4 branches** — One cube at the center, then four diagonal arms (top-right, top-left, bottom-right, bottom-left) in the XY plane.
- **End cubes only** — Only the cubes at the end of each branch are colored (random HSV) and take part in the explosion.
- **Explosion** — After a configurable delay, all colored cubes receive an impulse from the center; they use Rigidbody (no gravity on the prefab).

---

## Features

- Single script **CrossBuilder** drives generation, coloring, and explosion.
- Procedural cross: center cube plus four diagonal branches; spacing between cubes is √2 so they touch at corners.
- Build triggered by **S** (works with both legacy Input and new Input System via `ENABLE_INPUT_SYSTEM`).
- Configurable **Cube Delay** between each cube spawn, **Explosion Delay** before the burst, and **Explosion Force**.
- Random colors on end cubes via `Random.ColorHSV`; only end cubes get a Rigidbody and are pushed from the center.
- Prefab-based: one **CubePrefab** reference in the Inspector; null checks in critical paths.
- Optional **Reset State** context menu on the component to allow building again in the same session (for testing).

---

## Project structure

```
Assets/
├── Scripts/              # Core logic
│   └── CrossBuilder.cs   # Build cross on S, color end cubes, explode after delay
├── Prefabs/
│   └── CubePrefab.prefab # Base cube (Rigidbody only on colored instances if needed)
└── Scenes/
    └── SampleScene.unity  # Main scene with CrossManager (object holding CrossBuilder)
Packages/                 # Unity packages
ProjectSettings/          # Unity project config (Unity 6)
```

---

## Architecture (for developers)

| Script / element | Role |
|------------------|------|
| **CrossBuilder** | Listens for **S** in `Update`; runs `BuildCross()` once per run. Creates center cube, then four branches in directions `(±1,±1,0)` with spacing √2. `CreateCube(position, colorize)` instantiates prefab, optionally colors and adds to `coloredCubes`. After build, starts `ExplodeAfterDelay()`; when timer ends, applies outward `AddForce` from center to each colored cube’s Rigidbody. Inspector: `cubePrefab`, `branchLength`, `cubeDelay`, `explosionDelay`, `explosionForce`. |
| **Cube prefab** | Base cube; colored end cubes get a Material copy with `Random.ColorHSV` and must have Rigidbody for explosion (no gravity). |
| **Input** | **S** key: `Keyboard.current.sKey.wasPressedThisFrame` when `ENABLE_INPUT_SYSTEM`, else `Input.GetKeyDown(KeyCode.S)`. |

Prefab reference and numeric settings are set in the Inspector; the cross is generated in the XY plane (front-facing view).

---

## Requirements & setup

- **Unity 6** (6000.3.x recommended; project created with 6000.3.6f1).
- **Stack:** 3D, Universal Render Pipeline (URP), C# · Keyboard (S key), Rigidbody, `AddForce` for explosion.

**Open the project:**

1. Clone the repo:  
   `git clone https://github.com/yhn-dm/multiply_unity.git`
2. Open the cloned folder in **Unity Hub** as an existing project.
3. Open **Assets/Scenes/SampleScene.unity** and ensure the scene object with **CrossBuilder** has **Cube Prefab** assigned in the Inspector.
4. Press **Play**, then press **S** to build the cross and watch the explosion.

---

*Educational / assignment project — procedural 3D cross with colored tips and explosion (SUPVINCI 2025–2026).*
