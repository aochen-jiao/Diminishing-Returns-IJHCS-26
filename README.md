# Dynamic-Conversation-Meta-XR

Mixed-reality interfaces for **expressing dynamic events** with speech, gaze and gesture. The study conditions for:

> Aochen Jiao, Yuxuan Li, Youpeng Zhang, Hsin-Yi Wang, Jiaxuan Wang, Weitao Xu, Eduardo Velloso, Nuwan Janaka, Shengdong Zhao.
> **Exploring diminishing returns for multimodal dynamic event expression in mixed reality.**
> *International Journal of Human–Computer Studies*, 219 (2027) 103967.
> https://doi.org/10.1016/j.ijhcs.2026.103967

The paper splits a dynamic event into five information blocks (**object, point, time, motion, interaction**). It then compares three ways of expressing an event in MR: *Sequential Speech*, *Sequential Multimodal* and *Parallel Multimodal*. Events come at four complexity levels: single object, synchronous two objects, asynchronous two objects, and two objects with a collision. This repository contains the Unity implementation of the three expression interfaces.

> [!NOTE]
> This is the **interface-only** release. The pre-scripted stimulus animations, their per-event variants and practice trials, the paper-figure scenes, and all participant logs are **not** included. You get the interfaces themselves, ready to reuse or to pair with your own stimuli.

---

## Contents

| Condition (paper §4–5) | Scene | What the participant does |
| --- | --- | --- |
| **Sequential Speech** (unimodal baseline, Fig. 4a) | `Assets/Scenes/SequentialSpeech.unity` | Describes the event verbally inside the virtual room. Nothing is drawn or logged in-app. |
| **Sequential Multimodal** (Fig. 3, Fig. 4b) | `Assets/Scenes/SequentialMultimodal/*.unity` | Speaks while an *information-block panel* prompts each block in turn. Grabs motion bars on a *timeline* to set order, simultaneity and duration. |
| **Parallel Multimodal** (Fig. 2, Fig. 4c) | `Assets/Scenes/ParallelMultimodal.unity` | Names objects by speech and fixates their start position with gaze. Demonstrates trajectories by grabbing and moving the balls with the hands. |

The Sequential Multimodal panel changes with the event type:

| Paper event | Panel scene | Blocks shown |
| --- | --- | --- |
| Event 1: single ball | `SequentialMultimodal/SingleObject.unity` | A object · B start · C motion · D end |
| Event 2: two balls, synchronous<br>Event 3: two balls, asynchronous | `SequentialMultimodal/TwoObject.unity` | A1/A2 · B1/B2 · C1/C2 · D1/D2 (one row per object) |
| Event 4: two balls, collision | `SequentialMultimodal/TwoObjectInteraction.unity` | Same, plus motion split into *before* (C) / *after* (C′) the **Interaction** anchor |

Sequential Speech and Parallel Multimodal use one scene for all four events.

## Requirements

| | Version used in the study |
| --- | --- |
| Unity | **2022.3.43f1** (LTS) |
| Meta XR SDK (All-in-One, UPM) | 77.0.0 |
| XR Interaction Toolkit | 2.6.4 |
| Oculus XR Plugin / OpenXR | 4.2.0 / 1.12.1 |
| Headset | Meta Quest Pro (eye tracking is required for the Parallel Multimodal gaze ray) |
| Host | Windows PC running **Meta Quest Link**. The study ran in the Unity Editor over Link so the experimenter could monitor and drive it live. |

All packages are declared in `Packages/manifest.json`. Unity resolves them the first time you open the project.

## Getting started

1. Clone the repository and open the folder with Unity Hub (Unity 2022.3.43f1).
2. Wait for package import. If prompted, let the Meta XR SDK apply its recommended project settings.
3. Connect the headset through **Meta Quest Link**. For the gaze ray, turn on eye tracking for Link in the Meta Quest Link PC app (*Settings → Beta*), and enable eye tracking on the headset.
4. Open one of the scenes above and press **Play**.

## Using the interfaces

### Sequential Speech
The participant sees the MR room and talks. The app records nothing. In the study, completion time came from the participant saying "start" and "end", and word count from the audio/video recordings.

### Sequential Multimodal: information-block panel + timeline
- **White blocks** are passive prompts reminding the participant what to say next (object → start point → motion → end point).
- **Coloured motion bars** on the timeline are interactive (Meta Interaction SDK hand grab):
  - grab the **bar** and drag it along the timeline to change onset / order (horizontal position), and to overlap bars for simultaneity;
  - grab the bar's **handle** to stretch or shrink it to set duration (`ResizableBlock` deforms the bar's right edge to follow the handle).
- In the interaction layout, the grey **Interaction** block is the anchor separating pre- and post-interaction motion. It can be shifted along the timeline.

Each scene keeps a few inactive copies of its panel; only the active one is used.

### Parallel Multimodal: speech + gaze + gesture
- An **eye-gaze ray** (`EyeTrackingRay`) shows where the participant is fixating. It reads raw Quest Pro eye poses from `OVRPlugin`, falls back to `OVREyeGaze`, then to head-forward.
- **Object instantiation is Wizard-of-Oz** (paper §5.4.1). When the participant names a ball while looking at its start position, the experimenter presses a key and the ball spawns at the gaze hit point. Successive spawns alternate between the yellow and the red ball.
- Making a **pointing hand pose** shows a finger ray (`RayPointSpawner`) that offers the same spawn actions.
- The participant **grabs a ball** (hand grab or distance grab) and moves it to demonstrate the trajectory. `TrajectoryVisualizer` draws the path while the ball is held.

