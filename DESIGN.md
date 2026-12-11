# Voltage — 2D Circuit Puzzle-Platformer

School physics project (50-point rubric) built in Unity (C#). A 2D side-view puzzle-platformer that teaches high school electricity physics through interactive wire routing, live circuit readouts, material conductivity puzzles, and shock-power time penalties.

## Core Loop
1. Explore a 2D side-view level containing power sources, circuit nodes/terminals, puzzle targets (doors, lifts, exits), and conductive/insulative surfaces.
2. Place wire segments between valid points within a limited **wire length budget**.
3. Power propagates through connected nodes and wires (graph traversal / BFS) whenever a continuous conductive path exists.
4. Touching live wires or conducting electricity applies a **shock penalty**: deducts remaining level time proportional to electrical power ($P = V \cdot I$) and material conductivity, and briefly stuns the player.
5. Energize required nodes/targets before the level timer hits zero to complete the level and view a short physics takeaway.

## In-Game Physics Teaching Systems
To ensure the game itself actively teaches high school physics (30/50 rubric points across accuracy and explanation):
- **Live Circuit HUD Readout (`CircuitHUD.cs`):**
  - Displays current circuit status (**OPEN** vs. **CLOSED**), **Voltage ($V$)**, **Current ($I$)**, **Resistance ($R$)**, and **Power ($P = V \cdot I$)** for the active/selected circuit.
  - Displays the live **Shock Cost Preview** (e.g., `P = 24W → -2.4s on contact`) and remaining **Wire Budget** + **Level Timer**.
- **In-World Concept Signposts (`LevelTipTrigger.cs`):**
  - Short, readable terminal labels or world signposts introducing the exact physics rule being tested in that room (without walls of text).
- **End-of-Level Physics Takeaway (`LevelCompleteUI.cs`):**
  - Displays a 2–3 sentence summary connecting the player's solution to the underlying physics formula/principle before advancing to the next level.

## Level-by-Level Physics Progression
- **Level 1 — Open vs. Closed Circuits:**
  - *Mechanic:* Route wire from a power source across a broken gap to energize a door terminal.
  - *Physics Taught:* Current only flows along an unbroken, continuous conductive loop; an open gap stops power propagation.
  - *End-of-Level Takeaway:* "A circuit must form a complete, unbroken conductive path for electric current to flow from the source to a load."
- **Level 2 — Conductors vs. Insulators:**
  - *Mechanic:* Navigate around live metal platforms and water pools using rubber blocks and dry wood platforms as safe stepping stones.
  - *Physics Taught:* Conductors (metals, ion-rich water) have mobile charge carriers and low resistance; insulators (rubber, dry wood) resist charge flow and protect against shock.
  - *End-of-Level Takeaway:* "Materials with free-moving charges (like metals and impure water) conduct current easily, while insulators (like rubber and dry wood) block current flow."
- **Level 3 — Electrical Power & Shock Cost ($P = V \cdot I$):**
  - *Mechanic:* Choose between routing around a high-voltage/high-current line ($24\text{ V}, 1.5\text{ A} = 36\text{ W}$) or crossing a low-power branch ($12\text{ V}, 0.5\text{ A} = 6\text{ W}$).
  - *Physics Taught:* Electrical power $P = V \cdot I$ measures energy transferred per second; higher voltage or current increases power and shock severity.
  - *End-of-Level Takeaway:* "Electrical power ($P = V \cdot I$) determines how fast energy is delivered—higher voltage or current produces greater power and a heavier shock penalty."
- **Level 4 — Resistance, Current & Strategic Trade-Offs ($I = V / R$):**
  - *Mechanic:* Limited wire budget forces a choice between a longer, higher-resistance safe detour or acting briefly as a "human fuse" to bridge a gap at a calculated time cost.
  - *Physics Taught:* Ohm's law ($I = V / R$) links voltage, resistance, and current; lower resistance paths carry more current, and the human body conducts moderately due to water and electrolytes.
  - *End-of-Level Takeaway:* "By Ohm's law ($I = V / R$), reducing resistance increases current. Your body can complete a circuit, but conducting current costs energy and time."

## Planned Scripts (`Assets/Scripts/`)
- `PlayerController2D.cs` — Side-view movement (walk/jump) and brief stun state during shocks.
- `CircuitNode.cs` — Node/terminal state (`isPowered`, source/target flags, voltage/resistance values, connected wires).
- `WireSegment.cs` — Wire connection between two endpoints/nodes, length, resistance, and `isLive` state.
- `CircuitSolver.cs` — Propagates power from active sources through connected nodes and wires; computes circuit $V$, $I$, $R$, and $P = V \cdot I$.
- `WirePlacementController.cs` — Handles placing/clearing wires and enforcing the remaining wire length budget.
- `ShockReceiver.cs` — Detects contact with live wires/conductors, applies conductivity multiplier (e.g., water/metal), deducts time (`power * penaltyScale`), and triggers stun.
- `LevelTimer.cs` — Tracks remaining time, win/lose/reset states.
- `CircuitHUD.cs` — Updates live HUD readouts ($V$, $I$, $R$, $P$, Open/Closed state, wire budget, timer, and shock cost).
- `LevelData.cs` / `LevelCompleteUI.cs` — Stores each level's signpost text, target physics concept, and end-of-level takeaway summary.

## Scope & Rubric Reminders
- Keep visuals clean and high-contrast: unpowered wires/nodes vs. glowing live wires/nodes, clear hazard tinting on wet/metal surfaces.
- Keep all physics formulas and units accurate ($V$ in volts, $I$ in amperes, $R$ in ohms, $P$ in watts).
- Pair the 4 playable levels with the 10-question classmate worksheet + answer key for the 50-point rubric.

## Current Build Status & Controls
- **Working Prototype:** Side-view movement/jump (`GroundCheck` tuned) and basic `CircuitSolver` propagation from a powered source node to connected `CircuitNode` and `WireSegment` objects are verified in `Sandbox.unity`.
- **Grid & Source Toggle:** Blocks, nodes, and wire endpoints align to a 1-unit grid, with support for toggling source power ON/OFF during testing and puzzles.

## Hosting & School Network Access
- **WebGL Hosting:** Publish the Unity WebGL build via GitHub Pages (`https://<username>.github.io/<repo-name>/`) and request school IT allowlisting if blocked by the campus filter.