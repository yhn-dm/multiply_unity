# multiply_unity

[![Unity](https://img.shields.io/badge/Unity-6000.3-000000?logo=unity)](https://unity.com)
[![C#](https://img.shields.io/badge/C%23-239120?logo=c-sharp&logoColor=white)](https://docs.microsoft.com/en-us/dotnet/csharp/)

A small **procedural 3D cross builder** in Unity. Press **S** and watch a diagonal cross (X shape) grow from the center; the tips get random colors, then burst outward in an explosion. Simple, satisfying, and easy to tweak.

---

## What you do

| Goal | Build a cross on demand. Cubes appear along four diagonal branches; the end cubes are colored and, after a short delay, explode from the center. |
|------|--------------------------------------------------------------------------------------------------------------------------------------------------|
| **How** | Press **S** (keyboard) once per run. |

A few things to keep in mind:

- **One build per run** — Hit **S** once to start. The cross builds branch by branch, with a configurable delay between each cube so you can follow the growth.
- **Center plus four arms** — One cube at the center, then four diagonal arms (top-right, top-left, bottom-right, bottom-left) in the XY plane.
- **Only the tips are special** — Just the cubes at the end of each branch get a random color and take part in the explosion; the rest stay neutral.
- **The payoff** — After a configurable delay, every colored cube gets an impulse from the center. They use a Rigidbody with no gravity, so the burst is clean and easy to read.

---

## What’s in the box

- A single script, **CrossBuilder**, handles generation, coloring, and the explosion so the project stays easy to follow.
- The cross is fully procedural: center cube plus four diagonal branches, with spacing √2 so cubes touch at the corners.
- Build is triggered by **S**, and the project supports both the legacy Input API and the new Input System (via `ENABLE_INPUT_SYSTEM`).
- You can tune **Cube Delay** (time between cubes), **Explosion Delay** (wait before the burst), and **Explosion Force** directly in the Inspector.
- End cubes are colored with `Random.ColorHSV`; only those get a Rigidbody and are pushed from the center.
- Everything is driven by one **Cube Prefab** reference; critical paths use null checks to avoid surprises.
- There’s an optional **Reset State** context menu on the component so you can run the sequence again in the same Play session (handy for testing).

---

## Project structure

```
Assets/
├── Scripts/              # Core logic
│   └── CrossBuilder.cs   # Builds the cross on S, colors end cubes, runs the explosion
├── Prefabs/
│   └── CubePrefab.prefab # Base cube (Rigidbody used for colored end cubes)
└── Scenes/
    └── SampleScene.unity  # Main scene — look for the object that holds CrossBuilder
Packages/                 # Unity packages
ProjectSettings/          # Unity project config (Unity 6)
```

---

## For developers

| Script / element | Role |
|------------------|------|
| **CrossBuilder** | Listens for **S** in `Update` and runs `BuildCross()` once per run. Spawns the center cube, then four branches along `(±1,±1,0)` with spacing √2. `CreateCube(position, colorize)` instantiates the prefab and, when `colorize` is true, applies a random color and adds the cube to `coloredCubes`. After the build finishes, it starts `ExplodeAfterDelay()`; when the delay ends, it applies an outward `AddForce` from the center to each colored cube’s Rigidbody. Inspector fields: `cubePrefab`, `branchLength`, `cubeDelay`, `explosionDelay`, `explosionForce`. |
| **Cube prefab** | Base cube; colored end cubes get a Material copy with `Random.ColorHSV` and need a Rigidbody for the explosion (no gravity). |
| **Input** | **S** key: `Keyboard.current.sKey.wasPressedThisFrame` when `ENABLE_INPUT_SYSTEM` is set, otherwise `Input.GetKeyDown(KeyCode.S)`. |

Prefab and numeric settings are configured in the Inspector; the cross is built in the XY plane so it reads clearly from a front-facing view.

---

## Getting started

- **Unity 6** (6000.3.x recommended; the project was created with 6000.3.6f1).
- **Stack:** 3D, Universal Render Pipeline (URP), C#; input via the keyboard (S key); Rigidbody and `AddForce` for the explosion.

**To open and run the project:**

1. Clone the repo:  
   `git clone https://github.com/yhn-dm/multiply_unity.git`
2. Open the cloned folder in **Unity Hub** as an existing project.
3. Open **Assets/Scenes/SampleScene.unity** and make sure the object with **CrossBuilder** has the **Cube Prefab** assigned in the Inspector.
4. Press **Play**, then **S** — the cross will build and the colored tips will explode.

---

*This project was made for the SUPVINCI course (2025–2026) as a small exercise in procedural generation and physics in Unity.*