## Experimenter keyboard controls

| Scene | Key | Action |
| --- | --- | --- |
| Sequential Multimodal | `Space` | Start / stop the panel-interaction timer (`PanelLogger`) |
| Parallel Multimodal | `Space` | Start / stop the trial timer and trajectory recording (`ExperimentSceneManager`) |
| | `P` | Pause / resume the whole scene (`Time.timeScale`) |
| | `Y` | **WoZ**: spawn a ball (+ hidden start point) at the gaze hit point |
| | `H` | Spawn an end-point marker at the gaze hit point |
| | `Q` | Show / hide the gaze ray |
| | `T` | Spawn a ball at the finger-ray hit point (while pointing) |
| | `G` | Spawn an end-point marker at the finger-ray hit point (while pointing) |

Keys are serialized fields, so you can rebind them in the Inspector.

## Logged data

Logs are written when Play mode stops (`OnApplicationQuit`). Their folders are git-ignored so participant data is never committed by accident.

**Sequential Multimodal**: `Assets/PanelLogs/<SceneName>/InteractionLog_<yyyyMMdd_HHmmss>.csv`. One row per completed grab while the timer was running:

```
segmentLabel,interactionType,startTime,endTime,initialPosition,finalPosition,initialLength,finalLength
```
`interactionType` is `drag` (bar moved) or `scale` (handle moved). Positions and lengths are along the timeline in the panel's local units. Times are seconds of timer time.

**Parallel Multimodal**: `Assets/ExperimentLogs/event_<yyyyMMdd_HHmmss>.json`:

```jsonc
{
  "startPositions": [{ "objectName": "...", "t": 0.0, "p": {"x":0,"y":0,"z":0} }], // objects tagged "Start"
  "endPositions":   [{ "objectName": "...", "t": 4.2, "p": {...} }],                // objects tagged "End"
  "trajectories":   [{ "objectName": "...", "points": [{ "t": 0.0, "p": {...} }] }], // objects tagged "Movable"
  "elapsedTime": 12.3
}
```
Trajectory points are only sampled while the timer runs, and only when an object has moved more than `minPositionDelta` (default 0.1 mm). Each start/end marker is time-stamped when it first appears.

## Project structure

```
Assets/
├── Scenes/
│   ├── SequentialSpeech.unity
│   ├── SequentialMultimodal/        SingleObject · TwoObject · TwoObjectInteraction
│   └── ParallelMultimodal.unity
├── Scripts/
│   ├── InteractablePanel/
│   │   ├── ResizableBlock.cs                  # stretch a motion bar by its handle
│   │   ├── BlockUnifiedInteractionRecorder.cs # detect drag / scale on a bar
│   │   └── PanelLogger.cs                     # timer + CSV export for the panel
│   ├── EyeTrackingRay.cs                      # gaze ray + WoZ spawning
│   ├── RayPointSpawner.cs                     # pointing-gesture ray + spawning
│   ├── GrabEventDispatcher.cs                 # start/stop trail drawing on grab
│   ├── TrajectoryVisualizer.cs                # draws a grabbed ball's path
│   └── ExperimentSceneManager.cs              # timer + trajectory JSON export
├── Prefabs/          Room, Camera Rig, Interactive Event, Interactive Ball (eye/hand),
│                     Start/End Point, Single, TwoParallel, GrabbableSegment, Hand Poses …
├── Materials/, Images/                        # ball colours, laser, timeline arrows
├── InteractionSDK/   ComprehensiveInteraction.prefab
├── Furniture_ges1/                            # 3D models for the virtual room
└── XR/, XRI/, Oculus/, MetaXR/, Resources/, Plugins/, TextMesh Pro/   # SDK + project settings
```

## Adding your own stimuli

The interfaces don't depend on any particular stimulus. To run a study like the paper's:

1. Build an animation scene for each event (e.g. two balls moving or colliding inside `Room.prefab`), then play it to the participant.
2. Hide the animated objects and load the scene for the assigned condition, so the participant describes the event from memory.
3. Pick the Sequential Multimodal panel that matches the event structure (see the table above).

## Citation

If you use this code, please cite:

```bibtex
@article{jiao2027diminishing,
  title   = {Exploring diminishing returns for multimodal dynamic event expression in mixed reality},
  author  = {Jiao, Aochen and Li, Yuxuan and Zhang, Youpeng and Wang, Hsin-Yi and Wang, Jiaxuan and
             Xu, Weitao and Velloso, Eduardo and Janaka, Nuwan and Zhao, Shengdong},
  journal = {International Journal of Human-Computer Studies},
  volume  = {219},
  pages   = {103967},
  year    = {2027},
  doi     = {10.1016/j.ijhcs.2026.103967}
}
```

## License

This project's own code and assets (scripts, scenes and prefabs) are released under the [MIT License](LICENSE).

Third-party content is **not** covered by the MIT License and keeps its own terms. The Meta XR SDK and other Unity packages are fetched through the Package Manager and are not redistributed here. *TextMesh Pro* resources are © Unity Technologies. The furniture models in `Assets/Furniture_ges1` come from a third-party asset pack.
