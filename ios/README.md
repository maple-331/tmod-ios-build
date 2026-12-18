# iOS 移植验证

当前先验证 .NET iOS 能否从应用沙盒动态加载独立托管程序集，并执行运行时生成的 IL。这个能力是复用 tModLoader 模组装载路径的前置条件。

## 当前原型

- `PluginProbe` 是一个独立的 .NET 8 类库，模拟现有 tModLoader/模组 DLL 的目标框架。它引用另一个 .NET 8 类库作为外部依赖。
- `RuntimeProbe` 是一个 .NET 10 iOS UIKit 应用。启动后，它把插件与依赖 DLL 从应用包复制到 `Documents`，再通过目录级 `AssemblyLoadContext` 加载并调用。
- 探针使用 UIKit Scene 生命周期。窗口在 `SceneDelegate.WillConnect` 中创建，Scene 连接阶段写入 `Documents/ios-runtime-probe.stage`。使用 Xcode 27 / iOS 27 SDK 构建时必须包含 `UIApplicationSceneManifest` 和 Scene delegate。
- 探针最低部署版本设为 iOS 26.0，以兼容 CI 中 iOS 26.4.1 的模拟器运行时。
- 探针使用 `<TrimMode>copy</TrimMode>` 保留反射和动态加载所需代码。iOS SDK 不支持通过 `<PublishTrimmed>false</PublishTrimmed>` 关闭裁剪。CI 使用 Debug 模式构建模拟器探针，避免 Release 链接工作干扰运行时能力验证，并保留 .NET iOS 的默认模拟器代码签名。之前关闭签名后，SpringBoard 报告 `codesigning invalid-page(2)` 并在 app 托管代码启动前终止进程。CI 现在会在启动模拟器前验证 app 签名。
- 插件使用 `System.Reflection.Emit` 生成 IL。测试通过时会显示 `MANAGED_PASS` 和结果 `42`。
- iOS app 还会分别测试 MonoMod 的 `Hook` 与 `ILHook`，结果写入同一个文件。即使 Hook 测试失败，托管加载测试结果仍会单独保留。
- 探针固定使用 MonoMod.RuntimeDetour 25.3.6。正式接入 tModLoader 时，还要用它发行包内的 MonoMod 程序集版本重跑这两项 Hook 测试。
- CI 将普通托管加载作为构建通过条件，同时保留两种 MonoMod Hook 的探测结果供评估。即使探测失败，CI 也会上传原型，便于进一步定位平台限制。
- 应用启动后会自动在后台运行一次。生命周期阶段写到 `Documents/ios-runtime-probe.stage`，托管加载和 Hook 结果写到 `Documents/ios-runtime-probe.result`。这样即使探针卡住或 MonoMod 触发原生崩溃，也能定位最后完成的阶段。GitHub Actions 最多等待两分钟，并在探针未完成时收集模拟器系统日志。
- 若 app 启动后没有结果文件，CI 会输出 Documents 路径和目录内容，并收集 app 进程日志与近期崩溃报告，以区分生命周期回调、沙盒写入和后台探针故障。
- 找到 iOS 崩溃报告时，CI 会逐行解析 `.ips` JSON 并输出异常、终止原因和故障线程信息，同时上传原始报告作为 `ios-simulator-crash-reports` artifact。
- 这个小程序不包含 Terraria、tModLoader、Calamity 或 SDL/FNA 文件。

## 本地构建顺序

CI 使用 Apple silicon 的 macOS 26 runner、Xcode 26.6、.NET SDK 10.0.401 和 iOS workload set 10.0.401。该 .NET iOS workload 要求 Xcode 26.6。工作流通过 `xcodebuild -downloadPlatform iOS` 让 Xcode 按 runner 架构选择并安装可用的 iOS 模拟器运行时，然后检查运行时列表并以 `iossimulator-arm64` 构建、运行探针。若 GitHub 的 Apple silicon runner 暂时没有容量，任务可能排队。若在本地 macOS 上构建，请安装对应的 Xcode 与 .NET iOS workload，再按下列顺序构建插件和模拟器应用。

```sh
dotnet workload install ios --version 10.0.401
dotnet build ios/PluginProbe/IosProbePlugin.csproj -c Debug
dotnet build ios/RuntimeProbe/IosRuntimeProbe.csproj -c Debug -f net10.0-ios -r iossimulator-arm64 -p:TrimMode=copy
codesign --verify --deep --strict --verbose=2 ios/RuntimeProbe/bin/Debug/net10.0-ios/iossimulator-arm64/IosRuntimeProbe.app
```

本机 Windows 环境没有 Xcode 和 .NET SDK，无法在此处运行这两条构建验证。GitHub Actions 将负责这个原型的 macOS 构建检查。

## 在 macOS 上打包真机探针

安装 .NET SDK 10.0.401。Intel 主机选 macOS x64 SDK，Apple Silicon 主机选 macOS Arm64 SDK。将项目的 `ios` 目录复制到 macOS 本地可写目录。在包含 `ios` 的目录运行下面的命令。

```sh
bash ios/build-device-probe.sh
```

脚本用 iPhoneOS SDK 构建 `ios-arm64` 探针，产物在 `ios/RuntimeProbe/bin/IosRuntimeProbe-unsigned.ipa`。签名并装到 iPhone 后，打开探针查看托管 DLL 和 MonoMod 测试结果。

## 版本候选


- Calamity 当前版本候选为 2.2.4，Terraria 1.4.4.9。
- tModLoader 当前稳定版候选为 2026.10.3.1，属于 1.4.4 stable 分支。当前 preview 版本也仍属于 1.4.4 preview 分支，因此先用最新稳定版。
- 灾厄 Wiki 的“Latest Supported Versions”列出 tModLoader 2026.4.3.0 和 Terraria 1.4.4.9。该 Wiki 目前由玩家维护，因此把兼容矩阵作为参考，真实模组加载阶段会先测试最新稳定版 2026.10.3.1，若无法加载再测试 2026.4.3.0，并以实际启动、建世界、存档验证结果决定最终锁定版本。

## 主要风险与后续门槛

1. 先在模拟器及 iPhone 上确认托管 DLL 沙盒加载、反射与运行时生成 IL 均通过。
2. 当前 Android 启动路径通过 JNI 加载 hostfxr 并启动独立游戏进程，不能直接复用到 iOS。iOS 版将由 .NET iOS 应用自身承载运行时，在进程内加载 tModLoader 程序集并调用其启动入口。
3. 接入 SDL iOS 窗口/触控以及 FNA、FAudio、FNA3D 的 iOS 原生构建。SDL/FNA 现有 Android `.so` 和 GL4ES 配置不作为 iOS 产物使用，需按目标 FNA 所需的 SDL ABI 构建 iOS 原生库并链接到 iOS app。
4. 接入游戏文件与 tModLoader 启动流程，再用 Calamity 2.2.4 验证启动、建世界、存档和性能。
5. 只在上述验证通过后，才开始制作完整 IPA 构建流程。

游戏主循环和模组程序集可能落入 iOS CoreCLR 解释器路径，性能会是首要验证项。原型通过只代表托管加载机制可行，不代表大型模组游戏已经可玩。

当前工作流只构建并运行模拟器原型，不会产出供 iPhone 安装的 IPA。

游戏与模组二进制不会放入公开 CI 产物。后续集成时应在本地或私有构建环境中提供所需文件。

FNA 项目提供 iOS/tvOS 的 .NET 构建说明，平台层依赖 SDL。下一阶段会据实际使用的 FNA/SDL 版本决定采用 SDL2 还是 SDL3，并将游戏存档放在 iOS 沙盒的持久化目录。
