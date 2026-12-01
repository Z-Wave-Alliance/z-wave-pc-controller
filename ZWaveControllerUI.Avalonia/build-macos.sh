#!/usr/bin/env bash
# SPDX-License-Identifier: BSD-3-Clause
# SPDX-FileCopyrightText: Z-Wave Alliance <https://z-wavealliance.org>
#
# Builds the native macOS Z-Wave PC Controller as a self-contained folder: the .NET runtime and all
# libraries are pinned and copied in, so the result does not depend on what is installed on the system.
#
#   ./build-macos.sh             build into bin/publish/osx-arm64 (or osx-x64 on an Intel Mac)
#
# RID=osx-x64 ./build-macos.sh builds for another architecture.
set -euo pipefail

here="$(cd "$(dirname "$0")" && pwd)"
repo="$(dirname "$here")"
if [ "$(uname -m)" = "x86_64" ]; then host_rid=osx-x64; else host_rid=osx-arm64; fi
rid="${RID:-$host_rid}"
out="$here/bin/publish/$rid"

dotnet="$(command -v dotnet || true)"
if [ -z "$dotnet" ] && [ -x "$HOME/.dotnet/dotnet" ]; then
    dotnet="$HOME/.dotnet/dotnet"
    export DOTNET_ROOT="$HOME/.dotnet"
fi
if [ -z "$dotnet" ]; then
    echo "The .NET 10 SDK is needed to build. Install it for your user, without root, with:" >&2
    echo "  curl -sSL https://dot.net/v1/dotnet-install.sh | bash -s -- --channel 10.0" >&2
    exit 1
fi
export DOTNET_CLI_TELEMETRY_OPTOUT=1 DOTNET_NOLOGO=1

if [ ! -f "$repo/z-wave-tools-core/ZWave/ZWave_netcore.csproj" ]; then
    git -C "$repo" submodule update --init --recursive
fi

"$dotnet" publish "$here/ZWaveControllerUI.Avalonia.csproj" -c Release -r "$rid" --self-contained true \
    -p:DebugType=None -p:DebugSymbols=false -o "$out"
echo "Built: $out/ZWaveControllerUI"
