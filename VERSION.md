# Change log (version history)

### main
- Initial public release: the three study interfaces only (stimulus animations, practice trials, paper-figure scenes and participant logs removed).
- Parallel Multimodal: successive WoZ spawns now alternate between the yellow and the red ball (`ballPrefab1` was unassigned in the study build).


## Known issues/limitations
- Built and run in the Unity Editor over Meta Quest Link on Windows; standalone Quest builds were not tested.
- The gaze ray needs eye tracking (Meta Quest Pro). Without it, the ray falls back to head-forward.
- Object instantiation in Parallel Multimodal is Wizard-of-Oz (experimenter keys); there is no speech recognition.
- Sequential Speech records nothing in-app.
- Developed with Unity 2022.3.43f1. Newer Unity versions may run the API updater on the Meta XR SDK packages on first open.
