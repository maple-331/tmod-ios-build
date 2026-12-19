# tML Pocket iOS port audit

This directory is a snapshot of `IndiiSkies/tML-Pocket-iOS` used as the iOS
port baseline. It is kept separate from the earlier `RuntimeProbe` files.

## What is already present

- `RotatingArtLauncher.iOS.csproj` targeting `net10.0-ios`
- SDL3, FNA3D, FAudio and Theorafile native references
- iOS launcher and touch UI code
- tModLoader workshop and mod management code
- two runtime paths, Terraria AOT and an experimental CoreCLR host

## Current build gates

The upstream `preview-ipa.yml` workflow is not a self-contained public build.
It downloads a private `preview-base.ipa` release asset, builds a CoreCLR
runtime, and expects native artifacts under `.artifacts`. The iOS project also
requires the local Terraria AOT/CoreCLR inputs for a real game build.

Therefore the next implementation task is to make the device build inputs
explicit and produce a reproducible sideload IPA workflow. The old
`RuntimeProbe` should not be used as the product build.
