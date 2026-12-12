# Releasing: tell the consumers when the shared feed serves the version

How a version of the package Mavalonia is published is in [dev_docs/releasing.md](../../dev_docs/releasing.md).

The publish workflow puts the package on the shared Lidbom Solutions feed first, and on nuget.org later. The consumers
on this machine, such as Cloyt, restore Mavalonia from the shared feed, so a version is theirs as soon as the shared feed
serves it: when `https://nuget.deskmancer.com/flatcontainer/mavalonia/index.json` lists it. Tell whoever waits for the
version then, even when they asked to hear when it's on NuGet; don't wait for nuget.org.
