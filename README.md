# VR Multiplayer Demo

Small Unity 6 multiplayer scene using Photon Fusion 2 for transform sync and Photon Voice for in-room voice chat.

## Scope

- 2 to 4 simultaneous players
- Shared room spawn flow
- Real-time position and rotation sync
- Smooth transform interpolation through Fusion network rendering
- Photon Voice voice chat between connected clients
- Basic HUD with connection status and room player count

## Optional VR Path

The current implementation uses desktop input for local control so the project is easy to build and verify on a normal development machine.

The networking and presentation layers are separated enough that the local desktop input path can be replaced with XR headset and controller pose input later if you want to take the scene in a more explicit VR direction.

## Project Requirements

- Unity `6000.3.11f1`
- Photon Fusion 2
- Photon Voice 2
- Windows and macOS builds supported

## Main Scene

- `Assets/_Project/Scenes/Simple VR multiplayer.unity`

## Photon Credentials

No production credentials should be committed to a public repository. Use your own free Photon account unless specific test App IDs were provided to you separately.

1. Create a free Photon account at Photon Dashboard.
2. Create one Fusion application.
3. Create one Voice application.
4. Open `Assets/Photon/Fusion/Resources/PhotonAppSettings.asset` in Unity.
5. Paste the Fusion App ID into `AppIdFusion`.
6. Paste the Voice App ID into `AppIdVoice`.
7. Leave the scene in shared mode unless you are intentionally changing the demo topology.

This repo is set up to use separate Fusion and Voice credentials. Do not publish personal production App IDs in a public repository unless you are comfortable rotating them later.

## Build And Run

1. Open the project in Unity `6000.3.11f1`.
2. Open `Assets/_Project/Scenes/Simple VR multiplayer.unity`.
3. Confirm the Photon Fusion and Photon Voice App IDs are set in `Assets/Photon/Fusion/Resources/PhotonAppSettings.asset`.
4. Open `File > Build Profiles`.
5. Choose either `Windows x86_64` or `macOS`.
6. Build the project.
7. Run the built player.

Windows:

- Build a `Windows x86_64` player and launch the generated `.exe`.

macOS:

- Build a `macOS` player and launch the generated `.app`.

## Local Controls

- `Left Mouse`: lock cursor
- `Esc`: unlock cursor
- `WASD`: move
- `Mouse`: look

## Repo Structure

- `Assets/_Project/Runtime/Networking`: Fusion session bootstrap and room lifecycle
- `Assets/_Project/Runtime/Player`: local input, presentation, and networked player movement
- `Assets/_Project/Runtime/UI`: lightweight runtime HUD
- `Assets/_Project/Runtime/Config`: shared config and constants

## Architecture Notes

See `ARCHITECTURE.md` for the current runtime split and what would need to change to support roughly 100 concurrent users.
