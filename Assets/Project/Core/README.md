# Core

The domain logic of the Hologram Pyramid Kit: **what an input means and what should happen**.
Intended to be pure C# without Unity dependencies, so everything here can be unit-tested
without a scene or Play mode (see *Known limitations* for the current state).

## Rules
- **No Unity:** no `UnityEngine`, no `Time.time`, no `Debug.Log`. Time is passed in as `now`.
- **Decisions live here, not in MonoBehaviours.** Unity code only measures input and shows output.
- **Events, not states:** something that happens once (clap, blow, light trigger, text sent)
  is true for exactly one frame, or kept as *pending* until it is consumed.

## Folders

### Contexts/
Data shared between the steps of one frame. Written by controllers, read by reactions and UI.
- **ActionContext**: the actions of this frame (clap, blow, light), from sensors, buttons and remotes alike.
- **TextContext**: the text currently shown.
- **MeasurementContext**: the raw measurements of this frame (peak, RMS, brightness).
- **EffectsContext**: visual effects requested in this frame (e.g. snowfall for the snowman).
  Written by reactions, read by the effect renderers.

### Controllers/
Connect inputs to the contexts. One controller per area.
- **ActionController**: triggers actions directly, without sensors (on-screen buttons, manual taps).
  They end up in the ActionContext exactly like a detected clap, blow or light.
- **SensorController**: sensor features for the UI: recalibration and double-clap feedback.
- **SensorOptInController**: whether the user has enabled the sensors (Beta).
- **TextController**: text input and its length limit.

### DomainSensors/
Turn measurements into events.
- **SensorHandler**: facade over all sensors and the calibration. The rest of the app only talks to this.
- **ClapSensor**: detects a single clap from the ratio RMS/background (IDLE → LISTENING → ECHO).
- **DoubleClapSensorDecorator**: wraps an `IClapSensor`; fires only for two claps 0.2–1.0 s apart.
  Exposes which claps of the current round happened, for UI feedback.
- **IClapSensor**: lets the decorator wrap any clap sensor, and lets tests use a fake.
- **BlowSensor**: detects a sustained blow (minimum duration, short gaps allowed, minimum peak).
- **LightDomainSensor**: decides "light on" from the measured brightness.
- **BackgroundCalibrator**, **RmsCollector**, **BackgroundCalculator**: measure the background
  noise (median over ~2 s), so detection works on different devices and rooms.

### Hologram/
- **IHologramControls**: what the hologram can be told to do (e.g. switch variant, spin).

### RemoteConnection/
The pure parts of the remote link. The PeerJS transport itself lives in Platform.
- **RemoteProtocol**: limits, host IDs, join links, text cleaning, error messages.
- **PeerEvent**: an event from the connection (connected, message, error, …).
- **IRemoteLinkPlatform**: boundary to the platform-specific transport (browser / editor).

### Services/
- **SensorContextService**: combines sensors, buttons and remotes into the ActionContext each frame.
- **LastActionTimeService**: remembers when each action last happened, for UI feedback.

### ShapesCycling/
- **IShapeCycler**: switching to the next variant.
- **VariantNameCache**: caches the display names of the variants.

### Root
- **IMicrophoneInputHandler**: boundary to the platform microphone (Web / Editor).
- **ShapeFeatures**: which inputs a variant reacts to (e.g. clap), so the UI can show the right tips.

## Data flow

    Platform (measure) → MeasurementContext → SensorHandler ─┐
    UI buttons → ActionController ───────────────────────────┼→ ActionContext → reactions (Features)
    Remote devices → RemoteConnection ───────────────────────┘

## Known limitations / future work
- **Enforce the boundary:** Core should be its own assembly (asmdef / C# project) with
  "No Engine References" and no references to other project assemblies, so imports from
  outside (Unity, Platform, UI) fail at compile time instead of relying on discipline.
- **Leftover Unity usages:** some classes may still use `UnityEngine` types (e.g. `Mathf`, `Debug`)
  without really depending on Unity. These should be replaced (e.g. `MathF`, passing time in)
  before the boundary can be enforced.
- `SensorContextService` still has its old name; it should become `ActionContextService`.
- `IMicrophoneInputHandler` and `ShapeFeatures` could move into a matching subfolder.
- `EffectsContext` exists for a single effect (snowfall); it could become part of the snowman's reaction.
- `ShapesCycling` could be simplified.
