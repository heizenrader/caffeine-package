# Changelog
All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [1.1.26-rc.5] - 12.27.2026

### Improved
- **Opens in Unity 6000.3.** The same package now works in Unity 6000.0 and 6000.3. Publishing courses from 6000.3 is still being tested.

### Fixed
- **Imported courses keep every node.** Newer nodes, such as Mark Course Complete and the Timeline and LMS nodes, could go missing when a course was imported.
- **Small downloads no longer freeze Unity.**
- **Timed Kick and Delay stop when their course closes.**
- **The EdXR Patient's monitor and avatar use the right materials and textures.**
- **The publishing page shows its clock icon.**
- **Android apps with the patient simulator meet Google Play's 16 KB page size rule.**

## [1.1.26-rc.4] - 12.23.2026

### New
- **Hide Step Info Panel:** a new course setting that hides the viewer's Step Info Panel for the entire course. Provide custom UI to exit the course when you use it.
- **Import a course through an agent without waiting at the editor:** Project Settings > EducationXR > AI Agents has "Import without asking me" under "Agents may import courses". It's on when you first allow importing. Assets that changed are replaced by the course's version, different assets of yours at the same path are kept, and the agent tells you what was replaced. Untick it to be asked as before.

Hide Step Info Panel works in the EducationXR apps from the version that includes this Caffeine release.

## [1.1.26-rc.3] - 12.22.2026

### New
- **Custom analytics without leaving Unity:** Caffeine > Windows > Custom Analytics lists the open course's topics and analytics, and adds, edits, deletes and searches them. The Analytic nodes' menus update right away.
- **Work with every material on an object:** Get Materials, Material List, For Each Material, Get Material Item and Count Material Items.
- **Control a Timeline from Flow:** play, pause, resume, stop, jump to a time, change the speed and read where it is, plus an On Timeline Finished event.
- **Hover Event:** react when the learner points at an object, before they select it.
- **On Side Menu Opened and On Side Menu Closed:** react when the learner, or the course, opens or closes the side menu.
- **Sphere Cast, Capsule Cast and Is In Layer Mask:** check for ground and walls, and tell surfaces apart. Physics Raycast can now be limited to some layers too; existing graphs work as before.
- **Set Audio Clip:** choose the clip an Audio Source plays from a graph.
- **Set Score and Set Pass or Fail:** set a course's LMS result while it runs. Mark Course Complete finishes with the latest of each, and has a Result menu that shows only the boxes your choice needs. For organizations with the LMS on.
- **Copy Object Properties can copy only some properties:** choose which ones in its Copy menu.

The new nodes run in the EducationXR apps from the version that includes this Caffeine release.

### Changed
- **Caffeine+ packages exactly the scripts it compiled and checked.** Editor scripts that go with the course's own scripts, such as a custom node's editor, now travel with it.
- **Builder Settings no longer offers Multi-Process Build.** Courses always build in one process.

### Improved
- **Flow graphs run faster.** Reading a value from another node, and starting a node, take less time in every graph. Courses need no change.
- **Courses with large Flow graphs publish smaller.** Unconnected ports are left out of the published course and come back when it loads. Your scene keeps them all.

### Fixed
- **Start Interaction and End Interaction work on every interactable on the object,** as a learner's hand does. They used to stop at the first one.
- **Platforms that upload at the same time keep each other's allowed folders.**

## [1.1.26-rc.2] - 12.11.2026

### Fixed
- **A new project's first open no longer recompiles over and over when its input handling is already set to Both.** Caffeine imported the TextMesh Pro essentials as each script reload began, before Unity had imported the project's assets and before Odin Inspector had added its scripting defines. Unity saved the project settings as that import started, so the defines were lost and the scripts compiled again, without end. Caffeine now imports the essentials once the editor has settled. Builder projects (batch mode) import them straight away, as before, and Unity's asset import workers no longer start a second import that fails. The EducationXR Hub sets input handling to Both when it creates a project with this version, so that first open no longer restarts Unity.

## [1.1.26-rc.1] - 12.10.2026

