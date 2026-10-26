# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

Quiz 29N ("¿De quién es la propuesta?") is a game for Spain's 29 November 2026 general election. The player reads a proposal from a party's national program, rewritten blind, and guesses which of six parties wrote it. There are four modes: Clásico and Por tema (MVP), Afinidad and Hipocresía (v1.1). `Docs/Diseno.md` is the source of truth for design decisions; it is a copy of the team's living design doc, so check it before changing gameplay, content rules or legal behavior.

- **Editor:** Unity 6000.6.0f1, pinned in `ProjectSettings/ProjectVersion.txt`. Don't change the version unless asked.
- **Stack:** Built-in Render Pipeline, **UI Toolkit** (UXML + USS, no uGUI/TextMeshPro). Targets: Android, iOS and WebGL.
- **Developer machine:** `D:\Work\Unity\Hub\Projects\Quiz-29N` (Windows, Unity Hub). **Remote:** private GitHub `TheGuayeah/Quiz-29N`, branch `main`.
- UI text, comments shown to players and content are in Spanish. Code identifiers and code comments are in English.

## Commands

There is no CLI build script yet. Builds and tests run from the Editor:

- **Tests:** Window → General → Test Runner → EditMode. The test assembly only compiles when `com.unity.test-framework` is installed (`versionDefines` → `QUIZ29N_TEST_FRAMEWORK`). `ProjectSetup` installs it on first open.
- **Headless tests:** `Unity.exe -batchmode -projectPath . -runTests -testPlatform EditMode -testResults results.xml` (add `-testFilter Quiz29N.Tests.QuizSessionTests` to run one fixture).
- **Regenerate placeholder content:** `python3 Tools/generate_sample_content.py`.
- **Regenerate the theme music:** `python3 Tools/generate_theme_music.py` (pure Python, deterministic). It writes the four WAVs into `Assets/_Project/Resources/Audio/Music`.
- **Regenerate generated assets:** menu **Quiz 29N → Configurar proyecto** (`Assets/_Project/Scripts/Editor/ProjectSetup.cs`). It only creates missing assets and never overwrites existing ones.

## Architecture

Three assemblies under `Assets/_Project`: `Quiz29N.Runtime`, `Quiz29N.Editor` and `Quiz29N.Tests.EditMode`.

- **Data** (`Scripts/Runtime/Data`). Parties are ScriptableObjects (`PartyDefinition`, `PartyCatalog`) because they change rarely and carry assets. Proposals (`Proposal`), Afinidad questions (`AffinityQuestion`) and past promises (`PastPromise`) are JSON DTOs parsed with `JsonUtility`, so every file has a root object (`ProposalBank`, etc.) and public camelCase fields that match the JSON keys.
- **Content** (`Scripts/Runtime/Content`). `ContentService` loads `proposals.json`, `affinity.json` and `promises.json` in this order: remote CDN (`QuizConfig.remoteContentBaseUrl`, cached in `persistentDataPath/content`), otherwise whichever of the cache and the `StreamingAssets/content` copy has the higher `contentVersion`. `ContentValidator` then enforces the neutrality rules that code can check: only `status == verified`, both sources required for promises, and `EqualizeByTopic`, which trims every topic to the same count per party ("se iguala por abajo").
- **Game** (`Scripts/Runtime/Game`). This is pure C# using `System.Random` and is unit-tested: `QuizSession` (12 rounds, avoids recently seen ids, scoring via `ScoreRules`, `ConfusionMatrix`), `AffinitySession` (N blind options per party per topic; a topic is skipped for everyone if one party lacks options) and `PromiseSession`. `PlayerDataStore` keeps local-only state as JSON in PlayerPrefs.
- **UI** (`Scripts/Runtime/UI`). `AppController` sits on the `App` GameObject next to a `PanelRenderer` (Unity 6.6's replacement for `UIDocument`; don't go back to `UIDocument`). It builds the app shell (`RaysBackground` plus a safe-area container) once and attaches it to the root the `PanelRenderer` hands over in its versioned `RegisterUIReloadCallback`, so a UI reload keeps the current screen. It loads the stylesheet and screens from `Resources/UI` (`Quiz29N.uss`, `*.uxml`), draws the session-wide random party order once, and navigates between `Screens/*`. Each screen loads its UXML and wires the dynamic parts in C#: `PartyButtonView`, `RevealCard`, `HexRadarChart`, `IconElement`. The `.landscape` class on the root switches the party grid from 2×3 to 3×2.
- **Platform** (`Scripts/Runtime/Platform`, `Assets/Plugins/iOS|WebGL`). `ShareService` calls an Android intent, an iOS `UIActivityViewController` plugin (`Quiz29NShare.mm`) or the Web Share API/clipboard (`Quiz29NShare.jslib`). `SafeArea`, `Haptics` and the button sounds live here too: `UiSoundSynth` synthesizes one short clip per `UiSound` in code (no audio files), and `UiSounds` plays them. `AppController` listens for every `ClickEvent` and `UI/ButtonSounds` picks the sound from the clicked control's USS classes, so a new button gets a sound from its class alone. Answer buttons (party and verdict) make no click sound: their screen plays `UiSound.Hit` or `UiSound.Miss`, which depends only on the answer, never on the party. The theme music is separate: `MusicPlayer` (added to `App` at runtime) plays the clips in `Resources/Audio/Music`. Each screen declares the music it wants (`AppScreen.Music`, a `MusicCue`) and the pure, unit-tested `MusicPlan` decides what to play. The full theme plays once at launch, then a quieter loop runs under the menus. A game starts with a stinger and its rounds are silent. The Clásico, Por tema and Hipocresía summaries get a fanfare, and Afinidad results have no music. `Editor/MusicImportSettings` sets the import settings for those clips.

