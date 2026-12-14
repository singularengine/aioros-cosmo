# Changelog

Every notable change to Aioros.Cosmo, its packages and its templates. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and versions follow [Semantic Versioning](https://semver.org/). While Aioros.Cosmo is in preview, a version can break the public API; such changes are listed under **Breaking**.

## [Unreleased]

### Changed

- Aioros.Cosmo and its template build on Aioros 0.1.0-preview.18, which makes its client and server conventions errors in every app. The Gallery keeps its only server registration, the reference images' endpoint, in `Program.Server.cs`, and needs no other change; the template has no server code. Toasts appear again on the web: Aioros answered a command that adds a toast from the page's plan, without the card only its engine writes, and now runs it on the engine when the page holds a notification manager ([aioros#244](https://github.com/singularengine/aioros/pull/244)). The Gallery lists the UI state its commands change in `a:Web.Keep` (an open dialog, sheet, drawer or command palette, the sidebar's state and size, the pagination's page and the loading and failed states), as Aioros asks since 0.1.0-preview.15 (`AIOROS044`), so a later post no longer loses that state. See [Aioros's changelog](https://github.com/singularengine/aioros/blob/main/CHANGELOG.md).

### Fixed

- The timers of the scroll area's bars, the code block's copied check, the select's scroll buttons, the navigation menu's delays and the toasts' expiry tick on the UI thread's own queue (a `DispatcherTimer`) on the system's clock, rather than posting from a thread-pool timer. A tick that fired after the app's dispatcher was shut down or set up again (an Avalonia app closing, or a headless test session that isolates each test) reached a dispatcher that was gone or created a new one on the wrong thread, which crashed the desktop tests. On another clock, a test's fake one, they still tick through that clock.

## [0.1.0-preview.3] - 2026-12-12

### Changed

- Aioros.Cosmo and its template build on Aioros 0.1.0-preview.13 and Avalonia 12.2.1, which bring Aioros's fixes since 0.1.0-preview.8 to every Cosmo app. See [Aioros's changelog](https://github.com/singularengine/aioros/blob/main/CHANGELOG.md).

### Fixed

- A code block with actions whose title is set after it is shown, as a bound `Title` is, no longer throws "already has a visual parent" on Avalonia 12.2: its actions move from the float to the header, one presenter at a time ([#7](https://github.com/singularengine/aioros-cosmo/issues/7)).

## [0.1.0-preview.2] - 2026-12-09

### Changed

- Aioros.Cosmo and its template build on Aioros 0.1.0-preview.8, which brings Aioros's fixes since 0.1.0-preview.1 to every Cosmo app, its security fixes included. See [Aioros's changelog](https://github.com/singularengine/aioros/blob/main/CHANGELOG.md).

### Fixed

- An empty state's long title wraps and centers each of its lines on the desktop, as it does on the web ([#2](https://github.com/singularengine/aioros-cosmo/issues/2)).

## [0.1.0-preview.1] - 2026-11-09

### Added

- The first public preview: components, themes, charts and Markdown for Aioros apps, and the `cosmo-app` template.

[Unreleased]: https://github.com/singularengine/aioros-cosmo/compare/v0.1.0-preview.3...HEAD
[0.1.0-preview.3]: https://www.nuget.org/packages/Aioros.Cosmo/0.1.0-preview.3
[0.1.0-preview.2]: https://www.nuget.org/packages/Aioros.Cosmo/0.1.0-preview.2
[0.1.0-preview.1]: https://www.nuget.org/packages/Aioros.Cosmo/0.1.0-preview.1
