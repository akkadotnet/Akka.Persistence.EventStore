#### 1.6.0-rc.2 December 29th, 2026 ####
Built against [Akka.NET 1.6.0-rc.2](https://github.com/akkadotnet/akka.net/releases/tag/1.6.0-rc.2) and `Akka.Persistence.Hosting` 1.6.0-rc.2. The format of stored events and snapshots is unchanged.

**Akka.NET changes that affect this plugin**

* **Behavior change:** When the journal or snapshot store is unhealthy, the `WithHealthCheck()` check now reports the status you pass to it, which defaults to `Degraded`. It used to report `Unhealthy` whatever you passed. ASP.NET Core answers `Degraded` with HTTP 200 by default, so pass `HealthStatus.Unhealthy` if a probe must fail when the store is down. [Akka.NET #9355](https://github.com/akkadotnet/akka.net/pull/9355)
* **Behavior change:** When two `WithCustomSerializer` calls bind the same type, the last one now wins, and a `SerializationSetup` added with `AddSetup` is kept. Before a rolling upgrade, check for types bound twice and for setups that were being dropped, because new events and snapshots can be written with a different serializer. Keep the old serializer registered so existing data stays readable. [Akka.NET #9379](https://github.com/akkadotnet/akka.net/pull/9379)
* **Breaking change:** The two-argument `SnapshotMetadata` constructor is gone. Use the one that takes a timestamp. [Akka.NET #9375](https://github.com/akkadotnet/akka.net/pull/9375)

**Known limitation**

* Events and snapshots written with serializers that supply their own manifest strings, including source-generated serializers, still cannot be read back by this plugin. [Track the fix in #93](https://github.com/akkadotnet/Akka.Persistence.EventStore/pull/93).

See the [Akka.NET v1.6 upgrade guide](https://github.com/akkadotnet/akka.net/blob/1.6.0-rc.2/GETTING_STARTED_V1.6.md) and [breaking changes](https://github.com/akkadotnet/akka.net/blob/1.6.0-rc.2/BREAKING_CHANGES_V1.6.md).

#### 1.6.0-rc.1 December 27th, 2026 ####
* Built against [Akka.NET and Akka.Persistence.Hosting 1.6.0-rc.1](https://github.com/akkadotnet/akka.net/releases/tag/1.6.0-rc.1). If you are upgrading from 1.5, move to .NET 10 and review the [Akka.NET 1.6 upgrade guide](https://github.com/akkadotnet/akka.net/blob/1.6.0-rc.1/GETTING_STARTED_V1.6.md). The `journalBuilder` callback in `WithEventStorePersistence` now applies event adapters and health checks, as documented in the beta2 notes below.
* Upgrading from beta3 also brings the 5-second default `Ask` timeout and MessagePack 4.1.1 for Serialization V2. Review the [Akka.NET 1.6 breaking changes](https://github.com/akkadotnet/akka.net/blob/1.6.0-rc.1/BREAKING_CHANGES_V1.6.md).
* Akka.NET now requires explicit serializer bindings for event and snapshot types by default. Set `akka.actor.serialization-settings.allow-unregistered-types = true` to keep the previous JSON fallback.
* The default adapter continues to use the configured object serializer for EventStore metadata and persistence-ID projection records when they have no explicit binding.
* **Known limitation:** Events and snapshots written with serializers that supply their own manifest strings, including source-generated serializers, cannot be read back by this plugin. [Track the fix in #93](https://github.com/akkadotnet/Akka.Persistence.EventStore/pull/93).

#### 1.6.0-beta10 December 17th, 2026 ####
* Built against Akka.NET 1.6.0-beta10. Akka.NET 1.6.0-beta10 changes the default `Ask` timeout from infinite to 5 seconds and moves Serialization V2 to MessagePack 4.1.1. See [Akka.NET v1.6 breaking changes](https://github.com/akkadotnet/akka.net/blob/dev/BREAKING_CHANGES_V1.6.md).
* NuGet sorts 1.6.0-beta10 below 1.6.0-beta2 through 1.6.0-beta9. Reference this version explicitly: an update to "latest" does not offer it.
* Events and snapshots written with serializers that use their own manifest strings, including source-generated serializers, still can't be read back by this plugin (tracked in #93).

#### 1.6.0-beta3 October 7th, 2026 ####
* Built against Akka.NET 1.6.0-beta3.
* Events and snapshots written with serializers that use their own manifest strings, including source-generated serializers, still can't be read back by this plugin (tracked in #93).

#### 1.6.0-beta2 October 6th, 2026 ####
* Built against Akka.NET 1.6.0-beta2 (Akka.NET, Akka.Persistence.Hosting and the test packages)
* Libraries now target net10.0 only. net6.0 is no longer supported; stay on the 1.5.x line for earlier runtimes.
* `WithEventStorePersistence`: the `journalBuilder` callback now runs (event adapters and health checks); it was silently ignored before. Added an optional `configureJournal` parameter to the `EventStoreJournalOptions` overload.

#### 1.5.70 July 6th, 2026 ####
* [Bumped Akka to version 1.5.70](https://github.com/akkadotnet/Akka.Persistence.EventStore/pull/88)
* [Fixed an issue with concurrent writes for persistent subscriptions](https://github.com/akkadotnet/Akka.Persistence.EventStore/pull/83)

#### 1.5.68 May 20th, 2026 ####
* [Bumped Akka to version 1.5.68](https://github.com/akkadotnet/Akka.Persistence.EventStore/pull/79)
* [Fixed a issue with concurrent writes](https://github.com/akkadotnet/Akka.Persistence.EventStore/pull/78)

#### 1.5.59 January 26th, 2025 ####
* [Bumped Akka to version 1.5.59](https://github.com/akkadotnet/akka.net/releases/tag/1.5.59)

#### 1.5.46 August 4th, 2025 ####
* [Bumped Akka to version 1.5.46](https://github.com/akkadotnet/akka.net/releases/tag/1.5.46)
* [Added option to disable revision check](https://github.com/akkadotnet/Akka.Persistence.EventStore/pull/68)

#### 1.5.42 May 22nd, 2025 ####
* [Bumped Akka to version 1.5.42](https://github.com/akkadotnet/akka.net/releases/tag/1.5.42)
* [Use the new Akka.Persistence cancellation token API](https://github.com/akkadotnet/Akka.Persistence.EventStore/pull/64)

#### 1.5.40 April 17, 2025 ####
Bumped Akka to version 1.5.40
Upgrade EventStore to version 23.3.8

#### 1.5.37 January 24, 2025 ####

* [Bump Akka.NET to 1.5.37](https://github.com/akkadotnet/akka.net/releases/tag/1.5.37)
* [Bump Akka.Hosting to 1.5.37](https://github.com/akkadotnet/Akka.Hosting/releases/tag/1.5.37)

#### 1.5.30 October 14, 2024 ####
Upgrade Akka to version 1.5.30
Upgrade EventStore to version 23.3.5
[Added a message adapter for System.Text.Json](https://github.com/akkadotnet/Akka.Persistence.EventStore/pull/54)
[Added support for a writer uuid](https://github.com/akkadotnet/Akka.Persistence.EventStore/pull/55)

#### 1.5.25 June 28 2024 ####
Upgrade Akka to version 1.5.26
[Fix for an issue](https://github.com/akkadotnet/Akka.Persistence.EventStore/pull/45) where tagged query would fail if some matching
events was deleted

#### 1.5.25 June 18 2024 ####
Upgrade Akka to version 1.5.25
Upgrade EventStore to version 23.3.3

#### 1.5.20 May 9 2024 ####
This is a patch release with some minor refactoring and updates to dependencies.

#### 1.5.18 April 8 2024 ####
Upgrade to Akka 1.5.18 dependency
Upgrade to EventStore 23.2.1 dependency

**Breaking Changes**
This is a complete rewrite of the library to use Akka.NET 1.5.18 and EventStore 23.2.1. The library is now net6.0+.
See README for more details.

#### 1.4.0 January 16 2019 ####
Serialization changes to match 1.4 API
Upgrade to Akka 1.4 dependency
Upgrade to EventStore 5 dependency
netstandard2 and netfx452 (from netstandard1.6 and netfx45)

**Breaking Changes**
EventAdapter interface change (see README)

#### 1.3.0 August 14 2017 ####
Initial version