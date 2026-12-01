# AGENTS.md

This repo follows the **Dune method**: the shortest path that compiles should also be the correct one.
Most rules here are enforced by the compiler, analyzers or tests, so a violation fails `dotnet build` or `dotnet test`
with a message naming the supported path. Read the error, fix the root cause, don't work around it.

## Before you finish

```bash
dotnet build Newsletter.slnx   # lint runs here; warnings are errors
dotnet test Newsletter.slnx    # architecture + behaviour tests
```

## Adding behaviour

Add a **slice**: new files in a new folder, never a branch in a shared file.

```bash
cd src/Newsletter.Features.<Feature>/Slices
dotnet new dune-command -n <Verb><Noun> --feature <Feature> [--result Guid]
dotnet new dune-query   -n <Verb><Noun> --feature <Feature> --result <Type>
```

(First time: `dotnet new install ./templates/dune-command && dotnet new install ./templates/dune-query`.)

Handlers, validators, event consumers and startup tasks are discovered automatically. A Razor page for the slice lives
in the same folder with an explicit route (`@page "/thing/new"`) and calls `ISender`.

Adding a whole feature: a new `src/Newsletter.Features.<Name>` project importing `build/Dune.Feature.props`,
one `IFeatureModule`, and a `ProjectReference` from the Host. The tests pick it up automatically.

## Where things go

| You need | Put it |
|---|---|
| Something another feature should use | `<Feature>/Contracts` (public records only) |
| A database query | a `Specification<T>` in `<Feature>/Storage`, run through `IRepository<T>` (plain LINQ only: it must run on SQLite and Postgres) |
| A new or changed entity | a migration for each provider (commands in README, "Deploy") |
| Settings | an options class in the feature, bound in its module |
| The current time | inject `TimeProvider` |
| An AI call | inject `IAiProvider`; build prompts with `AiRequestBuilder` |
| A new AI vendor | a new `IAiProviderCreator` in `Newsletter.Ai/Providers/<Vendor>` plus a profile in config |
| A new Telegram command | a new `IBotCommand` in `Newsletter.Features.Telegram/Commands` |
| Something the assistant can do | a new `IAssistantTool` in `Newsletter.Features.Assistant/Tools` that calls another feature's Contracts |

## Exceptions

If a rule is wrong for a case, do not suppress it locally (`#pragma`, `[SuppressMessage]` and comments are all banned).
Propose a change to `.editorconfig`, `BannedSymbols*.txt`, or the analyzers in `tools/Newsletter.Analyzers`, with the reason,
as its own change.
