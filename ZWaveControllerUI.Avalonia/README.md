<!--
SPDX-License-Identifier: BSD-3-Clause
SPDX-FileCopyrightText: Z-Wave Alliance <https://z-wavealliance.org>
-->
# Z-Wave PC Controller for GNU/Linux and macOS

A native GNU/Linux and macOS front end of the PC Controller, without Wine or Mono. It is built with
[Avalonia](https://avaloniaui.net/) on .NET 10.

The view models are compiled directly from `../ZWaveControllerUI/Models`, so they stay identical to the
WPF build. The controller logic comes from `../ZWaveController` and `z-wave-tools-core` through their
`*_netcore` projects. Only the views, converters and controls are specific to this project.

## Build and run

Building needs the .NET 10 SDK. A user-local install needs no root:

```sh
curl -sSL https://dot.net/v1/dotnet-install.sh | bash -s -- --channel 10.0
```

Then build:

```sh
./build-linux.sh              # self-contained build in bin/publish/linux-x64
./build-linux.sh --install    # and install to ~/.local/opt, with an application menu entry
bin/publish/linux-x64/ZWaveControllerUI
```

The build is self-contained. It includes the .NET runtime, and every package version is pinned in
`ZWaveControllerUI.Avalonia.csproj`, so running it does not depend on what is installed on the system.
The script fetches the `z-wave-tools-core` submodules if they are missing.

On macOS, use this instead. It builds for the architecture of the machine; `RID=osx-x64` or
`RID=osx-arm64` selects another one:

```sh
./build-macos.sh              # self-contained build in bin/publish/osx-arm64 (or osx-x64)
bin/publish/osx-arm64/ZWaveControllerUI
```

The macOS build needs a `z-wave-tools-core` with the universal `libs2crypto64.dylib`, which is
z-wave-blobs `bb23403` or later.

## Serial ports

On GNU/Linux, controllers show up as `/dev/ttyACM*` (or `/dev/ttyUSB*`) in Settings. If opening one fails with a
permission error, add yourself to the group that owns the port, then log out and back in:

```sh
sudo usermod -aG dialout "$USER"
```

On macOS they show up as `/dev/cu.usb*` and `/dev/tty.usb*`; use the `cu` one. No group is needed.

The native S2 crypto (`libs2crypto64`) and Z/IP transport (`libziptrans64`) libraries ship with the
build. The macOS `libziptrans64.dylib` is x86_64 only, so the `osx-arm64` build has no Z/IP support.

## Differences from the Windows build

- Scanning a DSK QR code with a webcam is not available, because that uses a Windows-only capture
  library. A QR code typed by a barcode scanner, or pasted, is read instead.
- The log view copies the selected lines with Ctrl+C.
- Settings of the UI are kept in `~/.config/Silicon Labs/Z-Wave PC Controller 5/ui-settings.json`
  (`~/Library/Application Support/Silicon Labs/...` on macOS), next to the controller configuration. The crash log is `Controller_curr.log` in the temp folder.
