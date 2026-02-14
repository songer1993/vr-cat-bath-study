# VR Cat Bath Study

Unity project for the **playful VR rehabilitation study**, as described in Chapter 6 (*"Supporting Playful Rehabilitation using VR and Force Feedback Gloves"*) of the PhD thesis *"Enhancing Virtual Reality Interactions through Force Feedback: Perception, Tools, and Therapeutic Applications"* by Qisong Wang, University of Cambridge.

This experiment investigates the use of a playful virtual reality game — centred on caring for a virtual cat — for hand rehabilitation exercises. Participants wear the Dexmo haptic glove and perform progressive hand gestures (pinching, grasping, and extended grasping) through feeding, bathing, and drying tasks, with force feedback providing resistive cues during interactions.

## Unity Version

**2019.4.26f1** (LTS)

## Project Structure

```
Assets/
└── VRCatBath/          # Core experiment code
    ├── Cat/            # Virtual cat model, animations, and behaviours
    ├── Cat Body Part/  # Individual body part interaction zones
    ├── Common/         # Shared scripts and utilities
    ├── Demo/           # Demo scenes and configurations
    ├── Feeding Point/  # Feeding task implementation
    ├── Hair Dryer/     # Drying task implementation
    ├── Heart/          # Affection/reward visual feedback
    ├── SimpleInteriorsHouses/  # Interior environment models
    ├── Snack Cube/     # Food item for feeding task
    ├── Stat Indicator/ # Status display UI
    ├── Strength Indicator/  # Force feedback strength display
    ├── Thought Bubble/ # Cat thought bubble UI
    └── Toon Hands/     # Stylised hand models
```

Only the core experiment code is included in this repository. Third-party dependencies must be installed separately (see below).

## Dependencies

### Unity Package Manager (via `Packages/manifest.json`)

These are automatically resolved when opening the project in Unity:

| Package | Version | Purpose |
|---------|---------|---------|
| Oculus XR (Standalone) | 2.38.4 | Oculus headset support |
| XR Legacy Input Helpers | 2.1.7 | VR input compatibility |
| Post Processing | 3.0.3 | Visual post-processing |
| TextMeshPro | 2.1.4 | Text rendering |
| Cinemachine | 2.7.1 | Camera system |
| Timeline | 1.2.18 | Animation sequencing |
| Mathematics | 1.2.1 | Mathematical operations |

### Asset Store / Third-Party (install manually)

| Package | Source | Purpose |
|---------|--------|---------|
| [Dexmo SDK](https://www.dextarobotics.com/) | Dextarobotics | Haptic glove integration and force feedback |
| [Oculus Integration](https://assetstore.unity.com/packages/tools/integration/oculus-integration-deprecated-82022) | Meta (Asset Store) | Oculus VR headset and controller support |
| [MK Toon](https://assetstore.unity.com/packages/vfx/shaders/mk-toon-free-158940) | _MK (Asset Store) | Toon shader for visual styling |
| [MK Glow](https://assetstore.unity.com/packages/vfx/shaders/fullscreen-camera-effects/mk-glow-free-28044) | _MK (Asset Store) | Glow post-processing effect |
| [Animal Controller](https://assetstore.unity.com/packages/tools/animation/animal-controller-pro-170893) | Malbers Animations (Asset Store) | Cat animation controller |
| [Shapes](https://assetstore.unity.com/packages/tools/particles-effects/shapes-173167) | Freya Holmer (Asset Store) | Procedural shape rendering |
| [Evereal VideoCapture](https://assetstore.unity.com/packages/tools/video/video-capture-pro-155255) | Asset Store | In-experiment video recording |
| TextMesh Pro | Unity (auto-imported) | Rich text rendering — import via Window > TextMeshPro |

## Setup Instructions

1. Install **Unity 2019.4.26f1** via Unity Hub
2. Clone this repository
3. Install the third-party packages listed above into the `Assets/` folder
4. Install TextMesh Pro essentials via **Window > TextMeshPro > Import TMP Essential Resources**
5. Open the project in Unity — Package Manager dependencies will resolve automatically
6. Open the demo scene in `Assets/VRCatBath/Demo/`

## Data

Video captures are not included in this repository.

## Licence

Core experiment code is provided for academic reference. Third-party assets are subject to their respective licences and must be obtained separately.
