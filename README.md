# The Midnight Express

A playable Unity slot-machine internship assignment set in a vintage railway lounge. The original illustrated cabinet and supplied symbol textures sit within a new deep purple, dusty pink and wine-red presentation. Built with **Unity 6000.6.7f1**. The complete editable project and WebGL build are included.

![Standing in front of the cabinet](Docs/standing-view.png)

## Play the included WebGL build

**[Play the public WebGL game](https://midnight-express-slot.vercel.app/)** — no installation or login required.

Clone the repository. From its root, serve the build over HTTP:

```sh
python -m http.server 8080 --directory Build/WebGL
```

Open http://localhost:8080 in a desktop browser. Do not open index.html directly as a local file. Web output is uncompressed so a simple HTTP server works without custom compression headers. Browser audio begins after an interaction.

## Controls and flow

- **NORMAL PLAY** opens the cabinet with your saved normal balance. Tap the attached red lever, drag it down, or press **Space** to start one spin. A short or cancelled drag returns to rest.
- **FIVE-SPIN JOURNEY** starts a separate challenge with **500 simulated credits**, a fixed **25-credit stake**, and exactly **five spins**. The menu offers Resume while it is unfinished and View Journey Results after completion.
- A journey results ticket shows the final credits, biggest win and winning-spin count. **PLAY AGAIN** asks before restarting. Normal-play credits are separate.
- The cabinet moves closer to show the live reels. Symbols stop left to right, each with its own settling animation and musical pop.
- The handle completes its pull and return before the zoom starts. If it stays still, check that **Reduced Motion** is **OFF** in Settings; that option intentionally suppresses the swing.
- Three identical central symbols show a **WINNING TICKET**, the three matching symbols, and a payout count-up. **COLLECT REWARD** transfers the win to the balance, animates coins, then returns to the cabinet.
- A non-matching result displays **NO MATCH** and returns automatically after a short pause.
- The top bar contains a casino-chip credit icon, the current balance, selected bet, last win and **RESET**. Reset asks for confirmation and is unavailable during an unresolved round.
- **PAYOUTS** explains the rules. **MENU** returns to the title between rounds.
- **AUDIO/SETTINGS** offers master volume and reduced motion. **SOUND ON/OFF** mutes every effect. There are no spoken voice cues.

![Title screen](Docs/menu.png)

## Rules and payouts

Start with **1,000 simulated credits**. Bets are **10, 25, and 50**, defaulting to 10. Three reels use the four supplied symbols with equal, independent probability. Only three identical centre symbols win.

| Symbol | Total payout |
|---|---:|
| Seven (`slot-symbol1`) | 5 x bet |
| Cherries (`slot-symbol2`) | 10 x bet |
| Bell (`slot-symbol3`) | 20 x bet |
| BAR (`slot-symbol4`) | 25 x bet |

The bet is deducted once when the lever pull is accepted. Payout means the total credits awarded on collection. Each exact outcome has probability 1/64; four outcomes win. The mathematical long-run credit return is 60/64, or 93.75%, without any guarantee for an individual session. This is a simulation with no real-money transactions.

![Zoomed reward screen](Docs/collect-reward.png)

## Open and rebuild in Unity

Install Unity **6000.6.7f1** with **Web Build Support**, add this folder through Unity Hub, open `Assets/Scenes/Main.unity`, and press Play.

The Unity Editor command-line executable supports these entrypoints:

- `ProjectBuilder.BuildWeb`: checks core logic and exports `Build/WebGL`, including responsive page styling.
- `ProjectBuilder.BuildWebPlayer`: exports the WebGL player without running the logic checks, while still checking supplied scene assets.
- `ProjectBuilder.VerifyLogic`: runs exhaustive outcome and persistent-round checks.
- `RuntimeVerification.Run`: enters Play Mode, tests the complete flow and captures review images; it exits with success or failure. Do **not** pass `-quit` for this entrypoint.
- `ProjectBuilder.Create`: regenerates the editable scene, prefabs and default configuration. This deliberately replaces manual changes to the generated scene/configuration.
- `ProjectBuilder.CreateAndVerify`: regenerates, then runs Play Mode verification.

Example PowerShell build command, replacing the project path as needed:

```powershell
& 'C:\Program Files\Unity\Hub\Editor\6000.6.7f1\Editor\Unity.exe' -batchmode -quit -projectPath 'C:\path\to\unity-slot-game-assignment' -executeMethod ProjectBuilder.BuildWeb -buildTarget WebGL -logFile build.log
```

## Approach and code structure

`RoundSession` owns accounting, pending-round persistence, and challenge spin statistics. Separate `SaveStore` keys hold normal and challenge sessions. `LeverInput` funnels drag gestures through the same spin entry point as tap and Space. `RailwayLayout` reflows the HUD and menu for portrait screens. `SolidShape` draws UI geometry without adding image textures. `RailwayBuilder` builds the ticket presentation, and `LoungeEnvironmentBuilder` builds the lit 3D walls, curtains, brass fittings, windows, seating and side-wall clock alongside the existing scene builder. `OutcomeGenerator` and `PayoutEvaluator` are independent of UI and accept a deterministic random source in tests. `SlotController` coordinates explicit menu/entry/pull/zoom/spin/result/collect/return states. `CabinetView`, `CasinoEffects`, `ButtonMotion` and `GameAudio` handle presentation separately.

`GameConfig` contains symbols, stakes and multipliers. `Presentation` exposes timing for zoom, lever pull, staggered stops, count-up and collection. Transitions use shared cubic ease-in/out/in-out functions, with back-ease-out for the reward card. The actual cabinet, lever, reels and lights share a hierarchy, so zoom retains their physical connection.

The supplied left/right arrows decrease/increase the bet, and supplied circular X controls close panels.

Runtime scripts are grouped by responsibility under `Assets/Scripts/Audio`, `Configuration`, `Effects`, `Gameplay`, `Persistence` and `Presentation`. `Assets/Editor` contains scene/build tools and verification utilities; `Assets/Prefabs`, `Animations`, `UI`, `Sounds` and `Scenes` hold reusable game content. Reel and interface transitions use coroutines; no external tweening plugin is required. Unity metadata, Packages and ProjectSettings are tracked; Library and other generated caches are ignored.

See [maintaining the project](Docs/maintaining-project.md) for the main human-editable settings, source files and folders. C# uses the repository `.editorconfig`.

## Saves and interrupted rounds

Each mode uses one local JSON record containing the deducted balance, selected symbols, stake and pending reward. Reloading cannot reroll a saved round or charge it again. Choose Normal Play or Resume Five-Spin Journey after a reload to resume its result screen. An uncollected winning payout remains pending until COLLECT.

Collection saves the increased balance and clears the pending round **before** the coin animation starts, so repeated input or a reload cannot award it twice. Existing version-1 saves migrate while preserving valid balance, bet and mute settings. Invalid saves fall back to defaults; malformed pending records are discarded while preserving a valid balance. Challenge progress, chosen outcomes, counters and pending rewards resume after refresh. A challenge finishes after the fifth result and any reward collection. Returning to the menu preserves progress.

Saves are local to the browser and origin; clearing site storage removes them.

## Presentation extras

Pink accent strips, violet window highlights and rose lighting over the wine-red seats complement the original purple cabinet. Desktop and portrait layouts share the same game and saves.

![Five-spin journey results](Docs/journey-complete.png)

Centered cabinet and attached animated lever; eased menu/button/zoom transitions; subtle parallax; animated marquee bulbs; sequential symbol pops and highlights; side colour sweeps; paper winning ticket; confetti; payout count-up; explicit collect-and-coin animation; confirmed reset; volume/mute and reduced motion. Reduced motion uses short fades instead of zoom/bounce and disables confetti. Effects cannot change outcomes or payouts.

## Assets and attribution

Machine artwork, symbol textures, background and source controls are from the supplied **Slot Machine** assignment archive: https://drive.google.com/file/d/1LA8Ma42PWi1sz8xlvIsbpHQfNSLwSamF/view . The archive includes artwork and a reference GIF, but no separate design document. The three-reel rules, bets, starting credits and payout values are explicit project assumptions.

Every one of the 16 supplied PNGs is referenced by the scene, including the original glossy button panel, popup frame, arrow/close interaction states, YES/NO sheet, reel backing and lever parts. The 85-frame GIF is used as a motion reference. See [provided asset map](Docs/provided-asset-use.md). All 17 original files remain byte-for-byte unchanged. The railway version uses the original source textures, solid-colour UI geometry, and a modelled 3D lounge with materials, lighting and shadows. The clock sits on the side wall, clear of the HUD. The previous supplementary CasinoRoom.png and CasinoCoins.png remain in source history but are absent from the rebuilt scene dependencies. Display typography uses Baskervville under the bundled SIL Open Font License in Assets/UI/LoungeDisplay-License.txt. Coin rattles, mechanical cues and musical stingers are mixed from Kenney Casino Audio, Interface Sounds and Music Jingles (CC0). Source licenses and selected originals are included under `Assets/Sounds/Kenney`; `Tools/build_audio.py` rebuilds the WAVs. See [sound-design references and implementation](Docs/audio-design.md). No speech, paid assets or paid plugins are used. Source artwork remains subject to its original owner's terms; no new ownership claim is made.

## Validation

See [verification results](Docs/verification.md) for automated checks, Edge tests and limitations. Runtime captures and scratch logs are generated in the ignored `Artifacts` directory. Preview images above are captured from the actual Unity scene.
