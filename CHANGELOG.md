# Changelog

## Unreleased

### Breaking changes

- `Computed<T>` now throws `ArgumentException` for a dependency that is not a `Signal<T>`/`Computed<T>` (or is
  null). Before, such a dependency was ignored, or subscribed by reflection if it had a `Subscribe` method.
- `useSignal` no longer swallows exceptions raised while requesting a re-render.

### Added

- `SignalComponentBase`: releases `useSignal` subscriptions when the component is disposed.
- `net10.0` target. `net8.0` is still shipped.

### Fixed

- Trim/AOT warnings in `Computed<T>`, `useSignal` and `AddSignalStore<T>` (no more runtime reflection).
- Documentation that described APIs that do not exist, and computed examples that never updated.