### New
- **Projects opened from the EducationXR Hub share its sign-in.** A project the Hub marks (`UserSettings/EducationXR/SharedSession.json`) uses the Hub's account and organization, with no separate sign-in in the editor, and follows sign-ins, organization changes and sign-outs made in the Hub. Signing out in such a project asks first, because it signs out everywhere. Projects without the marker keep their own sign-in, as before.

### Changed
- **Caffeine talks to EducationXR through one address.** Every request now goes through the EducationXR API gateway, so Caffeine no longer downloads a list of service addresses when it starts. Packages built on Caffeine should move to the new `ApiGateway` API: the old `Config.URIs` still works in this release, with a warning, and is removed in the next one.

### Improved
- **The publishing page has its own clock and refreshed icons.**

### Fixed
- **A new project's first open no longer stops on Unity's "Missing Default Layout" dialog.** The Measure Tool from MRTK Graphics Tools created its settings file while Unity was loading the window layout, which left Unity with no windows. It now uses default settings until you change one, and no longer adds `Assets/Editor/MeasureToolSettings.asset` to every project.

## [1.1.25] - 11.03.2026

### Fixed
- Minor bug fixes.

## [1.1.24] - 10.30.2026

A new publishing experience, Web publishing, and new tools for models and AI assistants.

### New
- **A new publishing experience:** A guided flow with live progress for every platform, running in the background so you can keep building while your course publishes.
- **Publish to Web:** Reach learners in any desktop browser through the EducationXR web app.
- **Mesh Optimizer and Course Readiness wizard:** Effortlessly lighten heavy models and turn imported CAD models into course-ready content.
- **Caffeine AI Harness:** Build courses with an AI assistant that tests its own work in specialized phone, tablet and VR simulators before anything is published, and publishes only with your approval.

### Improved
- **Find, start and import courses faster:** Search as you type, star your favorites and see every course's status at a glance. New courses start on the Universal Render Pipeline, and imports bring along the packages a course needs.
- **A smarter Course Validator:** Course-focused warnings, new checks and one-click fixes.

Plus steadier sign-in and many other stability and performance improvements.

## [1.1.23] - 09.10.2026
Package dependency update.

### New
- **com.unity.vectorgraphics -** Added support for SVGImage & SVG Sprite Editor

## [1.1.22] - 08.05.2026

Flow sub-graphs arrive, alongside big-graph navigation tools, faster editing on large courses, safer importing, and a major wave of reliability fixes.

### New
- **Flow sub-graphs.** Collapse any part of a graph into a single tile you can step inside: wrap a selection with Ctrl+Shift+G, double-click the tile to enter its own canvas with a breadcrumb trail to climb back out, and wire through its labeled pins, which you can rename or expose. Existing and published courses open exactly as before.
- **Cut, jump-to-connection, and long-distance wiring in Flow.** Cut and paste nodes without losing a single wire, jump straight to a wire's other end from any port, and connect distant ports without scrolling across the canvas. A new preference can display very long wires as small labeled stubs that expand on hover, so huge graphs stay readable.
- **Flow Search window.** Drag any variable, event, or scene object into the new Flow Search window (Caffeine > Windows) to see every place it is used across your graphs, grouped and clickable, including results inside prefabs and sub-graphs.
- **Go To Step node.** Jump learners to any step of the course straight from a graph, with navigation that keeps working even after you reorder your steps.
- **New Flow node families, Caffeine+ templates, and AI Bot conversation nodes.** Work with collider properties and types, manage lists of components, and stop a repeating Timed Kick right from the graph. Ready-to-edit templates jump-start custom Caffeine+ nodes, and AI Bot Conversation nodes are now available, applying your bot's prompt, model, and reference documents.
- **AR authoring tools.** Toggle AR Occlusion per step so real-world geometry can hide virtual content, control AR mode directly from Flow nodes, and preview AR in the scene view near-instantly.
- **Safer course importing and an expanded Course Validator.** Choose per file whether to keep your project's version or the incoming one when an import conflicts, with identical files skipped automatically and your project's core text assets protected. The Course Validator now catches nine more issues, from missing fonts and broken materials to Flow group problems, most with a one-click fix.
- **Material Optimizer support for URP and glTF.** Optimize URP Lit, URP Simple Lit, and glTF materials, not just Standard materials as before, and extract embedded textures from GLB and glTF models to control their compression and resolution yourself.

