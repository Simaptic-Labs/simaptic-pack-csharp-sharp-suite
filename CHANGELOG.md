# Changelog

All notable changes to `empire-pack-csharp-sharp-suite` are documented here, in the
[Keep a Changelog](https://keepachangelog.com/en/1.1.0/) format. Versions follow
[semver](https://semver.org): patch for a module fix, minor for a new module or
option, major for a removed or renamed module or a removed option.

## [Unreleased]

### Added

- `csharp_situational_awareness_standin`: StandIn — modern AD recon (RBCD,
  Shadow Credentials verification, computer account creation, ACLs, trusts).
  Closes https://github.com/BC-SECURITY/Empire-Sponsors/issues/1413

## [1.0.0]

### Added

- Initial release: four `csharp-sharp-suite` modules ported from
  FuzzySecurity Sharp-Suite upstream commit
  [`1d1f0ab`](https://github.com/FuzzySecurity/Sharp-Suite/tree/1d1f0ab6d176083aa8ddd755766642667373a0f0):
  - `csharp/management/SwampThing` — PEB `CommandLine` spoof.
  - `csharp/management/UrbanBishop` — APC shared-section shellcode injection.
  - `csharp/management/DesertNut` — PROPagate window-subclass injection.
  - `csharp/management/WindfarmDynamite` — WNF callback-pointer shellcode injection.
  Library source ships in the pack under `pack/module_source/csharp/` and is
  compiled against in CI.