## Rules that come from the design (don't break them)

- Neutrality: the same number of proposals per party and topic, party button order randomized per session, and all six buttons share size, type and animation. The one deliberate exception is the Afinidad radar: its axes always follow `QuizConfig.radarPartyOrder` (top to bottom: PP, VOX, SALF on the right; PSOE, Frente Amplio, Podemos on the left), not the session order (decision recorded in `Docs/Diseno.md`); don't "fix" it. Color is never the only cue: always show the logo and the name in text. Hipocresía verdict buttons use neutral colors.
- Afinidad results are computed and stored on the device only. Never send, aggregate or share them; there is intentionally no share button. Shared texts in the other modes carry only the player's own hits, never per-party data. The Hipocresía honesty bar chart is per-game and on-screen only, keeps its disclaimer, and orders rows from most to least honest, breaking ties by Congreso seats (`QuizConfig.promiseChartPartyOrder`). Promise justifications are only shown with their own source. Hipocresía promises come from party programs (`sourceType: program`) or from public statements with a verifiable record (`sourceType: statement`, which requires `candidate`), under the rules in `Docs/Diseno.md`; SALF published no program, so it only has statements. Real promises are drafted in `Docs/Hipocresia/` with `status: draft` and only move to `StreamingAssets` after the double review. To play them before that, `QuizConfig.previewDraftPromises` makes the Editor (never a build) load the draft instead of `promises.json`; the home banner and every round say it is an unverified draft. Real proposals work the same way: until the 29N programs exist, `Docs/Propuestas/propuestas_borrador.json` holds blind drafts from the 2023 general and 2024 European programs, and `QuizConfig.previewDraftProposals` plays them in the Editor. SALF has no national or European program, and regional ones are never used, so its proposals come from public statements by its leader or an official spokesperson (`sourceType: statement`, which requires `candidate` and `madeOn`; the reveal shows "Declaración pública" with author and date instead of program and page) until it publishes a 29N program. If a draft lacks a party entirely, the preview leaves that party out of the proposal modes (`GameContent.ProposalPartyIds`, `AppController.ProposalParties`); outside the preview every party stays in and `EqualizeByTopic` still levels down.
- Party colors and logos are data in the `PartyDefinition` assets, never in code. The colors in `ProjectSetup` are approximate defaults until press kits confirm them, and logos are left empty until then.
- Placeholder content must stay obviously fictitious (`[EJEMPLO]`, `isSample: true`). Never invent real-looking proposals or verdicts for real parties.

## Version control

- Work locally on the developer machine. Don't push a change until it has been opened in Unity there: it compiles with no errors, works in Play mode on `Main.unity` and the EditMode tests pass. A session that can't run Unity (for example a cloud container) must not push code changes; it should hand them off to a local session instead.
- Commit every asset and `.cs` file together with its `.meta`. Moving or renaming assets outside the Editor breaks GUID references.
- Keep `Library/`, `Temp/`, `Obj/`, `Build(s)/`, `Logs/`, `UserSettings/`, IDE files and mobile build outputs out of commits.
- Binary assets (images, audio, fonts, video, FBX) go through Git LFS (`.gitattributes`).
- Add or remove packages through the Package Manager (or `UnityEditor.PackageManager.Client`), not by hand-editing `Packages/manifest.json`.
