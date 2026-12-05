# Changelog

All notable changes to this project are documented in this file.

The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this
project uses [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Fixed

- Allow quota refreshes to retry after cancellation and share concurrent requests for the same account.
- Keep the switch journal available when credential rollback is blocked. Restore the active profile and restart the client if switch preparation fails.
- Stop switching when shared-process inspection fails or the local project catalog has an unknown format. Remove stale local server mappings for deleted projects.
- Require an HTTPS browser address and a confirmed login notification during OAuth sign-in.
- Build the installer from the selected packaging output directory and validate release tags before using their version in later steps.

## [1.4.4] - 2026-11-08

### Fixed

- Stop recreating removed projects from historical saved folders, even when those
  folders and old chat working-directory hints still exist on disk.
- Treat an explicit active local project list, including an empty list, as the
  source of truth when switching accounts. Do not restore removed entries from
  stale inactive-account caches; retain cloud state and source folders.

## [1.4.3] - 2026-11-08

### Fixed

- Preserve filesystem project definitions and local chat associations when switching
  ChatGPT accounts with clients that store account-scoped renderer state. Recover
  missing local metadata from saved account states without copying cloud sidebar
  state, remote projects, credentials, or conversation contents.
- Back up local state before compatibility migration and restore it together with
  credentials after a failed switch or interrupted-switch recovery. Unknown state
  schemas stop the switch before replacing the login.

## [1.4.2] - 2026-11-04

### Fixed

- Continue querying quota when optional app-server account metadata times out,
  instead of ending the refresh before requesting current usage.
- Allow manual refresh to cancel and take over a background refresh without waiting
  for every connection's network timeout.
- Show refresh progress and label cached timestamps as previous data; report failed
  quota refreshes accurately and continue with remaining connections after a provider fails.

## [1.4.1] - 2026-10-14

### Fixed

- Restored the ChatGPT account rename action, with saved names reflected in the
  connection list, details, current connection, and tray menu.
- Display short-term (including five-hour) and weekly quota reset times separately
  in the connection list and current-connection summary.

## [1.4.0] - 2026-10-07

### Changed

- Rebuilt the home page as a dark connection ledger with an active-connection
  summary, provider icons, and a details panel for the selected connection.
- Refresh account quotas, API balances, and official provider model catalogs on
  startup and every two minutes by default, with a configurable 1–120 minute interval.
- Display model capabilities returned by the official APIs, including context size,
  output limits, image input, and supported reasoning efforts.
- Updated DeepSeek model defaults and Qwen region, endpoint, and model metadata handling
  to match current official information.

### Fixed

- Distinguished ChatGPT Pro 5x, 10x, and 25x plans while retaining an explicit
  refresh-needed label for previously stored Pro 20x metadata.
- Retrieve workspace names from ChatGPT account details and match the selected
  account identifier so Team/Business accounts display the correct workspace name.
- Display actual quota window durations and mark unavailable windows as inapplicable
  instead of assuming five-hour and weekly limits for every account.
- Keep usage credits separate from currency balances and avoid showing an unavailable
  balance as zero.

## [1.3.2] - 2026-08-15

### Fixed

- Removed personal-account ownership copy from OAuth cards so non-workspace accounts
  show only their email address without a dangling separator.
- Restricted organization-name display to workspace plans and normalized legacy
  `Personal` workspace metadata to the explicit unknown-organization fallback.
- Recognized additional Team/Business plan aliases and kept later valid workspace
  signals from being hidden by an earlier unknown plan value.
- Rebuilt the unified connection index immediately after successful connection
  refreshes so repaired ownership metadata is projected without an application restart.

## [1.3.1] - 2026-08-14

### Fixed

- Restored GPT Controller-managed Codex provider settings before uninstalling so
  DeepSeek and Qwen connections cannot leave a deleted credential-helper path in
  `config.toml`; unsafe or conflicting restores now stop with an explicit warning.
- Displayed the effective ChatGPT workspace beside each account email, retained a
  previously known workspace name when refreshed tokens contain sparse metadata,
  and provided explicit personal and unknown-workspace fallbacks.
- Recognized current workspace plan variants and matched multi-workspace accounts by
  their active workspace identifier instead of guessing from the available names.

## [1.3.0] - 2026-08-09

### Added

- Added Alibaba Cloud Model Studio Qwen as the second Responses API provider, with
  official endpoint mapping for Beijing, Singapore, Virginia, Frankfurt, and Tokyo.
- Added dynamic Qwen model discovery, per-region caching, and an explicit low-cost
  Responses Function Call compatibility check before a model can be applied.
- Added a shared searchable model selection dialog for DeepSeek and Qwen.
- Added an in-card model switcher for DeepSeek V4 Flash and V4 Pro.
- Added crash-recoverable Codex managed-field transactions for active model changes.

### Changed

- Generalized API provider switching so DeepSeek and Qwen share the same encrypted
  original-config backup, crash recovery state, API-to-API rollback, and credential helper.
- Upgraded the connection index to schema v2 with automatic schema v1 migration while
  retaining existing DeepSeek metadata and credentials.
- Redesigned the connection workspace into two balanced lanes separated by a central
  divider: ChatGPT OAuth accounts on the left and model API connections on the right.
- Reworked account and API cards into equal-width, equal-height compact rows. Account
  cards now lead with email, while API cards lead with provider; redundant avatars,
  nicknames, protocol subcopy, and model descriptions were removed.
- Expanded the local Codex model catalog to include both supported DeepSeek V4 models.

### Fixed

- Matched the animated active-card outline to each card's plan or provider accent color
  while preserving the edge-aligned trace path.

## [1.2.1] - 2026-08-04

### Changed

- Standardized dialogs, menus, inputs, focus states, and destructive actions around a
  consistent minimal visual system.
- Replaced account-specific global copy with provider-neutral connection and model API
  terminology.
- Split OAuth accounts and API providers into independent card templates, with a reusable
  API presentation model for future providers.
- Redesigned API connection cards as a responsive status ledger for provider, model,
  protocol, endpoint, CNY balance, validation state, and API actions.

### Fixed

- Removed API-key identifiers and USD balances from API card presentation data and UI.
- Improved keyboard focus visibility, accessible control names, minimum action targets,
  long-value tooltips, and compact-window behavior across the connection experience.

## [1.2.0] - 2026-08-02

### Added

- Added a single DeepSeek V4 Flash connection using the official Responses API.
- Added a DPAPI-protected API-key store and command-backed Codex credential helper.
- Added balance refresh, explicit low-cost Responses testing, and transactional provider switching.
- Added a versioned unified connection index for ChatGPT and DeepSeek providers.

### Changed

- Centralized application versioning and standardized the tag-based release process.
- Reworked the main page into unified ChatGPT OAuth and DeepSeek connection management.
- Require Codex 0.146.0 or newer before enabling the DeepSeek provider.
- Renamed the application, assemblies, installer, and release artifacts to GPT Controller.
- Migrated 1.1.x data to `%LOCALAPPDATA%\GptController` with new DPAPI entropy while
  retaining the previous data directory as an untouched fallback.

## [1.1.5] - 2026-07-30

### Changed

- Added separate five-hour and weekly quota cards.

## [1.1.4] - 2026-07-27

### Fixed

- Improved account switching and quota refresh reliability.

## [1.1.3] - 2026-07-25

### Fixed

- Fixed issues found after the UI redesign release.

## [1.1.1] - 2026-07-24

### Changed

- Redesigned the application UI and added the current application icon.

## [1.0.1] - 2026-07-24

### Added

- Published the initial release under the previous application name.

[Unreleased]: https://github.com/JunDengH/gpt-controller/compare/v1.3.2...HEAD
[1.3.2]: https://github.com/JunDengH/gpt-controller/compare/v1.3.1...v1.3.2
[1.3.1]: https://github.com/JunDengH/gpt-controller/compare/v1.3.0...v1.3.1
[1.3.0]: https://github.com/JunDengH/gpt-controller/compare/v1.2.1...v1.3.0
[1.2.1]: https://github.com/JunDengH/gpt-controller/compare/v1.2.0...v1.2.1
[1.2.0]: https://github.com/JunDengH/gpt-controller/compare/v1.1.5...v1.2.0
[1.1.5]: https://github.com/JunDengH/gpt-controller/compare/v1.1.4...v1.1.5
[1.1.4]: https://github.com/JunDengH/gpt-controller/compare/v1.1.3...v1.1.4
[1.1.3]: https://github.com/JunDengH/gpt-controller/compare/v1.1.1...v1.1.3
[1.1.1]: https://github.com/JunDengH/gpt-controller/compare/v1.0.1...v1.1.1
[1.0.1]: https://github.com/JunDengH/gpt-controller/releases/tag/v1.0.1
