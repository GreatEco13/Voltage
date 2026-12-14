# Voltage — 2D Circuit Puzzle-Platformer

School physics project (50-point rubric) built in Unity (C#). A 2D side-view puzzle-platformer that teaches high school electricity physics through interactive wire routing, live circuit telemetry, conductivity puzzles, and power-based shock penalties.

---

## Core Loop

1. Enter a puzzle room containing power sources, circuit nodes, puzzle targets (doors, lifts, exits), and conductive/insulative terrain.
2. Pilot a utility drone through the level while managing a limited wire-length budget.
3. Place wire connections between valid circuit nodes to create conductive paths.
4. Circuit power propagates through connected nodes and wires using graph traversal whenever a continuous conductive route exists.
5. Contact with energized conductive terrain knocks back and temporarily stuns the drone. Power-based timer penalties are planned for a later milestone.
6. Energize all required targets before time expires to unlock the exit and view the level's physics takeaway.

---

## Player Movement System

### Utility Drone

The player controls a compact repair drone equipped with omnidirectional hover thrusters.

The drone is intentionally designed around precision movement rather than traditional platformer running and jumping.

### Controls

- W / Up Arrow = Ascend with upward thrust
- S / Down Arrow = Descend by disabling lift and allowing gravity to pull the drone down
- A / Left Arrow = Move Left
- D / Right Arrow = Move Right

### Flight Model

- Horizontal movement and ascent use thrusters; holding S disables lift rather than applying downward thrust
- Full 2D hover movement while lift is active
- Velocity damping for precise control
- No traditional jump mechanic
- Designed for wire placement and circuit navigation
- Optimized for keyboard controls on Chromebook WebGL builds
- A separate thruster sprite animates independently of the drone sprite, using hover, movement, or strong-ascent frames
- Thruster rendering is disabled while stunned

---

### Drone Thruster Animation

`DroneThrusterAnimator.cs` reads `PlayerController2D.MovementInput`, `IsStunned`, `IsGrounded`, and `IsIntentionallyDescending`; it does not change movement or physics. `PlayerController2D` checks a small overlap circle at its `GroundCheck` transform against `groundLayers` (Sandbox uses the `Floor` layer). State priority is stun, grounded, intentional descent, ascent, movement, then hover. Thrusters are disabled while stunned, grounded, or intentionally descending. Natural falling without S held remains distinct and uses the hover or movement row based on input. The movement row covers horizontal and diagonal input; the ascent row is selected when upward input is greater than its horizontal component.

To prepare the sprite sheet, import it as a Sprite with `Sprite Mode: Multiple`, `Filter Mode: Point`, and compression disabled. In Sprite Editor, slice it as a 4-column by 3-row grid, then apply. Set `thrusterFrames` to 12 and drag the sliced sprites into the array left-to-right, top-to-bottom. If the sheet has padding or gutters, use a custom grid slice matching its cell size. Keep the pivot consistent across all 12 sprites to prevent visual position jumps between frames.

The Sandbox Player's `DroneThrusterAnimator` has the 12 sliced frames assigned in row-major order. Keep the separate `Thruster Visual` child as a renderer only; a second animator on the same renderer can override the populated component.

`thrusterOffset` positions the renderer in world units relative to the drone origin, rotated with the drone but unaffected by the drone transform scale or sprite bounds. Adjust X/Y during Play Mode; the cyan gizmo marks the resulting location. `frameRate` is the base frames-per-second value; each state multiplies it by `hoverFrameRateMultiplier`, `moveFrameRateMultiplier`, or `ascendFrameRateMultiplier`. `flipWithDirection` mirrors frames when horizontal input points left.

---

## Shock & Stun System

### Electrical Shock Calculation

Electrical danger is based on circuit power:

P = V × I

where:

- V = Voltage (Volts)
- I = Current (Amperes)
- P = Power (Watts)

### Current Shock Response

Touching an energized conductive surface:

1. Applies a configurable knockback.
2. Disables drone thrusters and ignores player controls during the stun.
3. Causes the drone to fall under gravity.
4. Restores hover control after recovery.

Conductive surfaces become energized when their connected circuit node is powered. Small conduit wires show current flow but are not hazards. Timer penalties based on P = V × I are not implemented yet.

### Design Goal

The player should eventually feel the difference between low-power and high-power circuits.

Future power-based shock scaling can provide:

- Larger time penalties
- Longer stun durations
- Greater navigation risk

This directly teaches the relationship:

P = V × I

through gameplay instead of text alone.

---

## Circuit Visualization

### Circuit Nodes

Unpowered nodes:

- Dark metallic housing
- Dim inactive core

Powered nodes:

- Bright yellow energized core
- Visible glow effect

### Wire Appearance

To maximize readability, wires are represented as a chain of grid-aligned conduit segments rather than realistic cables.

#### Unpowered State

- Dark gray dotted-box appearance
- Slight transparency
- No glow

Visual reference:

□ □ □ □ □

#### Powered State

- Bright cyan glow
- High visibility
- Clearly communicates active current flow

Visual reference:

■ ■ ■ ■ ■

### Shader-Based Electrical Effects

The project uses lightweight, unlit URP 2D shaders without post-processing:

| Material | Shader | Used by |
|----------|--------|---------|
| `ConduitEnergy.mat` | `Voltage/Conduit Energy` | Powered conduit segments |
| `PoweredNode.mat` | `Voltage/Powered Node` | Powered circuit nodes |
| `ConductiveSurface.mat` | `Voltage/Conductive Surface` | Energized metal, water, and other hazards |
| `PoweredDoor.mat` | `Voltage/Powered Door` | Powered barriers |

Assign the materials in the matching component's Inspector field. Each component updates shader state through a `MaterialPropertyBlock`, so runtime power changes do not create per-object material instances. A GameObject that has both `CircuitNode` and `ConductiveSurface` shares one `SpriteRenderer`; assign `ConductiveSurface.mat` there and leave `CircuitNode.poweredNodeMaterial` empty. Conduit segment positions are normalized along the generated path and reversed when the solver reports flow from `nodeB`; the shader uses this source-relative position and flow sign for its moving highlight.

Tune `flowSpeed`, `glowStrength`, and `energyColor` on `WireSegment`; `glowPulseSpeed`, `glowStrength`, and `emissionColor` on `CircuitNode` and `PoweredDoor`; and `glowPulseSpeed`, `glowStrength`, and `energizedColor` on `ConductiveSurface`. Each material also exposes its shader properties for preview and material-level tuning; assigned component values take precedence at runtime.

### Visual Design Goals

- Instantly readable circuit routes
- Compatible with 32×32 pixel art
- Easy identification of powered paths
- Strong visual contrast between active and inactive circuits
- Inspired by the readability of Mario-style dotted blocks

---

## In-Game Physics Teaching Systems

### Live Circuit HUD (`CircuitHUD.cs`)

Displays:

- Circuit State (OPEN / CLOSED)
- Voltage (V)
- Current (I)
- Resistance (R)
- Power (P = V × I)
- Shock Cost Preview
- Remaining Wire Budget
- Remaining Level Time

Example:

P = 24 W → Contact Cost: -2.4s

### Level Signposts (`LevelTipTrigger.cs`)

Short in-world signs and terminal readouts explain the physics concept currently being tested.

### End-of-Level Takeaways (`LevelCompleteUI.cs`)

Each room ends with a concise 2–3 sentence summary connecting the player's solution to the relevant electricity concept.

---

## Level Progression

### Level Exit

Add `ExitTrigger` and a `BoxCollider2D` to an exit-area GameObject. The component configures the collider as a trigger. Leave `requiredNode` empty for an always-active exit, or assign a `CircuitNode` to require power. Set `levelCompleteMessage` to the room's physics takeaway. Entering the valid exit pauses gameplay, shows a completion overlay, and invokes `onLevelCompleted` for future scene or level-flow listeners. The takeaway field can later be populated from `LevelData`.

### Camera and Background Polish

`CameraFollow2D` uses a short `followSmoothTime` and `cameraOffset` to track the Player. Assign an optional `BoxCollider2D` to `cameraBounds` to clamp the orthographic camera inside level bounds; the camera centers on an axis if its view is larger than the bounds on that axis. The Sandbox camera uses the Player and keeps bounds unassigned until a room-specific bounds collider is authored.

`CameraBackgroundGradient` supplies the three-color background. For additional decorative sprite layers, add `BackgroundParallax2D` to each layer, assign the camera (or leave `cameraTarget` empty to use the Main Camera), then tune `parallaxFactor`. Pixel snapping is enabled by default; set `pixelsPerUnit` to the background art's PPU.

Small, one-shot electrical sparks are emitted when a `ConductiveSurface` becomes energized, a `PoweredDoor` opens, or the player is stunned. The lightweight unlit particle material is created once and shared; the bursts use eight short-lived particles and do not cast or receive shadows.

### Level 1 — Open vs Closed Circuits

Puzzle:
Connect a power source to an exit terminal by completing a broken circuit.

Physics:
Current only flows when a conductive path is complete.

Takeaway:
A circuit must be closed for electric current to flow.

---

### Level 2 — Conductors vs Insulators

Puzzle:
Navigate around energized metal surfaces and conductive water while using insulating materials as safe paths.

Physics:
Conductors allow charge movement while insulators resist current flow.

Takeaway:
Different materials affect how electricity moves through a system.

---

### Level 3 — Electrical Power

Puzzle:
Choose between routing near a high-power circuit or taking a safer low-power route.

Physics:
P = V × I

Takeaway:
Increasing voltage or current increases electrical power and hazard severity.

---

### Level 4 — Resistance and Current

Puzzle:
Limited wire budget forces a choice between high-resistance safe routes and low-resistance dangerous shortcuts.

Physics:
I = V / R

Takeaway:
Reducing resistance increases current for a fixed voltage, increasing overall power.

---

## Script Architecture

| Script | Responsibility |
|----------|----------|
| `PlayerController2D.cs` | Hover-drone movement, damping, visual-only idle bob, movement input state, stun state, recovery handling |
| `DroneThrusterAnimator.cs` | Sprite-sheet thruster animation and independent world-unit positioning based on drone movement/stun state |
| `CameraFollow2D.cs` | Smooth, offset camera tracking for the utility drone |
| `CameraBackgroundGradient.cs` | Lightweight three-color background gradient rendered as a sprite |
| `BackgroundParallax2D.cs` | Pixel-snapped camera-relative motion for decorative background sprite layers |
| `CircuitNode.cs` | Node state, source/target flags, voltage/resistance data, and powered-node shader controls |
| `SpriteVariation.cs` | Deterministic, weighted sprite selection with sparse special-variant spacing for any sprite renderer |
| `WireSegment.cs` | Connection between nodes, length tracking, resistance, live state, and directional conduit shader controls |
| `CircuitSolver.cs` | Power propagation, graph traversal, circuit calculations |
| `WirePlacementController.cs` | Wire placement/removal and wire-budget enforcement |
| `PoweredDoor.cs` | Opens when its target node is powered, disables its collider, optionally slides upward, and drives its powered-door shader |
| `ConductiveSurface.cs` | Reads power from an assigned or same-object `CircuitNode`, drives its energized-surface shader, and exposes hazard properties |
| `ElectricalSparkEmitter2D.cs` | Creates lightweight one-shot sparks on energized surfaces, opening doors, and new stuns |
| `ExitTrigger.cs` | Completes the room when the player enters a valid exit, pauses gameplay, shows the physics takeaway, and exposes a completion event |
| `ShockReceiver.cs` | Detects contact with energized conductive surfaces and triggers knockback/stun |
| `LevelTimer.cs` | Countdown timer and fail/win logic |
| `CircuitHUD.cs` | Live display of V, I, R, P, circuit state, timer, and wire budget |
| `LevelTipTrigger.cs` | Physics tutorial signposts |
| `LevelData.cs` | Level metadata and learning objectives |
| `LevelCompleteUI.cs` | End-of-level physics takeaway screen |

---

## Current Build Status

### Complete

- Hover-drone movement implemented and tuned
- Circuit graph propagation working
- Powered node visualization working
- Powered wire visualization working
- Runtime source power toggling supported

### In Progress

- Shock and stun system
- Dotted conduit wire visuals
- Wire placement and wire-budget system

### Upcoming

- Circuit HUD
- Physics signposts
- Level content creation
- WebGL deployment testing on Chromebook hardware

---

## Technical Constraints

### Grid

- 1 Unity Unit = 1 Grid Cell
- 32 × 32 Pixel Tile Size

### Sprite Import Settings

- Pixels Per Unit: 32
- Filter Mode: Point (No Filter)
- Compression: None

### Deployment

- Unity WebGL
- GitHub Pages Hosting
- Chromebook-compatible performance target

### Grid-Routed Conduit Wires

Wire connections do not render as straight lines.

When two nodes are connected, the game calculates the shortest valid grid path between them.

Rules:

- Wires move cell-to-cell along the level grid.
- Wires cannot pass through blocking terrain.
- Wires may travel horizontally or vertically.
- Diagonal movement is not allowed.
- The shortest valid route is selected.
- Each grid cell in the route displays a conduit segment sprite.

This creates a readable stair-step circuit appearance while preserving puzzle clarity.

### Future Improvement:
Conduit flow should be calculated from graph propagation distance from active source nodes rather than edge traversal order, ensuring all conduit animations naturally move away from the source through complex multi-node networks.