# Unity Mobile Boilerplate

Template for z9Studio mobile games (iOS + Android) on **Unity 6.3 LTS** (`6000.3.31f1`).
Lean on purpose: it ships the mobile defaults and architecture most studios use, and no game code.

## What's inside

| Area | Choice | Why |
|---|---|---|
| Rendering | URP, mobile asset (no HDR, MSAA 2x, 30 m shadows) | Standard mobile pipeline; cuts GPU bandwidth on tile-based GPUs |
| Frame pacing | `targetFrameRate = 60`, `vSyncCount = 0`, incremental GC | Even frame times, fewer GC hitches |
| Builds | IL2CPP, ARM64, Linear color, Android App Bundle | Store requirements and the faster backend |
| DI | [VContainer](https://github.com/hadashiA/VContainer) 1.20 | Fastest Unity DI, low GC, source generator |
| Async | [UniTask](https://github.com/Cysharp/UniTask) 2.5 | Zero-allocation async/await |
| Content | Addressables 2.10 | Asset delivery and memory control |
| Input | Input System 1.20 (only) | Touch, gamepad, rebinding |
| UI | uGUI + TextMeshPro, `SafeArea` component | Notches and home indicators handled |
| Code layout | Assembly definitions: `Game.Runtime`, `Game.Editor`, `Game.Tests.EditMode` | Faster compiles, enforced dependencies |
| CI | [GameCI](https://game.ci): tests on every PR, Android + iOS builds on `v*` tags | Free, Docker-based |
| Git | Official Unity `.gitignore`, LFS for binaries, UnityYAMLMerge | Clean diffs and merges |

```
Assets/_Project/        # all your own content; third-party assets stay outside
  Scripts/Runtime/      # Bootstrap, GameLifetimeScope, GameEntryPoint, SafeArea
  Scripts/Tests/EditMode/
  Editor/               # ProjectSetup (one-time mobile setup), BuildScript (CI)
  Art/ Audio/ Prefabs/ Scenes/ Settings/
```

## How the app starts

`Bootstrap` runs before the first scene (`RuntimeInitializeOnLoadMethod`), sets frame pacing, and creates
`GameLifetimeScope` (VContainer root, `DontDestroyOnLoad`). That scope runs `GameEntryPoint.StartAsync`:
load your first screen there. No scene has to carry managers, so any scene can be played directly in the editor.

## First use

1. Click **Use this template** on GitHub, clone it, and install Git LFS (`git lfs install`).
2. Open it with Unity Hub (6000.3.x). On first open `ProjectSetup` creates the URP asset, the Boot scene and the
   mobile player settings, and switches input to the Input System. **Restart the editor** when it asks.
   You can re-run it from **Tools > Game > Apply Mobile Project Setup**.
3. Change the bundle id (`com.z9studio.game`) and product name in Player Settings.
4. Commit everything Unity generated: `ProjectSettings/`, `Packages/packages-lock.json`, `Assets/**/*.meta`.

### Merging scenes and prefabs

Add to your git config (path for macOS Unity Hub installs):

```
[merge "unityyamlmerge"]
    name = Unity SmartMerge
    driver = "/Applications/Unity/Hub/Editor/6000.3.31f1/Unity.app/Contents/Tools/UnityYAMLMerge" merge -p %O %B %A %A
    recursive = binary
```

## CI

Add repository secrets for your Unity seat ([GameCI activation](https://game.ci/docs/github/activation)):

- Personal (free): `UNITY_EMAIL` + `UNITY_PASSWORD`
- Pro/Plus: `UNITY_EMAIL` + `UNITY_PASSWORD` + `UNITY_SERIAL`
- Enterprise/Industry `.ulf`: `UNITY_LICENSE`

Without secrets the Unity jobs are skipped with a warning, so a new repo starts green.

- Every push/PR: EditMode + PlayMode tests.
- Tag `v1.2.3` or run the workflow manually: Android `.aab` and iOS Xcode project as artifacts, versioned from the tag.

Release signing (Android keystore, iOS certificates via fastlane) is per-game and not included.

## Add when your game needs it

Not included so the template stays small: Localization, IAP, Mobile Notifications, Adaptive Performance,
[MessagePipe](https://github.com/Cysharp/MessagePipe) (pub/sub on VContainer), [PrimeTween](https://github.com/KyryloKuzyk/PrimeTween)
(zero-allocation tweens), analytics and crash reporting.

## References

Built after studying:
[vangogih/unity-empty-project-template](https://github.com/vangogih/unity-empty-project-template) (bootstrap + folder layout),
[Unity Boss Room](https://github.com/Unity-Technologies/com.unity.multiplayer.samples.coop) (VContainer architecture),
[Unity Open Project](https://github.com/UnityTechnologies/open-project-1) (project conventions),
[game-ci/unity-actions](https://github.com/game-ci/unity-actions) (CI),
[github/gitignore Unity](https://github.com/github/gitignore/blob/main/Unity.gitignore).
