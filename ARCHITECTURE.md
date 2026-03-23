# Architecture

## Current Demo Shape

The current project is intentionally small and scoped to a shared-room multiplayer demo.

- `NetworkConnectionManager` starts Fusion, creates the runner, configures Photon Voice, spawns players, and updates the HUD.
- `SimpleNetworkPlayer` is the only gameplay-facing `NetworkBehaviour`. It applies authoritative movement and rotation through Fusion's `NetworkCharacterController`.
- `DesktopPlayerInput` owns keyboard and mouse capture.
- `PlayerPresentation` owns local-only camera, audio listener, avatar visibility, and camera pitch.
- `MultiplayerSessionConfig` and `MultiplayerProjectConstants` hold tunable values instead of scattering literals through runtime code.

This keeps network session code separate from local control and presentation, which is enough for a 2 to 4 player shared-room demo.

## What Changes For 100 Concurrent Users

Supporting around 100 users would require a different topology and stricter bandwidth control.

1. Move away from `GameMode.Shared` to a hosted or dedicated-server model.
   Shared authority is fine for a tiny prototype, but not for large rooms where trust, migration, and conflict resolution matter.

2. Add interest management.
   Clients should only receive avatar state for nearby or relevant players instead of every user in the room.

3. Reduce replicated state per avatar.
   For a large room, keep only the minimum transform state, compress what is sent, and lower the update rate for distant players.

4. Split voice into proximity-based groups or sub-rooms.
   A single voice room with 100 active talkers is not practical. Voice should be spatialized or partitioned by area, team, or channel.

5. Introduce room partitioning.
   Instead of one giant shared room, shard users across instances or zones and move them between zones as needed.

6. Add production operations.
   Large sessions need metrics, disconnect recovery, moderation controls, and deployment automation for server capacity.

That extra complexity is not necessary for the current project scope. The implementation is intentionally optimized for clarity and fast local verification.
