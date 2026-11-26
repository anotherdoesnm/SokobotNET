# Privacy Policy — SokobotNET

**Effective date: 26 November 2026**

SokobotNET is a small Sokoban game bot for [Fluxer](https://fluxer.com). This document
describes what the bot stores, why, and how you can get rid of it. It applies to the
hosted copy as well as to self-hosted copies (see [If you run your own copy](#if-you-run-your-own-copy)).

## Short version

The bot stores **game state and scores**, keyed by the numeric IDs of your Fluxer user
account and of the community the game is played in. It does **not** store message
contents, your display name, your avatar, your email address or your IP address.

## What the bot stores

One SQLite file (`sokobot.db`, mounted at `/data` in the container) with three tables:

| Table | Fields | Why |
|---|---|---|
| `games` | `user_id`, `state`, `updated_at` | The box puzzle is generated randomly, so the current board has to be saved (`!stop`) and restored when you come back. `state` is the level layout and your moves, nothing else. |
| `scores` | `guild_id`, `user_id`, `best_level`, `cleared`, `total_moves`, `updated_at` | Feeds `!top` and `!stats`: furthest level, how many levels you cleared, average moves per level. |
| `prefixes` | `guild_id`, `prefix` | Remembers a community's command prefix (`!prefix`), so the setting survives a restart. |

`user_id` and `guild_id` are the numeric identifiers Fluxer assigns to your account and to
the community. The bot uses them to tell players apart and to scope the leaderboard; it
never looks up or stores your profile data.

The bot also keeps a bounded, in-memory list of recently seen message IDs to avoid
processing the same message twice. It is not written to disk and disappears on restart.

## What the bot does not store

- **Message contents.** A message is read only to check whether it starts with the command
  prefix; the text is not written to the database or to the logs.
- **Display names, avatars, bios** — leaderboards render your mention (`<@id>`), not your name.
- **Email addresses, phone numbers, IP addresses, device data.**
- **Analytics or tracking.** There is no telemetry, no third-party SDK and no advertising.

Runtime logs on the operator's host contain the bot's own diagnostics: the state file
path, per-event errors, and a line for each reaction move (`emoji`, `user_id`, direction).
Those logs are kept for troubleshooting and rotated by the host.

## Why the bot stores it

Only to make the game work: remember a board between sessions, show a community
leaderboard and stats, and respect a community's command prefix. There is no other use,
no profiling and no automated decision-making about you.

## Where it is stored and for how long

The hosted copy runs on a server of the operator, currently in the European Union
(Frankfurt, Germany). The database is a single file on that server, readable only by the
operator and the `bot` user of the container.

- A saved board is overwritten as you play and deleted when you run `!new`.
- A leaderboard row stays until you ask for it to be removed, or the bot is removed from
  the community and its data is cleaned up by the operator.
- A prefix stays until it is reset with `!prefix` (no argument) or the community's data is
  removed.

There is no automatic expiry: the bot does not know when a server is abandoned, so
removal is by request.

## Sharing

The bot sends and edits messages through the Fluxer API, so the platform sees its traffic
like it sees any other bot. Nothing is shared with anyone else: no data brokers, no
advertisers, no analytics services. Data is not sold.

## Your choices

- `!new` — delete the saved board and start over.
- `!prefix` (no arguments) — reset the community's prefix. Requires the permission the
  platform grants for managing the community's settings.
- To have your **leaderboard row** deleted, or all data tied to your user ID, contact the
  operator (below) and say so; the row is removed from `scores` for that community. If you
  want everything gone from every community where you played, say that instead.
- Removing the bot from a community does not by itself delete its rows; ask the operator to
  clean the community up if that is what you want.

Requests are handled manually — this is a hobby bot, not a company — but they are honoured.

## Security

The database lives on a single host, in a container with a mounted `data` directory, and
is not exposed to the internet. The bot holds only the Fluxer token needed to run; no
user credentials are stored. Because the data set is small and pseudonymous (numeric IDs
plus game state), a leak would not reveal message contents or identity details beyond the
IDs.

## Children

The bot is not directed at children and does not knowingly store data from anyone below
the minimum age required by Fluxer's terms. If you believe a child's data is stored,
contact the operator and it will be removed.

## Changes

If the stored data or its purpose changes, this document is updated in the same repository
and the effective date is bumped. The bot's code is public, so the claims above can be
checked against `Storage.cs` and the command implementations.

## Contact

Open an issue at <https://github.com/anotherdoesnm/SokobotNET/issues>, or reach the
operator through the community where the bot is installed. Please include the numeric user
ID (or the community and your account) so the right rows can be found.

## If you run your own copy

The README explains how to run the bot with your own Fluxer token. If you host a copy,
**you are the operator for your users' data**, and this document becomes a template: replace
the contact section and the hosting location, and make sure the database on your host is
backed up and access-controlled. The bot itself does not send your data anywhere except
the Fluxer instance you point it at (`FLUXER_INSTANCE`).
