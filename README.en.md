# Aether UI

[简体中文](README.md) · English

**Design language v0.1.0 · Web component library v0.2.0 · Qt 0.1.0 · JVM 0.1.0 · Go 0.1.0 · Python 0.1.0 · Unity 0.1.1**

**Aether Mist** uses softly tinted frosted glass as the default surface for most components. Soft blue and pink light from the sides of a near-white canvas shows through the glass. Diffuse light from the upper left and soft outer shadows give depth without inset shadows or hard borders, across all states. The first Web release ships native HTML, CSS and JavaScript components you can copy into your project. The repository also includes the Qt Quick source package, the zero-dependency JVM / Java Swing, Go and Python packages, and the Unity C# UPM package (0.1.1, full UI Toolkit component set) listed in the repository table below.

## Qt Quick 0.1.0

Browse 16 native views in light and dark mode in the [Qt gallery](https://askaeth.github.io/AetherUI/showcase/qt/), or open the [offline preview](showcase/qt/index.html) locally.

[Download Qt source](https://github.com/AskaEth/AetherUI/releases/tag/qt/v0.1.0) · [Integration guide](platforms/qt/README.md) · [Component inventory](platforms/qt/COMPONENTS.md)

The same QML and C++ sources target **Linux, Windows and macOS**. Build separately for each target. Version 0.1.0 has been tested on ARM64 Linux. Windows and macOS builds still need verification. The WinUI and SwiftUI previews are independent of Qt Quick.

Use Qt 6.5 or later, CMake 3.21 or later and a C++20 compiler. On Linux, run `./platforms/qt/run.sh` from the root of the repository or extracted release. On Windows and macOS, open `platforms/qt/CMakeLists.txt` in Qt Creator, select a desktop kit and run `aether-gallery`. See the [platform guide](platforms/qt/README.md#平台与构建) for build commands and graphics backends. The optional `Aether.Media` module provides audio and video players.

## Preview offline

Download and extract the project. Double-click [index.html](index.html) at the root (the Aether UI product homepage), or open [showcase/index.html](showcase/index.html) in a recent version of Chrome. Pages work over `file://` without a server, network connection, Node.js, a package manager, a framework or a build step. The homepage presents the brand visual and core capabilities, and links to the component gallery, Aether Studio, quickstarts, palettes, example scenes and GitHub.

- [Component gallery](showcase/index.html#components): search components, try interactions and inspect example code.
- [Soft palette preview](showcase/palettes/palettes.html): switch between five palettes, themes, transparency and radius modes offline.
- Try the [desktop controls preview](showcase/index.html#components/desktop) for a tree view, split panes, menus and a command palette. The [component guide](platforms/web/COMPONENTS.md#desktop-controls) covers all 12 additions to the source tree.
- [Design foundations](showcase/index.html#foundations): compare light and dark themes, materials and densities.
- [Aether Pulse monitoring](showcase/examples/monitoring.html): compare P95 response times across three endpoints using simulated local data. Select a time range, copy the [integration example](showcase/examples/monitoring.html#example) into `pulse.html` beside `aether.css` and `aether.js`, then double-click the HTML file to view the line chart.
- [Aether Flow examples](showcase/index.html#examples): explore the [landing page](showcase/examples/landing.html), [focus dashboard](showcase/examples/dashboard.html) and [preferences](showcase/examples/settings.html).
- [Aether Music local streaming example](showcase/examples/music-streaming/index.html): play a local library with native browser audio, or connect a streaming URL.
- [Aether Studio read-only version](studio/index.html): browse cross-platform design semantics, tokens, platform mappings and difference boundaries offline. It is read-only and does not offer editing, export or token conversion; see the [Studio guide](studio/README.md).

Set a palette on the root element with `data-ae-palette="default|ice|blush|twilight|midnight"`. It is independent from `data-ae-theme="light|dark"`. Load `aether-palettes.css` after `aether.css`; chart blue, rose, teal and slate series colors follow the selected palette and theme.

## Use in your own page

Open the [Chinese component quickstart](showcase/quickstart.html) or the [English chart and code card quickstart](showcase/quickstart.en.html) for working demos and copyable pages (both load the runtime from `platforms/web/dist/`). The [component catalog](platforms/web/COMPONENTS.md) lists every component, demand alias and API; the [component guide](docs/components.md) documents behavior and keyboard controls.

Copy `aether.css` and `aether.js` from [platforms/web/dist](platforms/web/dist/) into a new folder. Save the code below as `demo.html` in that same folder. Double-click the file and select “View details”.

Download `askaeth-aether-ui-0.2.0.tgz` from the [Web 0.2.0 release](https://github.com/AskaEth/AetherUI/releases/tag/web/v0.2.0) and run `npm install ./askaeth-aether-ui-0.2.0.tgz` in your project with the file in the project root. Bundlers can import the styles and script directly.

```js
import '@askaeth/aether-ui/aether.css';
import '@askaeth/aether-ui/aether-palettes.css';
import '@askaeth/aether-ui/aether.js';
```

Or copy the static files from `node_modules/@askaeth/aether-ui/dist/` into your page folder and reference them with relative paths. The npm package and the static release package are two distribution channels of the same Web platform: they share the `platforms/web/dist/` runtime files and stay on the same version (`web/v0.2.0`). Release packages distribute only the component runtime, usage instructions (`README.md`, `COMPONENTS.md`), changelog ([`CHANGELOG.md`](platforms/web/CHANGELOG.md)), `LICENSE` and `NOTICE`; every CSS/JS file under `dist/` starts with a preserved SPDX copyright header (`Aether UI · Web 0.2.0` / `Copyright 2026 AskaEth` / `Apache-2.0`). Showcase pages, examples and quickstarts are not included. Every release archive (static package and npm package) must include `CHANGELOG.md`. Copied files still work directly over `file://`. See the [Web distribution guide](platforms/web/README.md), [component catalog](platforms/web/COMPONENTS.md) and [Web changelog](platforms/web/CHANGELOG.md) for details.

Unity 0.1.1 (tag `unity/v0.1.1`) ships as the UPM package `com.askaeth.aether-ui@0.1.1` targeting design language `v0.1.0`: in a Unity 2022.3 project, use Add package from git URL in Package Manager with `https://github.com/AskaEth/AetherUI.git?path=/platforms/unity#unity/v0.1.1`, or download the UPM tarball `com.askaeth.aether-ui-0.1.1.tgz` from the [GitHub release `unity/v0.1.1`](https://github.com/AskaEth/AetherUI/releases/tag/unity/v0.1.1) and install it with Add package from tarball. The package whitelist includes `Runtime/`, `README.md`, `CHANGELOG.md`, `LICENSE.md` and `NOTICE.md` (excluding `Tests/` and `tools/`), with empty `dependencies`; see the [Unity package guide](platforms/unity/README.md), [Unity changelog](platforms/unity/CHANGELOG.md) and [Unity 0.1.1 release notes](docs/release-unity-v0.1.1.md) for details.

```html
<!doctype html>
<html lang="en" data-ae-theme="light" data-ae-density="comfortable" data-ae-transparency="mica">
<head>
  <meta charset="utf-8">
  <meta name="viewport" content="width=device-width, initial-scale=1">
  <title>Today's focus</title>
  <link rel="stylesheet" href="./aether.css">
  <script src="./aether.js" defer></script>
  <style>
    body { margin: 24px; color: var(--ae-text); background: var(--ae-bg); font-family: var(--ae-font); }
    main { max-width: 32rem; margin: 10vh auto; }
  </style>
</head>
<body>
  <main class="ae-card" data-ae-container="on">
    <h1>Today's focus</h1>
    <p>3 sessions completed, 75 minutes total.</p>
    <button type="button" class="ae-btn ae-btn-primary" data-ae-open="info">View details</button>
  </main>
  <dialog class="ae-dialog" id="info" aria-labelledby="info-title">
    <h2 id="info-title">How we count time</h2>
    <p>Only completed sessions count.</p>
    <button type="button" class="ae-btn" data-ae-close autofocus>Got it</button>
  </dialog>
</body>
</html>
```

`aether.css` includes the variables and works alone for CSS-only components. To use the five soft palette presets, load `aether-palettes.css` after it. For variables alone, use `aether-tokens.css` on its own. Load the classic script with `defer` for tabs, dialogs, enhanced dropdowns and `window.Aether.toast('Saved')`. Your page handles application logic and appearance controls. Set these attributes on `<html>`:

| Attribute | Values |
| --- | --- |
| `data-ae-theme` | `light` (default), `dark` |
| `data-ae-palette` | `default` (blue/white/rose), `ice`, `blush`, `twilight`, `midnight`; independent from theme |
| `data-ae-radius` | `default` (original), `subtle`, `none`; explicit per-element settings take priority |
| `data-ae-density` | `compact`, `comfortable` (default), `spacious` |
| `data-ae-transparency` | `mica` (default), `frosted` (semi-transparent frosted), `ultra` (ultra-transparent frosted); components can override locally. `reduced` is an accessibility solid-fill fallback that takes priority over visual levels and local overrides |
| `data-ae-surface` | `solid`, `mica`, `frosted` (default), `ultra`; components may override locally, and nested surfaces get deterministic soft color separation |
| `data-ae-container` | `off` (default), `on`; applies to the container component itself, local settings take priority and do not inherit through ordinary ancestors |

Once container surfaces are enabled, `.ae-card` uses `frosted` by default (the container surface toggle is off by default; see below). `data-ae-surface` selects solid, mica, frosted or ultra-clear glass; any component can override the root mode with the same attribute. The default frosted material uses 0.40 / 0.52 opacity in light / dark themes before the transparency profile is composed. Nested surfaces use up to three parent-relative mist, iris and peach tint layers with increasing background opacity; text, icons and controls keep their own opacity. `data-ae-transparency` remains a separate transparency profile; `reduced`, system reduced-transparency/high-contrast preferences, forced colors, or unavailable backdrop blur prioritize a solid no-blur fallback. Surface modes control fill and backdrop blur; screen-space refraction is a separate design axis.

The `data-ae-container` container surface toggle defaults to `off`: it removes background, gradient, backdrop blur and shadow from `.ae-card`, `.ae-content-panel`, `.ae-topbar`, `.ae-bottombar`, `.ae-sidebar`, `.ae-stat`, `.ae-list`, `.ae-path-editor`, `.ae-empty-state`, `.ae-detail-header`, `.ae-summary`, `.ae-table`, and `.ae-tabs [role="tablist"]` (table header/row fills and the spatial `.ae-spatial-panel.ae-card` background pseudo-element become transparent too). Set `data-ae-container="on"` on `<html>` to enable globally; an individual element may override locally with `data-ae-container="on"` or `"off"`, and the value applies only to that element without inheriting through ordinary ancestors. Controls such as buttons, inputs, selects, switches, sliders, badges and alerts, plus menu, dialog and toast overlays keep their own surfaces. The switch only controls whether the container shell is painted; it does not change `data-ae-surface`, `data-ae-transparency`, `data-ae-radius` or palette rules. Script-generated chart, code and media cards follow the root setting.

```html
<article class="ae-card">Default off: no container surface</article>
<article class="ae-card" data-ae-container="on">Locally enabled card
  <ul class="ae-list">Inner lists stay off by default</ul>
</article>
<!-- Or set <html data-ae-container="on"> globally, then close a container with data-ae-container="off" -->
```

Tinted buttons, switches, sliders, progress bars and status messages let background colors show through. Add `.ae-tint-peach` for a peach tint, or choose `.ae-tint-iris`, `.ae-tint-mist` or `.ae-tint-mint`. Forced colors follow the system palette.

## Optional Spatial 2D and per-element corners

[Compare flat and spatial components](showcase/index.html#spatial). With `aether.css` loaded, wrap one component in a scene and choose a pose:

```html
<div class="ae-spatial-scene" data-ae-spatial="on" style="max-width:20rem;margin:2rem auto">
  <article class="ae-card ae-spatial-panel ae-tint-mist" data-ae-container="on" data-ae-pose="card" data-ae-radius="subtle">
    <h2 data-ae-depth="far">Today's focus</h2>
    <label data-ae-depth="near" style="display:block">Goal (minutes)
      <input class="ae-input" type="number" value="45" data-ae-radius="none">
    </label>
  </article>
</div>
```

Choose `sidebar` for a side turn, `card` for a tilt or `dock` for an upward pitch. Remove `data-ae-spatial` or set it to `off` to return to the flat view. Breathing is off by default; add `data-ae-breathe="on"` to the scene to enable it. Reduced motion keeps the pose still. Use `<html data-ae-radius="subtle">` for smaller corners throughout the page (10 / 6 / 3 px on panels / controls / micro elements). Override individual components with `data-ae-radius="default"` for their original shape, `subtle` for small corners, or `none` for square corners. Remove the local attribute to follow the page again. Nested controls, new menus, toasts and dialogs follow the page independently. See the [local toggle example](docs/components.md#局部圆角与-spatial-2d).

## Monitoring charts and code cards

`Aether.chart(host, options)` draws inline SVG line, area, grouped bar and sparkline charts. Series can be toggled; keyboard and pointer input inspect samples; an expandable table exposes every value. `Aether.codeCard(host, options)` safely presents source text, line numbers and basic syntax colors, with a selectable-text fallback when clipboard access is denied. `wrap: true/false` toggles line wrapping versus horizontal scrolling while keeping line numbers and the scroll region; the gallery code dialog has live controls for both modes. Use `null` for missing samples. Code-card updates validate all fields before committing; malformed types preserve the prior render. `Aether.confirm(options)` opens a confirmation dialog for destructive actions and returns `Promise<boolean>`. `Aether.toast(message)` provides transient status feedback. Both components work offline without extra libraries.

Open the [English offline quickstart](showcase/quickstart.en.html) or [Chinese quickstart](showcase/quickstart.html). The examples use a deferred classic script, themed blue/rose/teal/slate data colors, and global or per-element corner settings. See [chart options and keyboard controls](docs/components.md#图表-charts) and [CodeCard](docs/components.md#代码卡片-codecard).

## Page transitions, keep-alive and orientation

- **Page/view transition orchestration**: Web `Aether.transition` (`mount` / `go` / `cancel` / `destroy` / `whenIdle`) and Unity `AetherViewTransition` (`Mount` / `Go` / `Cancel` / `Destroy` / `Advance`) provide routing-agnostic orchestration primitives: exit the old view and wait, call the project's `render` to mount the new view, then enter the new view; they handle latest-wins cancellation, stale render discarding, error cleanup, focus/scroll and reduced motion. Routes, history, URLs and data loading remain the project's responsibility; existing component animations are untouched and no visible container surface or inset shadow is added. JVM / Go / Python have no orchestration primitive yet.
- **Keep-alive across views**: add `data-ae-keep-alive="stable-key"` to a Web component root, or use Unity `AetherElement.KeepAlive` / `KeepAliveKey` (optionally with `AetherKeepAliveSlot` placeholders). The same DOM / VisualElement instance, input values, timers and event state are preserved across transitions; transition leftovers are cleared on restore without freezing width/height or position, so responsive layout continues to apply.
- **Orientation**: Web, JVM, Go, Python and Unity support a shared orientation parameter that defaults to horizontal and can switch to vertical: Web `data-ae-orientation="horizontal|vertical"` (Tabs sync `aria-orientation` and Up/Down keys; field groups and action groups stack vertically), and JVM / Go / Python / Unity expose `Orientation` / `Orientation` / `Orientation` / `AetherOrientation`, paired with `AetherFieldGroup`, `AetherTabs` and `AetherRadioGroup` for tabs, selection groups and field groups; narrow widths clip or wrap without overflow.

See the component guide [docs/components.md](docs/components.md) (sections on page transition orchestration, keep-alive and orientation), the [Web package guide](platforms/web/README.md), [Unity package guide](platforms/unity/README.md), [JVM guide](platforms/jvm/README.md), [Go guide](platforms/go/README.md) and [Python guide](platforms/python/README.md). Live examples: [page transition](showcase/examples/page-transition.html), [keep-alive](showcase/examples/keep-alive.html) and [orientation](showcase/examples/orientation.html).

## Repository and documentation

| Path | Contents |
| --- | --- |
| [docs/cross-platform-design-foundation.md](docs/cross-platform-design-foundation.md) | Pre-implementation cross-platform design principles, shared semantics, native mapping boundaries and conformance |
| [foundations/tokens.json](foundations/tokens.json) | Platform-independent colors, dimensions, typography, shadows, materials and motion |
| [docs/design-language.md](docs/design-language.md) | Visual brand and composition, Pure / Mist / Prism, material selection and fallbacks |
| [docs/components.md](docs/components.md) | Component usage, interaction states, keyboard behavior and accessibility |
| [docs/architecture.md](docs/architecture.md) | Native mappings, verification, independent releases, first-version approval and read-only Studio notes |
| [docs/release-web-v0.2.0.md](docs/release-web-v0.2.0.md) | Web v0.2.0 release notes: version mapping, changes, fixes, known limitations, verification summary and package contents |
| [docs/release-unity-v0.1.1.md](docs/release-unity-v0.1.1.md) | Unity v0.1.1 release notes: version mapping (`unity/v0.1.1` / `com.askaeth.aether-ui@0.1.1`), UPM installation, features and component inventory, 11 Editor suites with 9869 checks, requirements and known limitations, package contents and license |
| [docs/verification-web-v0.1.0.md](docs/verification-web-v0.1.0.md) | Per-item Web v0.1.0 first-version gate verification results, environment and open confirmations (historical first-version record) |
| [platforms/web/dist/](platforms/web/dist/) | Static runtime of the first reference implementation: `aether.css`, `aether.js`, `aether-tokens.css`, `aether-palettes.css`, optional `aether-navigation.css` and the generic `media/` components (all with SPDX copyright headers); release packages take only the runtime, [component catalog](platforms/web/COMPONENTS.md), usage instructions, [changelog](platforms/web/CHANGELOG.md), license and [NOTICE](NOTICE) |
| [platforms/web/README.md](platforms/web/README.md) | Web distribution `@askaeth/aether-ui@0.2.0`: install, load order and static-copy usage; shares runtime files with the static release package |
| [platforms/web/COMPONENTS.md](platforms/web/COMPONENTS.md) | Shipped component catalog: generic names, demand aliases, CSS classes, `Aether.*` / `Aether.media` APIs and minimal usage |
| [platforms/web/CHANGELOG.md](platforms/web/CHANGELOG.md) | Web platform changelog: Added, Changed, Fixed and Notes for 0.1.0 through 0.2.0; shipped with every static and npm release package |
| [platforms/jvm/README.md](platforms/jvm/README.md) | JVM / Java Swing package guide (0.1.0): `aether.ui` source package, token mapping, `ContainerMode` container surface toggle (including `AetherChart`, `AetherPathListEditor`, `AetherEmptyState`, `AetherStat`, `AetherSummary`, `AetherDetailHeader`, `AetherContentPanel` and `AetherDrawer`; `AetherSkeleton` / `AetherSpinner` paint no container shell) and `AetherTopbar` / `AetherBottombar` / `AetherSidebar` layout shells, base, interactive and content controls (text field, text area, select, checkbox, radio, slider, progress, alert, tabs, menu, table, code card, chart, path list editor, empty state, stat, summary, detail header, content panel, drawer, skeleton, spinner, dialog, toast) and shared orientation `Orientation` (`AetherTabs` / `AetherRadioGroup` / `AetherFieldGroup`, horizontal by default; no page transition orchestration or keep-alive primitive yet), headless verification (2361 checks, covering content surface components, content panel/drawer/skeleton/spinner, the path list editor and orientation) and known differences (content surface components and the content panel are Java2D-drawn text and decoration without Web SVG placeholders or responsive sizing, and the detail header cover image is supplied by the host; the drawer is an inline Swing panel rather than a native `JDialog` and does not take over window layering or focus trapping; skeleton and spinner are Java2D approximations and ignore `ContainerMode`) |
| [platforms/go/README.md](platforms/go/README.md) | Go standard-library zero-dependency package guide (0.1.0): module `github.com/AskaEth/AetherUI/platforms/go`, package `aetherui`, tokens/palettes/theme, surface resolution, `ContainerMode` container surface toggle (card, tab list, topbar/bottombar/sidebar layout shells, table, code card, chart, empty state, stat, summary, detail header, content panel, drawer (`AetherDrawer`, a container surface component) and path list editor; skeleton and spinner paint no container shell), `image/draw` rendering core and controls (card, button, badge, switch, label, checkbox, radio, slider, progress, alert, tabs, text field, text area, select, menu, table, code card, chart, content components (empty state, stat, summary, detail header), content panel, drawer, skeleton, spinner, path list editor, topbar/bottombar/sidebar layout shells, dialog, toast), `go vet` / `go test` verification (tokens/surface/container-toggle alignment and render assertions covering code card, chart, content components, detail header/content panel/drawer, skeleton/spinner and path editor) and shared orientation `Orientation` (`AetherTabs` / `AetherRadioGroup` / `AetherFieldGroup`, horizontal by default; no page transition orchestration or keep-alive primitive yet), known limitations (no event loop or animation timers, inputs are drawing-layer views, layout-shell children are lightweight items, menu/table/code card/chart/content components/detail header/content panel/skeleton/spinner/path editor are immediate-draw, the drawer is an immediate-draw panel whose `OpenProgress` is host-driven and whose wrapped-text `Body` has no internal scrolling or child component tree, ASCII-only bitmap font, no real blur) |
| [platforms/python/README.md](platforms/python/README.md) | Python 3 standard-library zero-dependency package guide (0.1.0): package `aether_ui`, tokens/palettes/theme, surface resolution, `ContainerMode` container surface toggle (`GlassCard`, the `AetherTabs` tab list, the `AetherTopbar` / `AetherBottombar` / `AetherSidebar` layout shells, `AetherDrawer`, the root/container shells of content components `AetherEmptyState` / `AetherStat` / `AetherSummary` / `AetherDetailHeader`, `AetherContentPanel`, `AetherPathListEditor`, `AetherTable`, `AetherCodeCard` and `AetherChart`; default `OFF`, local overrides win; `AetherSkeleton` / `AetherSpinner` are flat loading elements that paint no container shell; `AetherMenu`, the `AetherSelect` dropdown, `AetherDialog` and `AetherToast` overlays plus buttons, inputs, switches, sliders, badges and alerts keep their own surfaces), pure standard-library RGBA canvas rendering core with a built-in 5×7 bitmap font, base components (`GlassCard`, `AetherButton`, `AetherBadge`, `AetherSwitch`, `AetherLabel`), interactive controls (`AetherCheckbox`, `AetherRadio` / `AetherRadioGroup`, `AetherFieldGroup`, `AetherSlider`, `AetherProgress`, `AetherAlert`, `AetherTabs`), advanced inputs and overlays (`AetherTextField`, `AetherTextArea`, `AetherSelect`, `AetherDialog`, `AetherToast`), content and path components (`AetherEmptyState`, `AetherStat`, `AetherSummary`, `AetherDetailHeader`, `AetherContentPanel` with `ContentAlign`, `AetherPathListEditor`), data display (`AetherMenu`, `AetherTable`, `AetherCodeCard`, `AetherChart`) and layout/loading (`AetherTopbar`, `AetherBottombar`, `AetherSidebar`, `AetherDrawer`, `AetherSkeleton`, `AetherSpinner`), `unittest` verification (140 tests covering tokens.json alignment, render pixels, component states and local overrides, `ContainerMode`, overlay surfaces, orientation / vertical Tabs / groups and the zero-third-party-dependency check), shared orientation `Orientation` (`AetherTabs` / `AetherRadioGroup` / `AetherFieldGroup`, horizontal by default; no page transition orchestration or keep-alive primitive yet), `showcase` PNG export example (including content, data display, layout, drawer and loading cards) and known limitations (no event loop or animation timers, host-driven interaction state and transition/timer progress, ASCII-only bitmap font, no real blur or background sampling, `AetherContentPanel` is immediate-draw (no child component tree or click handling; the host hit-tests action buttons via `action_bounds()`), layout shells and drawer are lightweight immediate-draw (lightweight child items and a wrapped-text drawer body), skeleton and spinner are static immediate-draw, and a read-only canvas without undo, layer tree, text selection, scrolling or hit testing) |
| [platforms/qt/](platforms/qt/README.md) | Qt Quick sources, native gallery and tests. See the [Qt 0.1.0 release notes](docs/release-qt-v0.1.0.md). |
| [platforms/unity/README.md](platforms/unity/README.md) | Unity source and UPM package guide (release 0.1.1, tag `unity/v0.1.1`, UPM Git URL `https://github.com/AskaEth/AetherUI.git?path=/platforms/unity#unity/v0.1.1` or the release tarball `com.askaeth.aether-ui-0.1.1.tgz`; release contents `Runtime/`, `README.md`, `CHANGELOG.md`, `LICENSE.md`, `NOTICE.md`): UPM package `com.askaeth.aether-ui` (Unity 2022.3, namespace `Aether.UI`, targeting `language/v0.1.0`), zero external dependencies; `Runtime/Core/` provides tokens, five paired palettes, theme and local overrides, surface resolution, radius modes and easing, while `Runtime/Components/` provides the UI Toolkit visual foundation and full component set (first controls `AetherCard`, `AetherButton`, `AetherBadge`, `AetherAlert`, `AetherSwitch`, `AetherCheckbox`, `AetherRadio` / `AetherRadioGroup`, `AetherFieldGroup`, `AetherOrientation`, `AetherSlider`, `AetherProgress`, `AetherTextField`, `AetherTextArea`, `AetherSelect`, `AetherTabs`, `AetherList` / `AetherListItem`; overlays `AetherDialog`, `AetherDrawer`, `AetherToast` / `AetherToastRegion`, `AetherMenu`; layout shells `AetherTopbar` / `AetherBottombar` / `AetherSidebar`; loading `AetherSkeleton`, `AetherSpinner`; data display `AetherTable`, `AetherCodeCard`, `AetherChart`; content surfaces `AetherEmptyState`, `AetherStat`, `AetherSummary`, `AetherDetailHeader`, `AetherContentPanel`; path `AetherPathListEditor`, media `AetherVideoPlayer` (including live UI mode), dynamic motion helper `AetherMotion`, page/view transition orchestration and keep-alive `AetherViewTransition` (with `AetherKeepAliveSlot` and `AetherElement.KeepAlive` / `KeepAliveKey`), with L-shaped focus highlight, `ContainerMode` and accessibility fields); all 11 suites in `Tests/Editor/` passed locally with 9869 checks on Unity Editor 6000.7.1f1. Known limitations (UI Toolkit has no real backdrop blur or background sampling, no CSS shadows or inner shadows, no UXML/USS assets or SVG renderer, no bundled monospace font or syntax highlighting, Chart has no pointer tooltip, screen-reader nodes and system preferences must be supplied by the host, the Unity reflection backend of `AetherVideoPlayer` requires the host to enable the built-in `com.unity.modules.video` module (no player library is bundled), live mode has no DVR, live edge or subtitle track parsing, and Spatial 2D and the remaining generic media components (such as media lists) are not implemented) |
| [tools/token-check/README.md](tools/token-check/README.md) | Cross-platform token alignment checker (0.1.0): read-only Python 3 standard-library script reading `foundations/tokens.json` to check Web / JVM / Go / Python and five preview sources. All 1819 checks pass (Web 474, JVM 323, Go 471, Python 546, previews 5). It discovers `platforms/` directories dynamically and reports Unity and Qt as skipped because neither has a dedicated checker |
| [studio/README.md](studio/README.md) | [Aether Studio read-only version](studio/index.html) guide: how to open it, four views, view controls and read-only boundaries |
| [showcase/](showcase/) | Offline showcase, component gallery, palette preview, example pages and [Chinese/English quickstarts](showcase/quickstart.html) for GitHub Pages and composition checks; not included in release packages |

The gallery, examples and detailed specifications are in Chinese. One monorepo holds the shared design language. Each platform implements, tests and releases its own library and declares the design language version it targets. Current deliveries are Web v0.2.0 (tag `web/v0.2.0`), the JVM / Java Swing package v0.1.0, the Go standard-library zero-dependency package v0.1.0, the Python 3 standard-library zero-dependency package v0.1.0, the Unity / C# UPM package v0.1.1 (tag `unity/v0.1.1`, `com.askaeth.aether-ui`, UI Toolkit components, video player and dynamic motion helper), the Qt Quick source package v0.1.0 (tag `qt/v0.1.0`), the Aether Studio read-only version and the token-check alignment tool (1819 checks passing across nine platforms).

Explicit user approval of the first Web version is still pending. Studio includes gallery screenshots. Editing and export are planned.

### Platform roadmap

Six of the sixteen component libraries have shipped. Five are in development preview and five are planned. JavaFX and Java Swing count separately. Qt Quick counts once across all three desktop targets.

| Status | Count | Component libraries |
| --- | ---: | --- |
| Released | 6 | Web, Qt Quick, Java Swing, Go, Python, Unity |
| Development preview | 5 | [SwiftUI](platforms/apple/README.md), [Jetpack Compose](platforms/android/README.md), [WinUI 3](platforms/windows/README.md), [Flutter](platforms/flutter/README.md), [Rust / Iced](platforms/rust/README.md) |
| Planned | 1 | Unreal Engine 4/5 |
| Future plans | 4 | GTK 4, Godot, Avalonia, JavaFX |

The [development previews](docs/native-preview.md) include 16 shared components. Flutter and Rust / Iced each provide 66 components. For Flutter, open the [component gallery](platforms/flutter/example/lib/gallery.dart) from the focus planner’s More menu, or see [12 examples at two screen sizes](https://askaeth.github.io/AetherUI/studio/#flutter). The [Iced gallery](https://askaeth.github.io/AetherUI/studio/#rust) runs on ARM64 Linux under Wayland with both Vulkan and software rendering. See the [Rust setup guide](platforms/rust/README.md). These packages have not been released. Test coverage varies by platform. See the [proposed mappings and checks](docs/cross-platform-design-foundation.md#22-平台适配层).

## License

[Apache License 2.0](LICENSE) (`Apache-2.0`). Copyright and license notices are in [NOTICE](NOTICE).
