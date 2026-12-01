# Newsletter

A small, self-hosted news digest for you and a couple of friends. It pulls RSS/Atom feeds, summarizes each article with an
LLM (NVIDIA's free hosted models by default), publishes a digest on a website, and sends it on Telegram.

It is also an experiment in the **Dune method** for codebases that AI agents work in; see [AGENTS.md](AGENTS.md) and
[How Dune is applied](#how-dune-is-applied).

## Run it

Requirements: .NET SDK 10.

```bash
dotnet tool restore
dotnet run --project src/Newsletter.Host
```

In `Development` the app uses the offline `fake` AI provider and the schedule is off, so it works with no keys.

### 1. Create your login

Open `/access/hash`, which is only open without signing in while no users exist. Hash a password, then add the user:

```bash
cd src/Newsletter.Host
dotnet user-secrets set "Access:Users:0:Name" "fabio"
dotnet user-secrets set "Access:Users:0:PasswordHash" "<hash>"
```

### 2. Use NVIDIA's free models

Create an API key at [build.nvidia.com](https://build.nvidia.com), then:

```bash
dotnet user-secrets set "Ai:Profiles:nvidia:ApiKey" "nvapi-..."
dotnet user-secrets set "Ai:Provider" "nvidia"
```

The default model is `meta/llama-3.3-70b-instruct`; change `Ai:Profiles:nvidia:Model` to any chat model listed there.
`RequestsPerMinute` throttles calls to stay inside the free tier.

### 3. Telegram

Create a bot with [@BotFather](https://t.me/BotFather) and set `Telegram:BotToken`. The bot has three levels:

| Who | How they get there | What they can do |
|---|---|---|
| Anyone | — | `/start`, `/latest`, `/subscribe` |
| Subscriber | sends `/subscribe` | receives every digest; `/sources`, `/status`, `/unsubscribe` |
| Trusted | you tick **Can chat with the assistant** on the **Telegram** page | `/run`, `/new`, and chatting with the assistant |

Trusted chats can just write to the bot. An assistant answers using tools over the app itself: it searches and reads
saved articles, shows the latest digest, previews or follows a new website ("follow theguardian.com" finds the site's
RSS/Atom feed and adds it), removes sources and starts an edition. Reply to a digest message to ask about a story in it.
It remembers the last few exchanges per chat; `/new` starts over. The AI model must support tool calling.

On the website, the digest and its archive are public; everything else needs a login.

### Configuration

Everything lives in `src/Newsletter.Host/appsettings.json`; override it with user-secrets, environment variables
(`Ai__Provider=ollama`), or a git-ignored `appsettings.Local.json`.

| Section | What it controls |
|---|---|
| `Editorial` | Summary language and the time zone used for titles and the schedule |
| `Ai` | Default profile (`Provider`), per-job overrides (`Purposes:Summaries`, `Purposes:Assistant`) and the profiles. A profile can inherit another with `BasedOn` (so the API key is set once) and set `ReasoningEffort` (`none` stops reasoning models from spending the output budget thinking). Reloads live |
| `Sources:Defaults` | Feeds seeded on first run (manage them later on the **Sources** page) |
| `Editions` | Schedule (`Times`, e.g. `09:00` and `19:00`, in the `Editorial:TimeZone`) |
| `Articles`, `Summaries` | Items per feed, words per summary; `Articles:PromotionFilter` skips deals and ads but keeps store sale events (Steam sales, Next Fest) |
| `Digests` | `StoriesPerDigest` (10): an AI editor (`Ai:Purposes:Editor`) picks the most important stories, at most `MaxStoriesPerSource` from one site |
| `Telegram` | Bot token and `MaxConcurrentMessages` (how many messages are answered at once) |
| `Assistant` | Conversation memory (`HistoryTurns`, `HistoryHours`), tool rounds per question and reply length |

## Deploy (Docker / Render)

The app stores everything, including the cookie-signing keys, in its database. `Database:Provider` picks it:
`Sqlite` (default; local runs and tests) or `Postgres` (production, e.g. Supabase). Each provider has its own migrations
(`src/Newsletter.Persistence.Sqlite`, `src/Newsletter.Persistence.Postgres`), applied automatically at startup.

The image runs the app as a non-root user and listens on `$PORT` (default 8080). With SQLite, mount a volume at `/data`:

```bash
docker build -t newsletter .
docker run -p 8080:8080 -v newsletter-data:/data \
  -e Ai__Profiles__nvidia__ApiKey=nvapi-... -e Telegram__BotToken=... newsletter
```

**Supabase:** in the Supabase dashboard open **Connect → Session pooler** (IPv4, works from Render) and turn the URI
into a connection string:

```
Host=aws-0-<region>.pooler.supabase.com;Port=5432;Database=postgres;Username=postgres.<project>;Password=<password>;SSL Mode=Require;Maximum Pool Size=10
```

**Render:** push the repo to GitHub, then in Render choose **New → Blueprint** and pick the repo. `render.yaml` defines
a Docker web service on Postgres with a `/health` check and no disk. Fill in the secret env vars it asks for
(`ConnectionStrings__Newsletter` is the string above). To create your login: deploy once, open `/access/hash`, then
set `Access__Users__0__Name` and `Access__Users__0__PasswordHash` and redeploy.

Use a paid instance: free Render web services sleep after 15 minutes without web traffic, which stops the edition
schedule and the Telegram bot.

To add a migration after changing an entity, run it once per provider:

```bash
dotnet ef migrations add <Name> --project src/Newsletter.Persistence.Sqlite --startup-project src/Newsletter.Host -- --Database:Provider=Sqlite
dotnet ef migrations add <Name> --project src/Newsletter.Persistence.Postgres --startup-project src/Newsletter.Host -- --Database:Provider=Postgres --ConnectionStrings:Newsletter=Host=localhost
```

## Switching AI providers

Providers are strategies behind `IAiProvider`. Any OpenAI-compatible API (NVIDIA, OpenAI, Ollama, OpenRouter, Groq, …)
is just a profile:

```json
"Ai": {
  "Provider": "ollama",
  "Profiles": {
    "ollama": { "Kind": "OpenAiCompatible", "Endpoint": "http://localhost:11434/v1", "Model": "llama3.2" }
  }
}
```

A profile can name a `FallbackTo` profile, used when it fails (rate limits, outages, a retired model). The defaults run
on NVIDIA and fall back to Groq (`openai/gpt-oss-20b` for summaries, `openai/gpt-oss-120b` for the assistant); set
`Ai:Profiles:groq:ApiKey` to enable it.

A provider with a different API gets its own `IAiProviderCreator` + `IAiProvider` in `src/Newsletter.Ai/Providers/<Vendor>`
and a new `Kind`. Nothing else changes.

## Layout

```
src/
  Newsletter.Kernel          Results, CQRS + decorators, events, repository/specification, modules
  Newsletter.Ai              IAiProvider strategy, selector, factory, throttling decorator
  Newsletter.Persistence*    EF Core (SQLite or Postgres), generic repository, per-provider migrations
  Newsletter.Features.*      Access, Sources, Articles, Summaries, Digests, Editions, Assistant, Telegram
  Newsletter.Host            Composition root, layout, configuration
tools/Newsletter.Analyzers   The Dune lint rules (Roslyn analyzers)
templates/                   dotnet new scaffolds for command and query slices
tests/                       Analyzer, architecture and behaviour tests
```

Each feature owns its folder end to end: domain, storage configuration, specifications, slices and pages. A slice folder
holds one use case: `CreateSourceCommand`, `CreateSourceValidator`, `CreateSourceHandler`, and its page.

## How Dune is applied

Layers of enforcement, strongest first:

1. **Structure:** one project per feature, `internal` by default, so the compiler refuses access to another feature's
   internals. Only the `Newsletter.Persistence*` projects may touch `DbContext` or `EF.Functions`.
2. **Lint, which fails the build** (`tools/Newsletter.Analyzers`, `BannedSymbols*.txt`, `.editorconfig`):
   - `DUNE001`: no comments
   - `DUNE002`/`DUNE003`: no local suppressions
   - `DUNE004`/`DUNE005`: one type per file, and the file is named after it
   - `DUNE006`: features only use other features' `Contracts`
   - `DUNE007`: no `async void`
   - `DUNE008`: feature types are internal unless they are public surface
   - `DUNE009`: handlers return `Result` and never throw
   - Banned APIs: `DateTime.Now`, `new HttpClient()`, `.Result`, `Thread.Sleep`, `Guid.NewGuid`, `Console.WriteLine`, …
3. **Tests:** ArchUnitNET dependency rules and convention tests (handlers sealed and internal, one handler per request,
   requests as records, no `Utils`/`Shared` namespaces, encapsulated entities, contracts immutable).
4. **Scaffolds:** `dotnet new dune-command|dune-query` makes the lazy path the house path.
5. **Prose:** [AGENTS.md](AGENTS.md), kept short on purpose.

Patterns in use: vertical slices + CQRS, Mediator (`ISender`), Decorator (logging → validation → unit of work, and AI
throttling), Strategy + Factory (AI providers), Repository + Specification, Unit of Work, Builder (prompts, digests),
Adapter (RSS, HTML, Telegram), Null Object (disabled Telegram gateway), Command (bot commands, assistant tools), Observer (integration
events), Result instead of exceptions, Options pattern.
