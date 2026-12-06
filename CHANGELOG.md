# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [Unreleased]

### Added

* `FSharp.ModelContextProtocol.Core`: model binding, validation, JSON schema and result helpers for F# tools of the official MCP C# SDK.
* `McpJsonOptions` in `FSharp.ModelContextProtocol.Core`: the default serializer options of the library (`defaults`, `defaultFSharpOptions`) and the functions that derive other options from them (`create`, `mapFSharpOptions`, `withUnionTagAliases`).
* `FSharp.ModelContextProtocol`: registration of F# tools through dependency injection.
* `FSharp.ModelContextProtocol.Validus`: Validus validators in the validator registry.

## [0.1.0-alpha.1] - 2026-12-06

Not published: this entry sets the version of the CI builds of `main` to 0.1.
The changes of 0.1 are listed under Unreleased.

[Unreleased]: https://github.com/fsprojects/FSharp.ModelContextProtocol/commits/main
