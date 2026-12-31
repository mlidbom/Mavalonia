// What Mermaid calls that isn't of the language JavaScript itself, but of browsers.
const ignore = () => {}
globalThis.console = { log: ignore, info: ignore, debug: ignore, warn: ignore, error: ignore }

// Nothing else happens meanwhile, so there is nothing to wait for.
globalThis.setTimeout = (action) => {
  Promise.resolve().then(action)
  return 0
}
globalThis.clearTimeout = ignore
