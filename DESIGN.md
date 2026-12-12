# Voltage — 2D Circuit Puzzle-Platformer

School physics project (50-point rubric) built in Unity (C#). A 2D side-view puzzle-platformer that teaches high school electricity physics through interactive wire routing, live circuit telemetry, conductivity puzzles, and power-based shock penalties.

---

## Core Loop

1. Enter a puzzle room containing power sources, circuit nodes, puzzle targets (doors, lifts, exits), and conductive/insulative terrain.
2. Pilot a utility drone through the level while managing a limited wire-length budget.
3. Place wire connections between valid circuit nodes to create conductive paths.
4. Circuit power propagates through connected nodes and wires using graph traversal whenever a continuous conductive route exists.
5. Contact with energized conductors applies a power-based shock penalty, deducting level time and temporarily disabling the drone.
6. Energize all required targets before time expires to unlock the exit and view the level's physics takeaway.

---

## Player Movement System

### Utility Drone

The player controls a compact repair drone equipped with omnidirectional hover thrusters.

The drone is intentionally designed around precision movement rather than traditional platformer running and jumping.

### Controls

- W / Up Arrow = Ascend
- S / Down Arrow = Descend
- A / Left Arrow = Move Left
- D / Right Arrow = Move Right

### Flight Model

- Full 2D hover movement
- Velocity damping for precise control
- No traditional jump mechanic
- Designed for wire placement and circuit navigation
- Optimized for keyboard controls on Chromebook WebGL builds

---

## Shock & Stun System

### Electrical Shock Calculation

Electrical danger is based on circuit power:

P = V × I

where:

- V = Voltage (Volts)
- I = Current (Amperes)
- P = Power (Watts)

### Shock Penalty

Touching a live wire or energized conductive surface:

1. Deducts time from the level timer.
2. Applies a brief knockback.
3. Disables drone thrusters.
4. Temporarily removes player control.
5. Causes the drone to fall under gravity.
6. Restores hover control after recovery.

### Design Goal

The player should physically feel the difference between low-power and high-power circuits.

Higher-power circuits create:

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
| `PlayerController2D.cs` | Hover-drone movement, damping, thruster control, stun state, recovery handling |
| `CircuitNode.cs` | Node state, source/target flags, voltage/resistance data, visual state |
| `WireSegment.cs` | Connection between nodes, length tracking, resistance, live state, dotted conduit visuals |
| `CircuitSolver.cs` | Power propagation, graph traversal, circuit calculations |
| `WirePlacementController.cs` | Wire placement/removal and wire-budget enforcement |
| `ShockReceiver.cs` | Shock detection, timer penalties, knockback, thruster shutdown, stun triggering |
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