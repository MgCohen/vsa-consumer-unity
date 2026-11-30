# vsa-consumer-unity

A Unity 6000.6 project that installs the UPM package `com.umpire.unity` ([vsa-unity](https://github.com/MgCohen/vsa-unity)) from its git URL. It runs the basic Hello sample on the basic shell of the package. It is the install check of the package.

## Install

`Packages/manifest.json` has the git URL with the package folder and a release tag:

```json
"com.umpire.unity": "https://github.com/MgCohen/vsa-unity.git?path=/Packages/com.umpire.unity#v0.1.0-preview.28"
```

To test another version of the package, change the part after `#` to a commit, a branch or a tag. Unity installs the package again when the manifest changes.

## Content

| Path | Content |
|---|---|
| `Assets/Hello/` | The `Hello` module: `GreetRequest`, `GreetResponse`, `GreetHandler`. No engine references. |
| `Assets/HelloApp/HelloShell.cs` | The shell: a `VsaShell`, so `Shell<VsaKernel>` |
| `Assets/HelloApp/Check.cs` | Starts the app, writes `CHECK` lines |
| `Assets/HelloApp/Hello.unity` | The only build scene: `Shell` and `Check` |
| `Assets/Disabled~/DiceGame/` | The dice sample. Unity does not import it. |
| `docs/images/` | Captures of earlier checks |

The basic shell of 0.1.0-preview.28 has no views, factories, `Bound<T>`, `UnityHost`, settings assets or custom definitions. The dice sample uses them, so it stays in `Assets/Disabled~/` until the package has them again. See `MIGRATION-preview.25.md` in vsa-unity, section "Disabled for the basic pass".

## How the sample runs

```mermaid
flowchart LR
    A[Shell.Awake] --> B[Check.Start]
    B --> C[shell.StartApp]
    C --> D[ScannedModules finds Hello]
    D --> E[Shell.Services]
    E --> F[host.SendAsync GreetRequest]
    F --> G[GreetHandler]
```

The shell in `Hello.unity` has "Auto-start app" off, so `Check` calls `StartApp`:

```csharp
shell.StartApp();
var greet = shell.Host.SendAsync(new GreetRequest("unity"));
```

## Check

1. Open the project in Unity 6000.6.6f1.
2. Open `Assets/HelloApp/Hello.unity` and enter Play Mode.
3. Read the Console. It has these lines and no errors:

| Line | Shows |
|---|---|
| `CHECK shell=HelloApp.HelloShell` | The shell owns the app slot |
| `CHECK services-before-start=null` | No app before `StartApp` |
| `CHECK running=yes` | `StartApp` starts the app |
| `CHECK services=set` | `Shell.Services` has the app services |
| `CHECK modules=Hello` | `ScannedModules` finds the module |
| `CHECK request=hello unity` | A request through the host works |
| `CHECK done ok` | All items pass |

The engine analyzer gives `UMP` warnings for the code comments of the sample. These warnings are expected.
