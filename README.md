# CameraBlock

A simple UdonSharp script to help event hosts block cameras in their world. It dims the player's view, shows a message informing them cameras are not allowed and tries to block out their camera (which they can bypass by disabling world layer).

- [x] optimized (only runs code if the camera is open)
- [x] no networking
- [x] not vibe coded (AI was consulted especially for shader help)
- [x] tested on Quest

Join the [VRChat test world](https://vrchat.com/home/world/wrld_2ee21767-a274-49b4-b045-12e08732355b/info).

https://github.com/user-attachments/assets/7be05aa6-126e-426d-91c8-8463ba6814c1

It comes with prefabs:

| Prefab                | When the camera is open                                                                                                                                                                                                                         |
| --------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| CameraBlockEverything | 1. Dims the player's view (custom shader)<br />2. Shows a TMP text "No cameras allowed" smoothly attached to their head in a world space canvas<br />3. Covers the camera with a solid black sphere (which can be bypassed with camera masking) |
| CameraBlock           | It does nothing. You need to drag in your own stuff. See "Prefabs" folder for each individual thing.                                                                                                                                            |

## Usage

1. Import into your Unity project
2. Drag the one of the prefabs into the scene and configure if needed

That's it.
