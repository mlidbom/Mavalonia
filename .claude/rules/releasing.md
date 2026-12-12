# Releasing: tell the consumers when the shared feed serves the version

How a version of the package Mavalonia is published is in [dev_docs/releasing.md](../../dev_docs/releasing.md).

The publish workflow puts the package on the shared Lidbom Solutions feed alone, not on nuget.org. A version is the
consumers' as soon as the shared feed serves it: when `https://nuget.deskmancer.com/flatcontainer/mavalonia/index.json`
lists it. Tell whoever waits for the version then.
