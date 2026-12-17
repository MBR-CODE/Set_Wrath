# Set Wrath

My first full game: a third-person action boss fight set in Ancient Egypt, built solo in **Unity and C#**. Fight through undead guardians, claim the Sacred Gear, and face Set, the god of chaos, in a boss battle.

![Set Wrath combat](Set_Wrath_combat.gif)

▶ **[Watch the 1-minute gameplay video](https://youtu.be/ApucY4TMpOk)** · 🎮 **[Download the playable Windows build (v1.0)](https://github.com/MBR-CODE/Set_Wrath/releases/tag/v1.0)**

| | | |
|---|---|---|
| ![Boss fight](Set_Wrath_boss_wide.jpg) | ![Combat](Set_Wrath_combat_closeup.jpg) | ![Awakening cutscene](Set_Wrath_cutscene.jpg) |

---

## Features

- **Three-hit combo system:** attacks are driven by animation events; clicking inside the combo window queues the next, stronger hit (10 → 20 → 30 damage). Each swing damages an enemy only once.
- **Directional blocking:** blocking only works against attacks from a 120° arc in front of the player. Blocked Undead attacks stun the attacker; hits from the side or behind still land.
- **Target lock-on:** locks onto the nearest on-screen enemy and releases automatically when the target leaves the screen or dies.
- **Camera-relative movement** with root motion on the ground and code-driven movement in the air or while locked on.
- **Undead enemies:** NavMesh pursuit with root motion, attack combos, hit reactions and stuns.
- **Set boss AI (Unity Behavior Graph):** stomp and jump attacks with unblockable area damage, undead summoning, and a meteor shower with distance-based damage falloff.
- **Boss intro cutscene** with Cinemachine camera transitions.
- **Progression and UI:** Sacred Gear pickup unlocks combat, floating damage numbers colored by combo level, health bars, and victory/defeat screens.

## Controls

| Input | Action |
|---|---|
| WASD | Move |
| Shift | Sprint |
| Space | Jump |
| Left Mouse | Attack (click in rhythm for the combo) |
| Right Mouse | Block (face the attacker) |
| Tab | Lock on to target |

## Tech

- Unity 6 (URP), C#
- Unity Behavior (Behavior Graph) for Set's AI
- NavMesh, Animator with animation events and an upper-body avatar mask
- Cinemachine, Input System, TextMesh Pro

## Where the code is

All gameplay code is mine: 20 C# scripts, about 1,500 lines.

| Folder | Scripts |
|---|---|
| `Assets/` | GameManager, SetCutscene, KillPlane |
| `Assets/EgyptianPlayer/` | Controller, PlayerCombat, PlayerBlock, PlayerHealth, SacredGearPickup, Egyptian Khopesh/Khopesh |
| `Assets/Enemies/Seth/` | SetController, SetCombat, SetHealth, SetSummoning, Meteor/MeteorController, SetBehaviour (Behavior Graph) |
| `Assets/Enemies/Undead Enemy/` | UndeadController, UndeadCombat, Undead Health, ArmHitbox |
| `Assets/UI/` | Billboard, FloatingText |

Animator controllers, the scene, terrain data and prefab setups are also included.

## Opening the project

Third-party art, animation and audio are **not included** in this repository because their licenses don't allow redistribution. The project will open, but models, effects and sounds will be missing. **To play the game, use the build in [Releases](https://github.com/MBR-CODE/Set_Wrath/releases/tag/v1.0).**

If you have the original asset packages:

1. Clone the repo and open it in Unity 6 (see `ProjectSettings/ProjectVersion.txt`). Packages install automatically.
2. Import the asset packages listed in Credits.
3. Run `git checkout -- Assets` to restore my versions of the Undead, Khopesh and Asteroid prefabs, which the packages overwrite.
4. Open `Assets/Scenes/SampleScene.unity`.

## Credits

- **3D models, props, terrain layers, skyboxes and some particle effects:** asset packages provided for the Game Programming course at AAST
- **Character animations:** Mixamo
- **Fire VFX:** Free Fire VFX URP by Vefects (Unity Asset Store)
- **Sound effects and music:** free-use audio
- **UI art:** my own work and AI-generated images

## Development notes

Built as my final project for the Game Programming course at AAST (2026). I designed, built and tuned all gameplay systems myself, and used AI assistants for help with parts of the player controller and combat scripts.
