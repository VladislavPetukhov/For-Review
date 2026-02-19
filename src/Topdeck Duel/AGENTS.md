# Repository Guidelines

## Project Structure

- Unity project root: `Assets/`, `Packages/`, `ProjectSettings/`.
- Game code lives in `Assets/Topdeck Duel/`:
  - `Common/` (shared utilities, state machine framework)
  - `Core/` (domain models/configs/services)
  - `Infrastructure/` (DI setup, project states, UI system)
  - `MainMenu/`, `Shop/`, `Game/` (scene-specific features)
  - `Editor/` (editor-only tools)
- Tests: `Assets/Tests/EditMode/` and `Assets/Tests/PlayMode/`.
- Do not edit/commit generated folders: `Library/`, `Temp/`, `obj/`, `Logs/`, `UserSettings/`.

## Build, Test, and Development

- Unity version is pinned in `ProjectSettings/ProjectVersion.txt` (currently `6000.3.4f1`).
- Open the project via Unity Hub, or open `Topdeck Duel.sln` in Rider/Visual Studio.
- Run tests (Editor): `Window → General → Test Runner`.
- Run tests (CLI example):
  - `Unity.exe -batchmode -projectPath . -runTests -testPlatform EditMode -logFile -`
  - `Unity.exe -batchmode -projectPath . -runTests -testPlatform PlayMode -logFile -`

## Architecture Notes

- DI: VContainer lifetime scopes and installers (register new services there).
- Async: UniTask; prefer cancellation tokens tied to object lifetime.
- Reactive/UI: R3; dispose subscriptions deterministically.
- Animation: DOTween; ensure tweens are cleaned up on disable/destroy.

## Testing
- Framework: Unity Test Framework (NUnit)
- Assertions: FluentAssertions
- Mocking: NSubstitute
- Test file naming: `*Tests.cs`
- Place tests in `Assets/Tests/EditMode/Scripts/` or `Assets/Tests/PlayMode/Scripts/`
- Don't run tests automatically

## Commits & Pull Requests

- Commit messages are short, sentence case, and area-focused.
- PRs include: what/why, scenes impacted, screenshots/GIFs for UI changes, and test results (EditMode/PlayMode).

## Coding Style

- **Braces:** Allman style
- **Indentation:** 2 spaces
- **Types:** Always explicit (no `var`)
- **Comments:** Do not write comments in code
- **Naming:** No abbreviations; use clear, fully spelled-out variable names
- **Error handling:** Always `throw` exceptions for bugs/invalid states; never use `return` or `break` or 'try' with 'finally' to hide failures
- **Enums:** Always explicitly number all values
- **[SerializeField]:** Validate all components are assigned in 'Awake', throw ArgumentNullException if null. Don't check them for 'null' elsewhere
- **Namespaces:** Do not use fully qualified names in code; use short class names with `using` directives
- **Always:** insert a blank line before if, for, while, or switch statements when they follow variable assignment, method calls, or other executable statements
- **Never:** use Plastic.Newtonsoft.Json
- **Braces:** Omit braces for single-statement bodies. Statement on its own line
- **null:** Use null-coalescing operators for null checks with assignment

## Unity Asset Safety

- **Never** create `.meta` files programmatically - Unity generates them automatically
- **Never** create, edit, move, or delete Unity Prefabs (`*.prefab`) programmatically
- Rename/move assets only in Unity Editor to preserve `.meta` files
- If prefab changes are needed, provide step-by-step instructions for the Unity Editor

## Localization

- **Never** edit, move, or delete I2Languages.asset

When displaying text:
1. Create a new key in `LocalizationKey`
2. Use that key with `ILocalizationProvider`
3. Include instructions for updating the localization config with the key and English text

## Principles

- SRP: Keep one responsibility per class
- OCP: Design for extension without modification
- LSP: Honor inheritance contracts
- ISP: Keep interfaces focused and minimal
- DIP: Depend on abstractions, not implementations
- DRY: Extract duplicated code and logic
- Law of Demeter: Avoid long call chains
- Composition over Inheritance: Favor composition
- Avoid cyclic dependencies between modules
- Avoid god classes and anemic models
- Balance abstractions: not too few, not too many
