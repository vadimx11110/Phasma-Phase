# Gorilla Playground (Quest 3 starter)

A small Unity starter for a **Gorilla Tag-inspired** standalone VR prototype. It is an original project and does not include Gorilla Tag assets, maps, sounds, or code.

## What is included
- Physics-based hand locomotion: hands push against colliders to move the player rig.
- Optional left/right hand transforms driven by XR controller tracking.
- A simple setup guide for a Quest 3 project.

## Important: this repository is source code, not an installable APK
GitHub stores the files, but it does not turn Unity source into an Android app by itself. Building a Quest APK normally requires Unity Editor with Android Build Support and the Meta XR/OpenXR packages, or a configured cloud build service. A Quest headset browser cannot run the Unity Editor.

## Unity setup (when you have access to a Unity build environment)
1. Create a Unity 3D project (use a Unity LTS version compatible with the current Meta XR SDK).
2. Install XR Plug-in Management and enable OpenXR for Android. Add the Meta Quest feature group / controller profile as appropriate for your SDK version.
3. Install XR Interaction Toolkit (or wire the controller transforms from your own XR rig).
4. Create a player rig with a Rigidbody, a capsule collider, and two hand transforms.
5. Add `GorillaLocomotion.cs` to the player root. Assign the head and hand transforms, and set the hand radius and locomotion tuning.
6. Ensure the floor, walls, and climbable surfaces have non-trigger colliders.
7. Build for Android/Quest (ARM64, IL2CPP, Vulkan or the graphics API recommended by your installed Meta SDK).

## Files
- `Assets/Scripts/GorillaLocomotion.cs` — core hand-push locomotion component.
- `Assets/Scripts/HandFollow.cs` — optional helper to map a tracked controller pose to a hand visual.
- `Assets/Scripts/README-SETUP.md` — scene wiring and tuning notes.

## Controls
Use the tracked VR controllers. Push a hand into the floor or a wall to propel the rig in the opposite direction. This is a prototype: tune the physics and collision geometry in-headset before treating it as a finished game.

## Safety / comfort
Start with a small play area, guardian boundaries enabled, low movement acceleration, and short test sessions. Stop if you feel discomfort. Do not play near furniture, stairs, pets, or other people.
