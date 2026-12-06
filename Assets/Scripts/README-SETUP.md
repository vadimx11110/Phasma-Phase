# Scene setup notes

This repository contains scripts only. It is not yet a complete Unity project and cannot be installed directly on Quest.

## Suggested hierarchy

- XR Origin (or your Meta XR rig)
  - Camera Offset
    - Main Camera (assign to `head`)
    - Left Controller / hand pose (assign to `leftHand`)
    - Right Controller / hand pose (assign to `rightHand`)
- PlayerBody (Rigidbody + CapsuleCollider + GorillaLocomotion)

Keep the Rigidbody on the object that represents the player's physical body. The tracked camera and hand poses should be children of the XR rig and should not be parented under a transform that gets moved independently of the tracking origin unless your rig setup requires it.

## Physics checklist

- The floor, walls, and platforms need enabled, non-trigger colliders.
- The player body needs a CapsuleCollider and a Rigidbody.
- Freeze Rigidbody rotation so collisions do not tip the player over.
- Use a dedicated layer for surfaces that hands can push against, then assign that layer in `locomotionLayers`.
- Start with handRadius around 0.10–0.13 metres and conservative movement speeds.
- Test in a clear area with Guardian enabled. This is experimental locomotion; stop if you feel dizzy or uncomfortable.

## Controller tracking

Assign the controller grip/pose transforms from your chosen XR rig. Do not use controller model meshes as the tracking transforms if their local offsets are unusual; use the pose/action transform instead.

## Current limitations

This is a starter script, not a finished Gorilla Tag clone. It does not include a gorilla avatar, forest scene, multiplayer, menus, sound, or a configured Android build. Those should be added as separate project steps.
