# Changelog

All notable changes to this project are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/), and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

## [0.2.0] - 2026-12-30

### Added

- Characterization tests covering configuration defaults, snake-case JSON naming, API service discovery, client creation, custom handlers, deserialization, and culture handling.
- CI workflow for restore, dependency audit, build, and tests on pushes and pull requests.
- Release workflow with tag/package version validation, dependency audit, build and test gates, package artifact upload, and a protected `release` environment.
- NuGet Trusted Publishing through short-lived GitHub OIDC credentials.
- Dependabot updates for NuGet packages and GitHub Actions.
- Release instructions in `RELEASING.md`.
- Additional API service module examples and sample models in the sample projects.

### Changed

- Upgraded Refit from 5.2.1 to 7.2.22.
- Updated samples and the test/build environment to .NET 10; the library continues to target `netstandard2.0`.
- Split the sample application into `FetchData.Sample.Console` and `FetchData.Sample.Shared` projects.
- Pinned the .NET SDK to 10.0.115 with `latestPatch` through `global.json`.
- Pinned CI and release GitHub Actions to immutable commit SHAs.
- Restricted workflow permissions by default.

### Fixed

- Skipped the `Accept-Language` header when the current culture has no name, fixing client creation under invariant globalization.

### Security

- Addressed CVE-2024-51501 by upgrading Refit to 7.2.22.
- Enabled NuGet audit for direct and transitive dependencies, failing restore for `NU1901`–`NU1904` findings of low or higher severity.
- Added CI vulnerability reporting for direct and transitive NuGet dependencies.
- Removed the legacy third-party NuGet publishing workflow that used a long-lived API key.

## [0.1.2] - 2021-11-20

### Added

- Added the MIT license file.

### Fixed

- Registered API services from each module's own assembly instead of the calling assembly.

## [0.1.1] - 2021-02-24

### Changed

- Updated NuGet package metadata with title, description, tags, authors/owners, and copyright details.
- Added a NuGet package badge to the README.

## [0.1.0] - 2021-02-21

### Added

- Initial release targeting `netstandard2.0`.
- API configuration for host, timeout, and JSON naming mode.
- Refit service registration through module interfaces with Fusillade request scheduling.
- Logging handler configuration through `ILoggerFactory`.
- Custom `DelegatingHandler` support.
- Default `Accept-Language` header based on the current culture.

[Unreleased]: https://github.com/ahmadtantowi/FetchData/compare/0.2.0...master
[0.2.0]: https://github.com/ahmadtantowi/FetchData/releases/tag/0.2.0
[0.1.2]: https://github.com/ahmadtantowi/FetchData/releases/tag/0.1.2
[0.1.1]: https://github.com/ahmadtantowi/FetchData/releases/tag/0.1.1
[0.1.0]: https://github.com/ahmadtantowi/FetchData/releases/tag/0.1.0