### Improved
- **Massively improved Flow graph performance.** Navigating big graphs is now smooth, with panning, zooming, and editing staying responsive even at hundreds of nodes.
- **Faster step editing on large courses.** Step changes that took over a second are now near-instant, and the up-to-ten-second hang on your first save each session is gone.
- **Publishing and course management polish.** Build failure messages stay specific instead of a generic notice, disabled platforms can no longer sneak into a publish, publish notes and settings save instantly with no typing lag, and uninstalling a course preserves shared assets and cleans up after itself.

### Fixed
- **Flow graph integrity when copying and spawning.** Duplicating, spawning, or copying an object that carries a Flow graph now keeps each copy's graph correctly isolated from the original, including nested groups and prefab overrides. A new Fix Polluted Prefab References tool and a matching Validator check repair any prefabs affected earlier, and previously published courses are unaffected.
- **Undo now works everywhere in the Flow editor.** Disconnecting or re-routing a wire, renaming a node, and deleting a sub-graph tile with its contents are all fully undoable, and a rare case where undo could permanently remove a node from the graph is fixed.
- **Pink materials and duplicate settings files.** Imported FBX and OBJ models in URP projects no longer render pink, and already-affected projects self-heal when you open the course scene. Multiple URP courses coexist in one project without conflicts, duplicate publish-settings files no longer pile up over time, and a missing course asset shows one clear recovery dialog instead of stacked prompts.
- **Flow node behavior corrections.** Physics Raycast reports the object actually hit, Translate honors a direction typed into the inspector, port connections on about two dozen nodes work again with inline values restored, and every wire on a port is reachable from its right-click menu, even when connections share a name.
- **Caffeine+ publishing and testing.** Custom scripts enabled through Include All Scripts now publish correctly with your course, and testing with Build and Run no longer crashes on startup. New Caffeine+ courses exclude extra assets and scripts from publishing by default, so enable them in the course's publish settings when you need them; existing courses keep their settings.

## [1.1.21] - 05.20.2026

A major Flow Editor refresh: color-code your groups, hide and rename them in one click, and navigate huge courses smoothly with new LOD rendering.

### New
- **Group colors in the Flow Editor.** You can now assign a color to any group, making it easy to organize and navigate complex courses at a glance.
- **Hide and rename groups with one click.** A new eye icon on each group collapses it instantly, and collapsed groups now show a pencil icon so you can rename them without expanding first.
- **LOD rendering for large graphs.** When you zoom out, nodes simplify to clean color blocks so panning and navigating big courses stays smooth. A new "LOD (Performance)" section in Preferences lets you tune the zoom threshold and toggle name labels.
- **Course Validator catches two more setup issues:** a missing starting point and objects with conflicting IDs, each with a one-click fix.

### Improved
- **Smoother interaction inside groups.** Drag-selecting now works from inside an open group, and clicking eye buttons or the Course Events panel no longer accidentally selects a group behind them. Open groups appear at lighter opacity so the nodes inside stand out.
- **Validator collider check is now a warning,** so a label whose target lacks a collider no longer blocks publishing.
- **Landscape and Joystick course settings** are now included in your published course's metadata.

### Fixed
- **Unpacking a prefab preserves all flow graph connections,** including in prefabs that contain text components.
- **Several Flow Editor behaviors work correctly:** resizing a collapsed group, the show/hide eye buttons at high zoom, and duplicating a collapsed group.

## [1.1.20] - 04.16.2026

Publishing and importing are noticeably more reliable on slow and unstable connections, with clearer progress feedback throughout.

### Improved
- **Uploads complete reliably on slow and cellular connections**, even under heavy congestion.

## [1.1.19] - 04.14.2026

A new Course Validator, smoother transfers, and a much better create-from-template experience.

### New
- **Course Validator.** Catch missing references, misconfigured scenes, and setup issues in your course before you publish. Click any issue to jump to it, or use Fix All to resolve common problems automatically.

### Improved
- **Faster, smoother uploads** with more accurate progress and timing.
- **Creating a course from a template** now shows live progress, closes cleanly when finished, and no longer shows a spurious "Remote changes detected" warning on first open.
- **Scrolling inside text fields** now behaves naturally instead of hijacking the surrounding graph or page.

