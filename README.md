# FSharp.ModelContextProtocol [![NuGet Status](https://img.shields.io/nuget/v/FSharp.ModelContextProtocol.Core.svg?style=flat)](https://www.nuget.org/packages/FSharp.ModelContextProtocol.Core/) [![GitHub Actions](https://github.com/fsprojects/FSharp.ModelContextProtocol/workflows/Build%20main/badge.svg)](https://github.com/fsprojects/FSharp.ModelContextProtocol/actions?query=branch%3Amain)

F#-friendly model binding, validation, JSON schema and result helpers for the official MCP C# SDK

**FSharp.ModelContextProtocol** binds the arguments of MCP tools to F# types, reports every wrong argument in one error result that the model can act on, and advertises a JSON schema that agrees with the binder. It reuses the [official MCP C# SDK](https://github.com/modelcontextprotocol/csharp-sdk) for transports, protocol types and tool metadata and adds only the F# layer.

> **Status**: the repository is under construction. No package is published yet.

Please contribute to this project. Don't ask for permission, just fork the repository and send pull requests.

Please also join the [F# Open Source Group](http://fsharp.github.com)

## Features

* **Model binding**: one pass over all arguments of a call; a wrong argument never hides another one, and the method runs only when every argument is valid.
* **Validation**: a type-keyed validator registry that does not depend on a validation library; the Validus adapter is a separate package.
* **F# optionals**: `option`, `voption`, `?x`, `Nullable`, `string | null` and `Skippable` with the right meaning of an absent argument and of JSON null.
* **JSON schema**: inference from F# types (records, unions, options, collections, tuples, maps, value objects), so that the advertised schema agrees with the binder.
* **Results**: typed payloads with structured content and an output schema, `Result` values as tool errors, helpers for `CallToolResult`.

[Documentation](https://fsprojects.github.io/FSharp.ModelContextProtocol/)

---

## Builds

GitHub Actions |
:---: |
[![GitHub Actions](https://github.com/fsprojects/FSharp.ModelContextProtocol/workflows/Build%20main/badge.svg)](https://github.com/fsprojects/FSharp.ModelContextProtocol/actions?query=branch%3Amain) |

## NuGet

Package | Stable | Prerelease
--- | --- | ---
FSharp.ModelContextProtocol.Core | [![NuGet Badge](https://img.shields.io/nuget/v/FSharp.ModelContextProtocol.Core.svg)](https://www.nuget.org/packages/FSharp.ModelContextProtocol.Core/) | [![NuGet Badge](https://img.shields.io/nuget/vpre/FSharp.ModelContextProtocol.Core.svg)](https://www.nuget.org/packages/FSharp.ModelContextProtocol.Core/)
FSharp.ModelContextProtocol | [![NuGet Badge](https://img.shields.io/nuget/v/FSharp.ModelContextProtocol.svg)](https://www.nuget.org/packages/FSharp.ModelContextProtocol/) | [![NuGet Badge](https://img.shields.io/nuget/vpre/FSharp.ModelContextProtocol.svg)](https://www.nuget.org/packages/FSharp.ModelContextProtocol/)
FSharp.ModelContextProtocol.Validus | [![NuGet Badge](https://img.shields.io/nuget/v/FSharp.ModelContextProtocol.Validus.svg)](https://www.nuget.org/packages/FSharp.ModelContextProtocol.Validus/) | [![NuGet Badge](https://img.shields.io/nuget/vpre/FSharp.ModelContextProtocol.Validus.svg)](https://www.nuget.org/packages/FSharp.ModelContextProtocol.Validus/)

---

### Developing

Make sure the following **requirements** are installed on your system:

- [dotnet SDK](https://www.microsoft.com/net/download/core) 10.0.402 or a later 10.0 SDK (pinned in `global.json`, uses F# 10)

or

- [VSCode Dev Container](https://code.visualstudio.com/docs/remote/containers)

---

### Environment Variables

- `CONFIGURATION` will set the [configuration](https://docs.microsoft.com/en-us/dotnet/core/tools/dotnet-build?tabs=netcore2x#options) of the dotnet commands.  If not set, it will default to Debug, and to Release when the `PublishToNuGet` target runs.
  - `CONFIGURATION=Debug ./build.sh` will result in `-c` additions to commands such as in `dotnet build -c Debug`
- `ENABLE_COVERAGE` Will enable running code coverage metrics with the MSTest runner (`dotnet test --coverage`). Code coverage evaluation is disabled by default to speed up the feedback loop.
  - `ENABLE_COVERAGE=1 ./build.sh` will enable code coverage evaluation

---

### Building

> build.cmd <optional buildtarget> // on windows

> ./build.sh  <optional buildtarget>// on unix

---

### Build Targets

- `Clean` - Cleans artifact and temp directories.
- `DotnetRestore` - Runs [dotnet restore](https://docs.microsoft.com/en-us/dotnet/core/tools/dotnet-restore?tabs=netcore2x) on the [solution file](https://docs.microsoft.com/en-us/visualstudio/extensibility/internals/solution-dot-sln-file?view=vs-2019).
- [`DotnetBuild`](#Building) - Runs [dotnet build](https://docs.microsoft.com/en-us/dotnet/core/tools/dotnet-build?tabs=netcore2x) on the [solution file](https://docs.microsoft.com/en-us/visualstudio/extensibility/internals/solution-dot-sln-file?view=vs-2019).
- `DotnetTest` - Runs [dotnet test](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-test) on each test project with the MSTest runner.
- `GenerateCoverageReport` - Code coverage is run during `DotnetTest` and this generates a report via [ReportGenerator](https://github.com/danielpalme/ReportGenerator).
- `ShowCoverageReport` - Shows the report generated in `GenerateCoverageReport`.
- `WatchTests` - Runs [dotnet watch](https://docs.microsoft.com/en-us/aspnet/core/tutorials/dotnet-watch?view=aspnetcore-3.0) with the test projects. Useful for rapid feedback loops.
- `UpdateChangelog` - Moves the "Unreleased" section of `CHANGELOG.md` to the version that you pass to `Release`.
- `GenerateAssemblyInfo` - Writes the version, the release date, the release channel and the git hash of the latest changelog entry into `src/AssemblyInfo.Build.props`, which `src/Directory.Build.props` imports, so that the SDK generates the assembly attributes of the libraries from it. Run it alone as `./build.sh GenerateAssemblyInfo --single-target`; without `--single-target` FAKE first runs `UpdateChangelog`.
- `DotnetPack` - Runs [dotnet pack](https://docs.microsoft.com/en-us/dotnet/core/tools/dotnet-pack). This includes running [Source Link](https://github.com/dotnet/sourcelink).
- `PublishToNuGet` - Publishes the NuGet packages generated in `DotnetPack` to NuGet via [dotnet nuget push](https://learn.microsoft.com/en-us/dotnet/core/tools/dotnet-nuget-push). It reads the API key from the environment variable `NUGET_TOKEN`, which the workflow takes from its NuGet login step. Runs only from `Github Actions`.
- `PublishToGitHub` - Publishes the NuGet packages of every build of `main` to GitHub Packages with the version `x.y.z-ci-<run id>`. Runs only from `Github Actions`.
- `GitRelease` - Creates a commit message with the [Release Notes](https://fake.build/apidocs/v5/fake-core-releasenotes.html) and a git tag via the version in the `Release Notes`.
- `GitHubRelease` - Publishes a [GitHub Release](https://help.github.com/en/articles/creating-releases) with the Release Notes and any NuGet packages. Runs only from `Github Actions`.
- `FormatCode` - Runs [Fantomas](https://github.com/fsprojects/fantomas) on the solution file.
- `CheckFormatCode` - Runs [Fantomas --check](https://fsprojects.github.io/fantomas/docs/end-users/FormattingCheck.html) on the solution file.
- `BuildDocs` - Generates [Documentation](https://fsprojects.github.io/FSharp.Formatting) from `docsSrc` and the [XML Documentation Comments](https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/xmldoc/) from your libraries in `src`.
- `WatchDocs` - Generates documentation and starts a webserver locally.  It will rebuild and hot reload if it detects any changes made to `docsSrc` files, or libraries in `src`.

---

### Releasing

- Create an [Environment](https://docs.github.com/en/actions/deployment/targeting-different-environments/using-environments-for-deployment#creating-an-environment) on the repository named `nuget`.
- Add a [Trusted Publishing](https://learn.microsoft.com/en-us/nuget/nuget-org/trusted-publishing) policy on nuget.org, so that the repository stores no long-lived API key: [`publish-release.yml`](https://github.com/fsprojects/FSharp.ModelContextProtocol/blob/main/.github/workflows/publish-release.yml) exchanges its OIDC token for an API key that is valid for one hour. The fields of the policy:
  - Policy owner: the nuget.org account or organization that owns the packages. The account that creates the policy must stay an active member of the organization.
  - Repository Owner: `fsprojects`, Repository: `FSharp.ModelContextProtocol`.
  - Workflow File: `publish-release.yml`, the file name only. Renaming the workflow means updating the policy.
  - Environment: `nuget`.
  - Scopes: allow pushing new packages and new package versions, with the glob pattern `FSharp.ModelContextProtocol*`.
- Add the nuget.org user name of the account that creates the policy (the profile name, not the e-mail address) as `NUGET_USER` to the [Environment Secrets](https://docs.github.com/en/actions/deployment/targeting-different-environments/using-environments-for-deployment#environment-secrets) of that environment.
- Optionally restrict the deployment branches and tags of the environment to the tag pattern `releases/*`. The policy cannot restrict the ref, the environment can.
- Write the release notes under the "Unreleased" section of `CHANGELOG.md`, in [KeepAChangelog](https://keepachangelog.com/en/1.1.0/) format.
- On a clean `main` run `./build.sh Release 0.1.0` (`.\build.cmd Release 0.1.0` on Windows). It moves the "Unreleased" notes to the version, regenerates the assembly information, commits, pushes `main` and pushes the tag `releases/0.1.0`. The tag starts the workflow that publishes the packages.

The entry `## [0.1.0-alpha.1]` of `CHANGELOG.md` is a marker, not a release: it sets the version that the CI builds of `main` head to. Nothing is published for it. After a release, add a new marker (`0.2.0-alpha.1`) when `main` aims at the next minor version.

NOTE: Its highly recommend to add a link to the Pull Request next to the release note that it affects. The reason for this is when the `RELEASE` target is run, it will add these new notes into the body of git commit. GitHub will notice the links and will update the Pull Request with what commit referenced it saying ["added a commit that referenced this pull request"](https://github.com/TheAngryByrd/MiniScaffold/pull/179#ref-commit-837ad59). Since the build script automates the commit message, it will say ``release: bump version to `x.y.z` ``. The benefit of this is when users goto a Pull Request, it will be clear when and which version those code changes released. Also when reading the `CHANGELOG`, if someone is curious about how or why those changes were made, they can easily discover the work and discussions.

### Releasing Documentation

- Set Source for "Build and deployment" on [GitHub Pages](https://github.com/fsprojects/FSharp.ModelContextProtocol/settings/pages) to `GitHub Actions`.
- Documentation is auto-deployed via [GitHub Action](https://github.com/fsprojects/FSharp.ModelContextProtocol/blob/main/.github/workflows/fsdocs-gh-pages.yml) to [Your GitHub Page](https://fsprojects.github.io/FSharp.ModelContextProtocol/)

## Transfer to fsprojects

When the repository moves to the `fsprojects` organization, change these places:

- [ ] `GitHubOwner` in `Directory.Build.props`: the package URLs follow it.
- [ ] `gitOwner` in `build/build.fs`: the documentation URL, the release links and the logo URL follow it.
- [ ] The badges and links of this file and of `docsSrc/index.md`.
- [ ] `Authors` in `Directory.Build.props`.
- [ ] The environment `nuget`, its secret `NUGET_USER`, the rulesets and the Pages setting of the new repository.
- [ ] The Trusted Publishing policy on nuget.org: it is bound to the owner and the repository, so create it for the new location.

# Maintainer(s)

- [@xperiandri](https://github.com/xperiandri)
