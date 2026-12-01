# vsa-consumer-unity

A Unity 6000.6 project that installs the UPM package `com.umpire.unity` ([vsa-unity](https://github.com/MgCohen/vsa-unity)) from its git URL. It holds only a copy of the dice sample of vsa-unity. It is the install check of the package.

## Install

`Packages/manifest.json` has the git URL with the package folder and a release tag:

```json
"com.umpire.unity": "https://github.com/MgCohen/vsa-unity.git?path=/Packages/com.umpire.unity#v0.1.0-preview.29"
```

To test another version of the package, change the part after `#` to a commit, a branch or a tag. Unity installs the package again when the manifest changes.

## Content

| Path | Content |
|---|---|
| `Assets/Samples/DiceGame/` | A copy of `Assets/Samples/DiceGame/` of vsa-unity. See its `README.md` |
| `docs/images/` | Captures of earlier checks |

vsa-unity is the source of the dice sample. Each release copies the dice folder from vsa-unity to this project. Do not change the copy here.

## Rule: the same behavior

The dice sample here must behave the same as the dice sample in vsa-unity. If the behavior is different, the dice sample is no longer a reliable test. Then stop the release, and find the cause before the tag.

## Check

1. Set the manifest URL to the release commit or tag.
2. Copy `Assets/Samples/DiceGame/` from vsa-unity at that commit.
3. Run the PlayMode tests:

```powershell
& "C:\Program Files\Unity\Hub\Editor\6000.6.6f1\Editor\Unity.exe" -batchmode -nographics -projectPath . -runTests -testPlatform PlayMode -testResults TestResults-PlayMode.xml
```

4. Make sure that `DiceGame.PlayTests.DiceGameTests.Two_rolls_show_two_bound_roll_entries` passes, as it does in vsa-unity.
5. To play: open `Assets/Samples/DiceGame/Scenes/MainMenu.unity`, enter Play Mode, press Start, then Roll.

The engine analyzer gives `UMP` warnings for the code comments of the sample. These warnings are expected.