### Fixed
- Environment lighting renders correctly on Graphic Tools materials in URP projects.
- Uploads now automatically recover from transient storage issues, and canceled or failed uploads clear themselves from the admin panel automatically.

## [1.1.18] - 04.10.2026

Faster downloads, a live import window, and a more reliable publishing experience.

### New
- **Import progress window.** Watch your course import in real time with live status updates and clear stage labels.
- **Dirty scene protection.** You are prompted to save, cancel, or continue if you have unsaved changes before publishing.
- **Network auto-pause and resume.** Downloads pause automatically if your connection drops and pick up where they left off when you reconnect.
- **Environment indicator.** The title bar now shows which environment you are connected to at a glance.
- **Resizable text areas.** Description fields in the publish view can now be resized to fit longer content.
- **Download integrity checks.** Every downloaded file is verified automatically so corrupted transfers are caught before import.

### Improved
- **Downloads are 2-3x faster,** reaching 70-80 MBps on supported connections.
- **Course re-imports take seconds instead of minutes** when most of your content has not changed.
- **Course thumbnails** load noticeably faster.
- **More reliable publish view.** Platform settings update immediately when changed, broken builders are detected with a repair option, and platform toggles stay the way you set them.

### Fixed
- Canceling an import no longer removes a course that was already installed.
- Downloads and imports now complete normally when the Unity editor is in the background or in Play mode.
- Lighting renders correctly in Built-In pipeline projects.

## [1.1.17] - 03.19.2026
### Added
- GLTFast support.

## [1.1.16] - 03.11.2026
### Fixed
- Fixed a bug that could result in a partially failed publish.

## [1.1.15] - 03.09.2026
### Fixed
- General Bug Fixes

## [1.1.14] - 03.05.2026
### Added
- Publish Notes. Add notes when publishing to describe what changed in each version.
- Version History & Rollback. Full publish history tracking with the ability to rollback courses to previous versions.
- Asset Caching. Course assets are now cached locally for faster loading and more reliable update detection.
- Platform "Select All" and "Deselect All" buttons in the publish UI.
### Changed
- Improved course validation to catch more issues before publishing.
- Creation forms auto-focus the name field and support Enter to submit.
- Unity window title now shows the current course version and editor info.
- Update banner is more compact and less intrusive.
- Course update and remote change dialogs have clearer, more consistent messaging.
- Significantly faster thumbnail loading with smarter caching and background updates.
### Fixed
- Fixed publish views not appearing on first publish in a new project.
- Fixed an edge case where publish settings could temporarily carry over when creating a course from a template.
- Resolved thumbnail images occasionally not refreshing after downloading a course update.
- Minor focus and display fixes in creation and publish windows.
- Improved socket connection stability.
- Resolved an issue with macOS archive extraction.

## [1.1.13] - 01.29.2026
### Fixed
- Fixed an issue that can sometimes cause failures in the builders while publishing.
- Fixed two assets that had import issues.
## [1.1.12] - 01.23.2026
### Fixed
- Fixed a rare issue when reordering graph variables can result in a broken graph.
## [1.1.11] - 01.15.2026
### Added
- URP Support. We introduced URP in beta form in 2025, with this release URP becomes an official supported workflow for creators. URP support comes with support for specific URP render features by allowing creators to overwrite the default URP asset and renderer.
- Save and Persistence System. We are for the first time introducing a cloud sync persistence and saving system for creators. It is fully configurable to support any of our Flow types in key value form, and creators can configure their desired functionality. From progress saves, to scoreboards, the uses are unlimited. These cloud saves are user owned and sync across devices automatically so you never have to worry where you access content from.
- Flow Event GameObject nodes.  Call events from any graph to any graph and carry a GameObject variable, extremely useful to create dynamic interaction systems.
- Flow Prefab support, lifecycle improvements.
- Nested Prefab support for Flow prefabs.
- UnityEvent Flow node.
- Graph Variable Sync On Start functionality. Graph variables now offer an option to sync on start so when users join a room they can “grab” the latest value for a graph variable from the host. This allows for synchronization of ongoing simulations in a seamless manner without the need to “program” it in Flow.
- Step Loaded Node now supports an option for “any step” which allows creators to start a flow at the beginning of any step.
- ForEach GameObject node. This allows to iterate through GameObject lists without having to worry about index looping in a more automated way.
- IsPlatform node. This node allows Flow creators to obtain a bool depending on the type of platform, whether that is mobile, VR or desktop, and utilize this to customize interaction systems and locomotion depending on the platform a user access from.
- Exit Course node. New node that allows to exit a course directly from within Flow graphs. This allows creators to control when a course is exited and the events that come with it such as analytics being sent to the backend.
- Equal objects and Gameobjects nodes. An equality node to compare Unity Objects or GameObjects.
- Mathf Clamp nodes.
- Flow Events can be raised from anywhere including UnityEvents, so you can connect UI events to Flow by using flow events.
- Split node. A node that allows you to visually split your flow in different branches. It does not provide parallel execution however as the branches will execute in order but it allows you to visually organize your graphs much better.
### Changed
- Updated EducationXR to Unity 6 LTS. With this release we mark full support for Unity 6 and all the features that come with it.
- Updated Pulse Physiology Engine to 4.3.1 version (implementing Editor Play mode support).
- Improved Dictation by providing a callback when timeouts occur, both with AI assistants as well as with Flow nodes.
- Updates to Lerp nodes for better rotation lerping.

