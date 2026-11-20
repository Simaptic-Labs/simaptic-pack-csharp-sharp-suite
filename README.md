# empire-pack-csharp-sharp-suite

FuzzySecurity Sharp-Suite C# modules

This Empire module pack is maintained by hand: its modules were never part of
Empire core. See [CONTRIBUTING.md](CONTRIBUTING.md).

- The module list is in [`pack/README.md`](pack/README.md).
- The pack is installed through Empire's module marketplace and the plugin
  registry, not by cloning this repository. See [docs/INSTALLING.md](docs/INSTALLING.md).
- The modules are for authorized security testing, red-team engagements and
  research only. See [docs/SECURITY.md](docs/SECURITY.md).

Documentation: [docs/INSTALLING.md](docs/INSTALLING.md),
[docs/SECURITY.md](docs/SECURITY.md), [CONTRIBUTING.md](CONTRIBUTING.md).

## Sources and licenses

Every vendored source under `pack/module_source/csharp/<tool>/` is pinned to an upstream commit in
[`UPSTREAM.yaml`](UPSTREAM.yaml). CI rebuilds each module from that pinned source.

<!-- sources:start -->
| Source | Upstream | Commit | License |
|---|---|---|---|
| `pack/module_source/csharp/CommandLineShim` | [commandlineparser/commandline](https://github.com/commandlineparser/commandline) | [`1e3607b`](https://github.com/commandlineparser/commandline/tree/1e3607b97af6141743edb3c434c06d5b492f6fb3) | MIT |
| `pack/module_source/csharp/DesertNut` | [FuzzySecurity/Sharp-Suite](https://github.com/FuzzySecurity/Sharp-Suite) | [`1d1f0ab`](https://github.com/FuzzySecurity/Sharp-Suite/tree/1d1f0ab6d176083aa8ddd755766642667373a0f0) | BSD-3-Clause |
| `pack/module_source/csharp/StandIn` | [FuzzySecurity/StandIn](https://github.com/FuzzySecurity/StandIn) | [`ff3df90`](https://github.com/FuzzySecurity/StandIn/tree/ff3df906be4f1b8ff04f92f68a877cd7a1bc7f6e) | none (see NOTICE) |
| `pack/module_source/csharp/SwampThing` | [FuzzySecurity/Sharp-Suite](https://github.com/FuzzySecurity/Sharp-Suite) | [`1d1f0ab`](https://github.com/FuzzySecurity/Sharp-Suite/tree/1d1f0ab6d176083aa8ddd755766642667373a0f0) | BSD-3-Clause |
| `pack/module_source/csharp/UrbanBishop` | [FuzzySecurity/Sharp-Suite](https://github.com/FuzzySecurity/Sharp-Suite) | [`1d1f0ab`](https://github.com/FuzzySecurity/Sharp-Suite/tree/1d1f0ab6d176083aa8ddd755766642667373a0f0) | BSD-3-Clause |
| `pack/module_source/csharp/WindfarmDynamite` | [FuzzySecurity/Sharp-Suite](https://github.com/FuzzySecurity/Sharp-Suite) | [`1d1f0ab`](https://github.com/FuzzySecurity/Sharp-Suite/tree/1d1f0ab6d176083aa8ddd755766642667373a0f0) | BSD-3-Clause |
<!-- sources:end -->
