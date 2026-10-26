# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project

Quiz 29N is a quiz game for mobile (Android / iOS). It is UI-only, uses uGUI + TextMeshPro, and runs on the Built-in Render Pipeline (no URP/HDRP).

- **Editor:** Unity 6000.6.0f1 (pinned in `ProjectSettings/ProjectVersion.txt`). Don't change the version unless asked.
- **Local path on the developer's machine:** `D:\Work\Unity\Hub\Projects\Quiz-29N` (Windows, Unity Hub).
- **Remote:** private GitHub repo `TheGuayeah/Quiz-29N`, branch `main`.

## Current state

The repo started as a hand-written minimal scaffold, created without an Editor. It contains only `ProjectVersion.txt`, `Packages/manifest.json`, an empty `Assets/Scenes/`, and the git config files. Unity fills in the rest of `ProjectSettings/`, `Packages/packages-lock.json` and every `.meta` file the first time the project is opened. If those files are missing, the project hasn't been opened and committed yet. Don't hand-write them.

There is no gameplay code, no test assemblies, and no build or CI scripts yet.

## Packages

`Packages/manifest.json` declares only `com.unity.ugui` (2.0.0, which bundles TextMeshPro in Unity 6) and a small set of built-in `com.unity.modules.*` modules needed for UI, audio, JSON and web requests on mobile. Add or remove packages through the Package Manager (or the `UnityEditor.PackageManager.Client` API when running headless). Don't edit the manifest by hand. Keep the dependency list lean, because this is a mobile UI game.

## Version control rules

- Every asset or `.cs` file must be committed together with its `.meta` file. Moving or renaming assets outside the Editor breaks GUID references.
- `Library/`, `Temp/`, `Obj/`, `Build(s)/`, `Logs/`, `UserSettings/`, IDE project files (`*.csproj`, `*.sln`) and mobile build outputs (`*.apk`, `*.aab`, `*.ipa`) are ignored and must stay out of commits.
- Binary assets (images, audio, fonts, video, FBX) go through **Git LFS** via `.gitattributes`. Run `git lfs install` before cloning or committing.
- Unity YAML files (`.unity`, `.prefab`, `.asset`, `.mat`, `.meta`, ...) are set up for UnityYAMLMerge with LF line endings.