## [1.1.10] - 01.15.2026
### Changed
- Migrating to a new package repository.

## [1.1.9] - 08.07.2025
### Fixed
- Fixed a minor bug that could occur with FLOW graphs during prefab unpacking.

## [1.1.8] - 08.07.2025
### Fixed
- Bug fixes.

## [1.1.7] - 07.10.2025
### Fixed
- Fixed a bug that could result in broken prefabs in certain situations.

## [1.1.6] - 07.09.2025
### Fixed
- FLOW Updates
  -- Nested Prefab Support (Experimental)
- Bug Fixes
- Performance and User Experience Optimizations
- URP Support (Experimental)

## [1.1.5] - 01.23.2025
### Fixed
- Bug Fixes

## [1.1.4] - 01.10.2025
### Added
- FLOW Features
- AI Assistant
### Fixed
- Bug Fixes
- Performance Improvements

## [1.1.3] - 07.12.2024
### Added
- VisionOS Build Support for Windows
- Added Option to Sign On from Another Device
- Added limited support for the use Unity Splines (More coming in a future version)
### Fixed
- Bug Fixes
- Performance Enhancements

## [1.1.2] - 06.06.2024
### Fixed
- Fixed an example shader error that affected Macs using Metal only.

## [1.1.1] - 06.06.2024
### Fixed
- Great news, we've updated to target Unity 2022.3.20f1. Updated todate to take advantage of all the new features.

## [1.1.0] - 05.18.2024
### Fixed
- Preparing for new major Unity release.

## [1.0.16] - 03.04.2024
### Fixed
- Fixed an issue that could break the builder process during auto-updates.

## [1.0.15] - 02.29.2024
### Fixed
- Fixed an issue that could sometimes prevent the automatic updates from working properly on Mac operating systems.

## [1.0.14] - 02.21.2024
### Fixed
- Fixed an issue that could sometimes cause issues with node connections while loading older versions of FLOW graphs.

## [1.0.13] - 02.20.2024
### Changed
- Cleaned up some pesky console messages.

## [1.0.12] - 02.20.2024
### Fixed
- Fixed a compatibility issue with versions of unity lower than the recommended version.

## [1.0.11] - 02.20.2024
### Added
- Automatic detection of package updates becoming available.

## [1.0.10] - 02.13.2024
### Fixed
- We corrected an issue that prevented some users from being able to create new courses.

## [1.0.9] - 01.02.2024
### Fixed
- Well, this is embarassing. Fixed another error with the builder system.

## [1.0.8] - 01.02.2024
### Fixed
- Fixed an error with the builder system.
### Added
- Meta file for changelog to silence unity warning.

## [1.0.7] - 01.02.2024
### Fixed
- Builder issues with dark scenes in VR should now be fixed.
### Added
- New settings options for adjusting advanced builder settings.
### Changed
- **[Breaking]** In the future Unity version 2021.3.32f1 will be required.
### Removed
- Redundant legacy step window.
