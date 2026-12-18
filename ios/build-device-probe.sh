#!/usr/bin/env bash
set -euo pipefail

cd "$(dirname "${BASH_SOURCE[0]}")"

if [[ "$(uname -s)" != Darwin ]]; then
    echo "Run this script in macOS with Xcode installed." >&2
    exit 1
fi

if ! command -v dotnet >/dev/null || ! dotnet --list-sdks | grep -E '^10\.0\.401 ' >/dev/null; then
    echo "Install .NET SDK 10.0.401 for the Mac host architecture first." >&2
    exit 1
fi

xcodebuild -version
xcrun --sdk iphoneos --show-sdk-path

if [[ "$(dotnet --version)" != 10.0.401 ]]; then
    echo "Select .NET SDK 10.0.401 before building. Other SDK versions may select a different iOS workload." >&2
    exit 1
fi

dotnet workload install ios --version 10.0.401
dotnet build PluginProbe/IosProbePlugin.csproj --configuration Debug
dotnet build RuntimeProbe/IosRuntimeProbe.csproj \
    --configuration Debug --framework net10.0-ios --runtime ios-arm64 \
    -p:EnableCodeSigning=false -p:CodesignRequireProvisioningProfile=false

app_path="$PWD/RuntimeProbe/bin/Debug/net10.0-ios/ios-arm64/IosRuntimeProbe.app"
if [[ ! -f "$app_path/Info.plist" ]]; then
    echo "The expected iPhone app bundle was not produced at $app_path." >&2
    exit 1
fi
app_executable="$(/usr/libexec/PlistBuddy -c 'Print :CFBundleExecutable' "$app_path/Info.plist")"
if [[ ! -f "$app_path/$app_executable" ]]; then
    echo "App executable $app_executable was not found inside $app_path." >&2
    exit 1
fi
architectures="$(xcrun lipo -archs "$app_path/$app_executable")"
if [[ " $architectures " != *" arm64 "* ]]; then
    echo "Expected an arm64 iPhone executable, found: $architectures" >&2
    exit 1
fi

output_dir="$PWD/RuntimeProbe/bin"
ipa_path="$output_dir/IosRuntimeProbe-unsigned.ipa"
staging_dir="$(mktemp -d "$output_dir/device-ipa.XXXXXX")"
trap 'rm -rf -- "$staging_dir"' EXIT
mkdir "$staging_dir/Payload"
ditto "$app_path" "$staging_dir/Payload/IosRuntimeProbe.app"
ditto -c -k --keepParent "$staging_dir/Payload" "$staging_dir/IosRuntimeProbe.ipa"
unzip -tq "$staging_dir/IosRuntimeProbe.ipa"
mv -f "$staging_dir/IosRuntimeProbe.ipa" "$ipa_path"
printf 'IPA: %s\n' "$ipa_path"
