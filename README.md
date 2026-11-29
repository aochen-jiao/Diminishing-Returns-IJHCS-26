# Multimodal dynamic event expression in mixed reality
User interfaces for expressing dynamic events with speech, gaze, and gesture in MR. These are the three study conditions of the paper below: *Sequential Speech*, *Sequential Multimodal* and *Parallel Multimodal*.

- If you find any issues, please create a GitHub [issue](https://github.com/aochen-jiao/Dimishing-Returns-IJHCS-26/issues).


## Publications
- [Exploring diminishing returns for multimodal dynamic event expression in mixed reality](https://doi.org/10.1016/j.ijhcs.2026.103967), IJHCS'27 (open access)
```bibtex
@article{jiao2027diminishing,
  title     = {Exploring diminishing returns for multimodal dynamic event expression in mixed reality},
  author    = {Jiao, Aochen and Li, Yuxuan and Zhang, Youpeng and Wang, Hsin-Yi and Wang, Jiaxuan and Xu, Weitao and Velloso, Eduardo and Janaka, Nuwan and Zhao, Shengdong},
  journal   = {International Journal of Human-Computer Studies},
  volume    = {219},
  pages     = {103967},
  year      = {2027},
  publisher = {Elsevier},
  doi       = {10.1016/j.ijhcs.2026.103967}
}
```


## Contact person
- [Aochen Jiao](https://github.com/aochen-jiao): aochen.jiao [at] sydney.edu.au


## Project links
- Paper: [here](https://doi.org/10.1016/j.ijhcs.2026.103967)
- [Version info](VERSION.md)


## Requirements
- Unity `2022.3.43f1` (LTS)
- Packages, declared in `Packages/manifest.json` and resolved by Unity on first open:
  - Meta XR SDK All-in-One `77.0.0`
  - XR Interaction Toolkit `2.6.4`
  - Oculus XR Plugin `4.2.0` / OpenXR `1.12.1`
- Meta Quest Pro (eye tracking is needed for the Parallel Multimodal gaze ray)
- Windows PC with [Meta Quest Link](https://www.meta.com/help/quest/articles/headsets-and-accessories/oculus-link/). The study ran in the Unity Editor over Link, so the experimenter could monitor and drive it live.


## Installation
1. Clone the repository and open the folder with Unity Hub (Unity 2022.3.43f1).
2. Wait for the packages to import. If prompted, let the Meta XR SDK apply its recommended project settings.
3. Connect the headset through Meta Quest Link. For the gaze ray, turn on eye tracking for Link in the Meta Quest Link PC app (*Settings → Beta*), and enable eye tracking on the headset.


## Application Execution
Open one of the scenes below and press **Play**.

| Conditions | Scene |
| --- | --- |
| **Sequential Speech** (unimodal baseline) | `Assets/Scenes/SequentialSpeech.unity` |
| **Sequential Multimodal** | `Assets/Scenes/SequentialMultimodal/*.unity` |
| **Parallel Multimodal** | `Assets/Scenes/ParallelMultimodal.unity` |

The Sequential Multimodal panel changes with the event type:

| Paper event | Panel scene |
| --- | --- |
| Event 1: single ball | `SequentialMultimodal/SingleObject.unity` |
| Event 2: two balls, synchronous<br>Event 3: two balls, asynchronous | `SequentialMultimodal/TwoObject.unity` |
| Event 4: two balls, collision | `SequentialMultimodal/TwoObjectInteraction.unity` |

Sequential Speech and Parallel Multimodal use one scene for all four events.

### Wizard-of-Oz interface for the Parallel Multimodal condition
- An **eye-gaze ray** (`EyeTrackingRay`) shows where the participant is fixating. It reads raw Quest Pro eye poses from `OVRPlugin`, falls back to `OVREyeGaze`, then to head-forward.
- **Object instantiation is Wizard-of-Oz** (paper §5.4.1). When the participant names a ball while looking at its start position, the experimenter presses a key and the ball spawns at the gaze hit point. Successive spawns alternate between the yellow and the red ball.
- Making a **pointing hand pose** shows a finger ray (`RayPointSpawner`) that offers the same spawn actions.
- The participant **grabs a ball** (hand grab or distance grab) and moves it to demonstrate the trajectory. `TrajectoryVisualizer` draws the path while the ball is held.

### Experimenter keyboard controls

| Scene | Key | Action |
| --- | --- | --- |
| Parallel Multimodal | `Space` | Start / stop the trial timer and trajectory recording (`ExperimentSceneManager`) |
| | `P` | Pause / resume the whole scene (`Time.timeScale`) |
| | `Y` | **WoZ**: spawn a ball (+ hidden start point) at the gaze hit point |
| | `H` | Spawn an end-point marker at the gaze hit point |
| | `Q` | Show / hide the gaze ray |
| | `T` | Spawn a ball at the finger-ray hit point (while pointing) |
| | `G` | Spawn an end-point marker at the finger-ray hit point (while pointing) |

Keys are serialized fields, so you can rebind them in the Inspector.


## References
- [Meta XR SDK for Unity](https://developers.meta.com/horizon/documentation/unity/unity-gs-overview/) and its [Interaction SDK](https://developers.meta.com/horizon/documentation/unity/unity-isdk-interaction-sdk-overview/) (hand grab, distance grab, hand poses, eye gaze)
- [XR Interaction Toolkit](https://docs.unity3d.com/Packages/com.unity.xr.interaction.toolkit@2.6/manual/index.html)
- [TextMesh Pro](https://docs.unity3d.com/Packages/com.unity.textmeshpro@3.0/manual/index.html) (resources © Unity Technologies)
- Furniture models in `Assets/Furniture_ges1` from a third-party asset pack


## License
This project's own code and assets (scripts, scenes and prefabs) are released under the [MIT License](LICENSE). The third-party content listed under [References](#references) is **not** covered by it and keeps its own terms. The Unity packages are fetched through the Package Manager and are not redistributed here.
