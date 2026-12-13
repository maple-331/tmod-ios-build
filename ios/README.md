# iOS 移植验证

当前先验证 .NET iOS 能否从应用沙盒动态加载独立托管程序集，并执行运行时生成的 IL。这个能力是复用 tModLoader 模组装载路径的前置条件。

## 当前原型

- `PluginProbe` 是一个独立的 .NET 8 类库，模拟现有 tModLoader/模组 DLL 的目标框架。它引用另一个 .NET 8 类库作为外部依赖。
- `RuntimeProbe` 是一个 .NET 11 iOS UIKit 应用。启动后，它把插件与依赖 DLL 从应用包复制到 `Documents`，再通过目录级 `AssemblyLoadContext` 加载并调用。
- 插件使用 `System.Reflection.Emit` 生成 IL。测试通过时会显示 `MANAGED_PASS` 和结果 `42`。
- iOS app 还会分别测试 MonoMod 的 `Hook` 与 `ILHook`，结果写入同一个文件。即使 Hook 测试失败，托管加载测试结果仍会单独保留。
- 探针固定使用 MonoMod.RuntimeDetour 25.3.6。正式接入 tModLoader 时，还要用它发行包内的 MonoMod 程序集版本重跑这两项 Hook 测试。
- CI 将普通托管加载作为构建通过条件，同时保留两种 MonoMod Hook 的探测结果供评估。即使探测失败，CI 也会上传原型，便于进一步定位平台限制。
- 应用启动后会自动运行一次，并把结果写到 `Documents/ios-runtime-probe.result`。GitHub Actions 会在可用的 iPhone 模拟器中启动应用并检查这个结果文件。
- 这个小程序不包含 Terraria、tModLoader、Calamity 或 SDL/FNA 文件。

## 本地构建顺序

在装有 Xcode 的 macOS 环境中安装 .NET 11 iOS workload 后，先构建插件，再构建 iOS 模拟器应用。

```sh
dotnet workload install ios
dotnet build ios/PluginProbe/IosProbePlugin.csproj -c Release
dotnet publish ios/RuntimeProbe/IosRuntimeProbe.csproj -c Release -f net11.0-ios -r iossimulator-arm64 -p:EnableCodeSigning=false -p:BuildIpa=false
```

本机 Windows 环境没有 Xcode 和 .NET SDK，无法在此处运行这两条构建验证。GitHub Actions 将负责这个原型的 macOS 构建检查。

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
