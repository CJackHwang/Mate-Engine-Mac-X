<div align="center">

# Mate Engine for macOS

**把你喜欢的 VRM 角色放在 Mac 桌面上。**

![版本](https://img.shields.io/badge/开发版-1.2.0-7056C8)
![平台](https://img.shields.io/badge/macOS-12%2B-24292F)
![引擎](https://img.shields.io/badge/Unity-6000.4.8f1-455A64)

[下载发布版](https://github.com/CJackHwang/Mate-Engine-Mac-X/releases)　·　[快速开始](#快速开始)　·　[构建](#从源码构建)　·　[反馈问题](https://github.com/CJackHwang/Mate-Engine-Mac-X/issues)

[简体中文](#chinese)　 /　 [English](#english)　 /　 [日本語](#japanese)

<img src="picture1.jpg" width="760" alt="Mate Engine 在 macOS 桌面上的运行效果">

</div>

<a id="chinese"></a>

这是 [Mate Engine](https://github.com/shinyflvre/Mate-Engine) 的非官方社区移植版，基于 [BNDSer 的 macOS 移植](https://github.com/BNDSer/Mate-Engine-Mac) 继续开发。角色可以坐在窗口边缘、跟随鼠标，也能随系统音乐跳舞。

## 1.2.0 预览（待发布）

以下内容对应当前开发分支。下载时请以 [Releases](https://github.com/CJackHwang/Mate-Engine-Mac-X/releases) 中标注的版本为准。

[查看完整更新和社区贡献](CHANGELOG.md)

| 功能 | 使用体验 |
| --- | --- |
| 设置面板 | 13 个分区，舞蹈数量和固定编号各占一行。滚动语言下拉列表时，背景保持原位。 |
| 模型导入 | 使用独立的 macOS 原生文件选择器，异步等待选择结果。模型库按需加载缩略图，分开保存同名模型的预览。 |
| 角色互动 | 修正部分模型的头部跟踪偏差，改善切换舞蹈失败后的恢复。 |
| 动作播放器 | 自定义模组后列出 17 个内置舞蹈和 6 个待机动作。可从开场或待机直接切入所选动作。 |
| 桌面行走 | 在「窗口行为」中开启「桌面行走」，可选「轻快行走与转身」。默认关闭，拖动角色会中止行走和转身。 |
| 模型库 | 加载 `.me` 时优先选择指定的主模型。旧包无法确定主模型时停止加载。更新缩略图时保留最新的模型记录。 |
| Steam 订阅 | 多个订阅同名时跳过自动匹配，避免误取消订阅。 |
| 聊天与语音 | 在设置中展开连接选项，配置 Anthropic 兼容服务和 GPT-SoVITS。语音默认关闭。 |

**仍在验证**　[Mac mini M4 启动崩溃 #5](https://github.com/CJackHwang/Mate-Engine-Mac-X/issues/5) 仍需受影响设备复测。Steam 在线订阅流程尚未完成端到端验证。

## 快速开始

1. 打开 [Releases](https://github.com/CJackHwang/Mate-Engine-Mac-X/releases)，选择已发布的 macOS 应用包。若只有源码，请参阅[构建步骤](#从源码构建)。
2. 解压后将 `MateEngineX.app` 拖入“应用程序”。更新前先退出旧版。
3. 启动应用，选择语言并完成引导。使用 **VRM/ME** 导入有权使用的模型。
4. 右键点击角色或按 **M** 打开设置。首次使用建议先调整角色大小、音量和帧率上限。

<details>
<summary>权限、隐私与常见问题</summary>

- **音乐和氛围光**　自动跳舞需要捕获系统音频，自动氛围光需要读取屏幕颜色。在“系统设置 → 隐私与安全性”中按需授权，修改后重新启动应用。临时签名的版本更新后可能再次提示授权。
- **聊天和语音**　开启后，请求内容会发送到你配置的服务。访问令牌保存在本地配置文件中。请勿公开配置文件或在问题反馈中附上令牌。
- **启动或导入异常**　请在 [Issues](https://github.com/CJackHwang/Mate-Engine-Mac-X/issues) 提供应用版本、macOS 版本、芯片型号、模型格式和复现步骤。附日志前请移除个人路径和凭据。

</details>

## 从源码构建

准备 Unity **6000.4.8f1**、macOS 构建支持和 Xcode 命令行工具。关闭当前项目的 Unity 编辑器，在仓库根目录执行以下命令。

```bash
./Tools/build_macos.sh
```

默认输出为 `Builds/macOS/MateEngineX.app`。使用 `./Tools/launch_test.sh` 测试，确认后运行 `./Tools/install_macos.sh` 安装。

| 环境变量 | 用途 |
| --- | --- |
| `UNITY_BIN` | 指定 Unity 可执行文件 |
| `SIGN_IDENTITY` | 指定签名身份，默认使用临时签名 |
| `PACKAGE_DMG=1` | 创建安装镜像 |
| `NOTARIZE=1` | 使用已配置的 Apple 开发者凭据进行公证 |

## 许可与致谢

[上游公告](https://github.com/shinyflvre/Mate-Engine/blob/25caed4d5f275b5d6f859ebb885927424c793c51/README.md) 说明，官方计划在 X4.2 后停止向 GitHub 发布源码更新，保留公开仓库并欢迎社区继续维护移植版。本项目独立维护，版本号与上游各自独立。

请阅读 [LICENSE.md](LICENSE.md) 中的代码和素材条款。原作素材归 Shiny 等相应权利人所有，默认角色模型归 [Yorshka Shop](https://yorshkasencho.booth.pm/) 所有。请勿随自行发布的构建再分发默认模型。使用社区版不自动获得付费 DLC 权益。

特别感谢 [@saivinay1805](https://github.com/saivinay1805) 分享[下游版本](https://github.com/saivinay1805/Mate-Engine-Mac-X/releases/tag/v2.0.0)及修复思路，帮助改进 macOS 启动、模型导入、窗口跟随和透明背景。

感谢 [shinyflvre](https://github.com/shinyflvre/Mate-Engine) 和 [BNDSer](https://github.com/BNDSer/Mate-Engine-Mac) 的工作。可在 [Steam](https://store.steampowered.com/app/3625270/MateEngine/) 支持原作。

---

<a id="english"></a>
<details>
<summary>English guide</summary>

### What is this?

**Mate Engine** is a free, lightweight desktop-pet app — an open-source alternative to *Desktop Mate* — with custom VRM avatars and modding support. This project is a **native port to macOS**, built with **Unity 6000.4.8f1** and native Objective-C plugins, supporting both Apple Silicon and Intel.

Based on the upstream `Prepare 3.4 Features` branch (after X3.3).

> 🚧 **Status: work in progress** — this port is still actively developed and **will have bugs**. Some features are incomplete, and not all official Windows features are available yet. If something breaks, [open an issue](https://github.com/CJackHwang/Mate-Engine-Mac-X/issues).

#### 📸 Real-Device Test Screenshots

<img src="picture1.jpg" width="640" alt="Real-device test screenshot on macOS">

<img src="picture.2jpg.jpg" width="400" alt="Real-device test screenshot on macOS (portrait)">

#### 📚 Project Lineage

| Role | Repo | Notes |
|---|---|---|
| Official upstream | [shinyflvre/Mate-Engine](https://github.com/shinyflvre/Mate-Engine) | Official Windows version by the original author |
| Secondary upstream | [BNDSer/Mate-Engine-Mac](https://github.com/BNDSer/Mate-Engine-Mac) | Unfinished macOS port: v1 fixed WinAPI for basic macOS use → v2 replaced the LLM backend & added TTS → … → v8 dance-action selection; window-sitting basics; Unity 6000.4.8f1 |
| This project | [CJackHwang/Mate-Engine-Mac-X](https://github.com/CJackHwang/Mate-Engine-Mac-X) | Continues BNDSer's unfinished work and **completes the macOS port**: build scripts, native plugins, ScreenCaptureKit music dancing, ambient light, full i18n and polish |

#### ✨ Porting Feature Support

**Native macOS plugins (clang-built `.bundle`, universal binary)**

| Plugin | Purpose |
|---|---|
| `MacSystem.bundle` | Window management, screen-capture authorization (`CGRequestScreenCaptureAccess`), display queries |
| `MacWindowList.bundle` | Front-to-back window enumeration (powers window-sitting) |
| `MacAudioMonitor.bundle` | ScreenCaptureKit system-audio capture (dance to music) |
| `MacWindowFix.bundle` | macOS-specific window interaction fixes (e.g. focus-flicker) |

**Core features**

| Feature | Status | Notes |
|---|---|---|
| Native macOS | ✅ | Universal binary (arm64 + x86_64), macOS 12.0+ |
| Transparent borderless always-on-top window | ✅ | Via UniWindowController |
| Window sitting | ✅ | Sits on the top/bottom edge of windows (`up` / `down` / `auto` modes); absolute occlusion below the sit-line; runtime depth/height fine-tuning |
| Dance to music | ✅ | ScreenCaptureKit system-audio capture (requires Screen Recording permission); 20 dance clips selectable |
| Ambient light | ✅ | Follows the desktop color scheme in real time (requires Screen Recording permission); on by default, adaptive brightness; falls back to regular manual lighting without permission |
| 13-language i18n | ✅ | EN / zh-Hans / zh-Hant / ja / ko / de / es / fr / pl / ru / tr / uk / kk |
| AI chat | ✅ | LLM backend replaced with the Anthropic API |
| TTS voice | ✅ | GPT-SoVITS; independent volume control, repeat & interrupt playback |
| Crash recovery | ✅ | Dedicated crash-recovery scene + temporary empty scene |
| CJK & Korean font fallback | ✅ | Dynamic font fallback, no more “tofu” boxes |
| VRM file picker | ✅ | Fixed macOS file-picker line-wrapping that misread VRM as DLC |
| Launch-window auto-fit | ✅ | Scales to the main display's visible workspace (minus menu bar / Dock) |
| Smart settings menu | ✅ | Runtime-generated rows, corrected text/control layout |
| Out-of-box defaults | ✅ | Polished picture, soft ambient light, core features enabled by default |

#### 🆚 Differences from the Official (Windows) Version

| Aspect | Official (Windows) | This macOS port |
|---|---|---|
| Platform | Windows 10/11 | macOS 12.0+ (universal binary) |
| Dance to music | Windows audio-loopback capture | ScreenCaptureKit system-audio capture, **requires Screen Recording permission** |
| Sitting target | Window + taskbar | Window top/bottom edges (macOS has no taskbar; `up` / `down` / `auto` modes) |
| Ambient light | None | **New**: follows desktop color scheme (requires Screen Recording permission) |
| LLM backend | Local QWEN 2.5 1.5b | Anthropic API (cloud) |
| TTS voice | None | **New**: GPT-SoVITS TTS |
| System permissions | None | Screen Recording (ambient light + dancing) |
| Code signing | Unsigned (antivirus false positives) | ad-hoc signed by default; Developer ID + notarization recommended for release |
| Steam Workshop | ✅ | ⚠️ Windows-only; not supported / unverified on the macOS port |

#### 🚀 Download & Usage

**Download from Releases**

1. Open the [Releases](https://github.com/CJackHwang/Mate-Engine-Mac-X/releases) page (Releases panel on the right of the repo).
2. Download the latest **app bundle archive** (e.g. `MateEngineX-vX.X.X-macOS.zip`) — **not** the `Source code` archive.
3. Unzip and drag `MateEngineX.app` into `/Applications/` (or anywhere).

> If no release artifacts are available yet, build it yourself — see the **Build & Run** section below.

**First run**

1. **Bypass Gatekeeper** (unsigned/not-notarized app): right-click `MateEngineX.app` → **Open**; or allow it under System Settings → Privacy & Security.
2. Grant **Screen Recording** permission (for ambient light and dancing): System Settings → Privacy & Security → Screen Recording → enable `MateEngineX`.
3. Launch the app. **Right-click the pet** or press **`M`** to open the settings menu.
4. Import your own VRM model from the menu (`.vrm` / `.me` / `.prefab` supported).

#### 🔐 Permissions

**Screen Recording** (System Settings → Privacy & Security → Screen Recording) is used for:

- Ambient light (follows the desktop color scheme)
- Dance to music (system-audio capture)

Without permission the app **degrades gracefully**: it won't auto-dance, and ambient light falls back to regular manual lighting. Everything else works normally.

⚠️ **ad-hoc signing note**: default builds are ad-hoc signed (`codesign -s -`), so macOS treats every rebuild as a *new* app and Screen Recording permission is lost after each update. Reset & re-authorize:

```bash
tccutil reset ScreenCapture com.Shinymoon.MateEngineX
# Relaunch the app → click "Allow" in the prompt → quit fully and relaunch
```

To keep permission across updates, sign with a real certificate (optionally notarize):

```bash
SIGN_IDENTITY="Developer ID Application: Your Name (TEAMID)" NOTARIZE=1 ./Tools/build_macos.sh
```

#### 🛠 Build & Run (macOS)

**Prerequisites**: macOS 12.0+, [Unity 6000.4.8f1](https://unity.com/releases/editor/whats-new/6000.4.8f1), Xcode Command Line Tools (`clang`).

```bash
./Tools/build_macos.sh        # Builds Builds/macOS/MateEngineX.app (native plugins → Unity build → sign → arch check)
./Tools/launch_test.sh        # Launches the app and prints audio-capture diagnostics
./Tools/install_macos.sh      # Installs to /Applications/MateEngineX.app
```

The output is `Builds/macOS/MateEngineX.app` — copy it into `/Applications/` to install.

**Build parameters (environment variables)**

| Variable | Description |
|---|---|
| `UNITY_BIN` | Path to the Unity executable (auto-detects 6000.4.8f1) |
| `SIGN_IDENTITY` | Signing identity (default: ad-hoc `-`) |
| `NOTARIZE=1` | Notarize with Apple (requires `APPLE_ID` / `APPLE_TEAM_ID` / `APPLE_ID_PASSWORD`) |
| `PACKAGE_DMG=1` | Also produce a `.dmg` disk image |

#### ⚖️ License

This project inherits the upstream license: **GNU AGPL v3 & MateProv2** — please read the license terms carefully.

- The default avatar is All Rights Reserved by [Yorshka Shop](https://yorshkasencho.booth.pm/). Do not redistribute this model in your builds.
- Scripts and native-plugin code added by this port are released under the same license.

#### ❤️ Support the Official Project

This is a community port — features and future updates depend on the original author, so please support them:

- **Buy on Steam**: [MateEngine](https://store.steampowered.com/app/3625270/MateEngine/) — any Steam purchase helps development and future updates; it remains free on GitHub forever.
- **Free Hatsune Miku VRM**: [booth.pm](https://booth.pm/en/items/3226395)

#### 🙏 Credits

- [shinyflvre/Mate-Engine](https://github.com/shinyflvre/Mate-Engine) — official upstream, original author
- [BNDSer/Mate-Engine-Mac](https://github.com/BNDSer/Mate-Engine-Mac) — secondary upstream; foundational macOS porting work (v1–v8, window-sitting basics, LLM/TTS swap)
- [maoxig/MateEngine-CustomDancePlayer](https://github.com/maoxig/MateEngine-CustomDancePlayer) — community mod: custom dance player
- Full upstream README (EN/JA/ZH) and the Desktop-Mate feature comparison are in the [official repo](https://github.com/shinyflvre/Mate-Engine)

</details>

<a id="japanese"></a>
<details>
<summary>日本語ガイド</summary>

# 🍎 Mate Engine macOS 版

**非公式ネイティブ macOS 移植版 — カスタム VRM アバター対応のデスクトップペットアプリ。**

|  |  |
|---|---|
| **本リポジトリ** | [`CJackHwang/Mate-Engine-Mac-X`](https://github.com/CJackHwang/Mate-Engine-Mac-X) |
| **公式元リポジトリ**（Windows） | [`shinyflvre/Mate-Engine`](https://github.com/shinyflvre/Mate-Engine) |
| **二次元リポジトリ**（未完成のmacOS） | [`BNDSer/Mate-Engine-Mac`](https://github.com/BNDSer/Mate-Engine-Mac) |
| **対応環境** | macOS 12.0+ · ユニバーサルバイナリ（Apple Silicon + Intel） |
| **エンジン** | Unity 6000.4.8f1 + ネイティブ Objective-C プラグイン |
| **ライセンス** | GNU AGPL v3 & MateProv2 |

> ⚠️ **非公式のお知らせ** — これはコミュニティ製の**非公式**移植です。公式版はWindows向けです。本プロジェクトは、未完成の [`BNDSer/Mate-Engine-Mac`](https://github.com/BNDSer/Mate-Engine-Mac) の作業を引き継いで開発を継続しています。なお、`Marksonthegamer/Mate-Engine-Linux-Port` は別系統の非公式Linux移植であり、このmacOS移植とは無関係です。
>
> 🚧 **開発中** — 本移植は現在も活発に開発中であり、**バグが含まれています**。一部の機能は未完成で、公式Windows版の全機能はまだ利用できません。問題が発生した場合は [Issues](https://github.com/CJackHwang/Mate-Engine-Mac-X/issues) から報告してください。

### 📸 実機テストのスクリーンショット

<img src="picture1.jpg" width="640" alt="macOS 実機テストのスクリーンショット">

<img src="picture.2jpg.jpg" width="400" alt="macOS 実機テストのスクリーンショット（縦）">

### 📚 プロジェクトの系譜

| 役割 | リポジトリ | 説明 |
|---|---|---|
| 公式元リポジトリ | [shinyflvre/Mate-Engine](https://github.com/shinyflvre/Mate-Engine) | 原作者による公式Windows版 |
| 二次元リポジトリ | [BNDSer/Mate-Engine-Mac](https://github.com/BNDSer/Mate-Engine-Mac) | 未完成のmacOS移植：v1でWinAPIを修正してmacOSで基本動作 → v2でLLMバックエンド差し替え＆TTS追加 → … → v8でダンスアクション選択；ウィンドウ座りの基礎；Unity 6000.4.8f1 へ更新 |
| 本プロジェクト | [CJackHwang/Mate-Engine-Mac-X](https://github.com/CJackHwang/Mate-Engine-Mac-X) | BNDSerの未完成作業を引き継ぎ、**macOS移植を完成**：ビルドスクリプト、ネイティブプラグイン、ScreenCaptureKitによる音楽ダンス、アンビエントライト、完全なi18nと仕上げ |

### ✨ 移植機能の対応状況

**ネイティブ macOS プラグイン（clang でビルドした `.bundle`、ユニバーサルバイナリ）**

| プラグイン | 用途 |
|---|---|
| `MacSystem.bundle` | ウィンドウ管理、画面収録の認可（`CGRequestScreenCaptureAccess`）、ディスプレイ情報の取得 |
| `MacWindowList.bundle` | 前面から背面へのウィンドウ列挙（「ウィンドウ座り」の基盤） |
| `MacAudioMonitor.bundle` | ScreenCaptureKit によるシステム音声キャプチャ（音楽に合わせてダンス） |
| `MacWindowFix.bundle` | macOS 専用のウィンドウ操作修正（フォーカス時のちらつきなど） |

**コア機能**

| 機能 | 状態 | 説明 |
|---|---|---|
| ネイティブ macOS | ✅ | ユニバーサルバイナリ（arm64 + x86_64）、macOS 12.0+ |
| 透明・枠なし・常に最前面のウィンドウ | ✅ | UniWindowController を使用 |
| ウィンドウ座り | ✅ | ウィンドウの上/下エッジに座る（`up` / `down` / `auto` の3モード）；座線以下の完全遮蔽；実行時・深さ/高さの微調整 |
| 音楽に合わせてダンス | ✅ | ScreenCaptureKit によるシステム音声キャプチャ（画面収録権限が必要）；ダンスは20クリップから選択可能 |
| アンビエントライト | ✅ | デスクトップの配色にリアルタイム追従（画面収録権限が必要）；デフォルトON・明るさ自動調整；権限がない場合は通常の手動ライトにフォールバック |
| 13言語のローカライズ | ✅ | EN / 簡中 / 繁中 / 日本語 / 韓国語 / 独語 / 西語 / 仏語 / 波語 / 露語 / トルコ語 / ウクライナ語 / カザフ語 |
| AIチャット | ✅ | LLMバックエンドを Anthropic API に差し替え |
| TTS音声 | ✅ | GPT-SoVITS；個別音量、繰り返し/割り込み再生に対応 |
| クラッシュリカバリ | ✅ | 専用のクラッシュリカバリシーン＋一時的な空シーン |
| 日中韓フォントのフォールバック | ✅ | 動的フォントフォールバックで「豆腐」表示を防止 |
| VRMファイル選択 | ✅ | macOSのファイル選択ダイアログの改行によりVRMがDLCと誤判定される問題を修正 |
| 起動ウィンドウの自動サイズ調整 | ✅ | メインディスプレイの可視ワークスペースに合わせて縮小（メニューバー/Dockを除く） |
| スマート設定メニュー | ✅ | 実行時に動的生成する行、修正されたテキスト/コントロール配置 |
| 初期設定の最適化 | ✅ | 美しい画面、柔らかいアンビエントライト、コア機能はデフォルトON |

### 🆚 公式（Windows）版との違い

| 項目 | 公式（Windows） | 本macOS移植 |
|---|---|---|
| 対応環境 | Windows 10/11 | macOS 12.0+（ユニバーサルバイナリ） |
| 音楽ダンス | Windowsオーディオループバック | ScreenCaptureKitによるシステム音声キャプチャ、**画面収録権限が必要** |
| 座る対象 | ウィンドウ＋タスクバー | ウィンドウの上/下エッジ（macOSにタスクバーは無し、`up`/`down`/`auto`モード） |
| アンビエントライト | なし | **新規**：デスクトップ配色に追従（画面収録権限が必要） |
| LLMバックエンド | ローカルQWEN 2.5 1.5b | Anthropic API（クラウド） |
| TTS音声 | なし | **新規**：GPT-SoVITS TTS |
| システム権限 | なし | 画面収録（アンビエントライト＋ダンス） |
| コード署名 | 未署名（誤検知あり） | デフォルトはad-hoc署名；リリース時はDeveloper ID＋公証を推奨 |
| Steam Workshop | ✅ | ⚠️ Windows限定；macOS移植では未対応・未検証 |

### 🚀 ダウンロードと使い方

**Releases からダウンロード**

1. [Releases](https://github.com/CJackHwang/Mate-Engine-Mac-X/releases) ページを開く（リポジトリ右側のReleases）。
2. 最新の**アプリバンドルアーカイブ**（例：`MateEngineX-vX.X.X-macOS.zip`）をダウンロード。`Source code`（ソースコード）は**選ばない**でください。
3. 解凍して `MateEngineX.app` を `/Applications/` にドラッグ＆ドロップ（任意の場所でも可）。

> まだリリース成果物が無い場合は、下記「ビルドと実行」を参考に自分でビルドしてください。

**初回起動**

1. **Gatekeeper の回避**（未署名・未公証アプリ）：`MateEngineX.app` を右クリック → **開く**；または「システム設定 → プライバシーとセキュリティ」で許可。
2. **画面収録**権限を許可（アンビエントライトとダンス用）：システム設定 → プライバシーとセキュリティ → 画面収録 → `MateEngineX` を有効化。
3. アプリを起動。**ペットを右クリック**、または **`M`** キーで設定メニューを開く。
4. メニューから自分のVRMモデルを読み込む（`.vrm` / `.me` / `.prefab` 対応）。

### 🔐 権限について

**画面収録（Screen Recording）**（システム設定 → プライバシーとセキュリティ → 画面収録）は以下に使用します：

- アンビエントライト（デスクトップ配色に追従）
- 音楽に合わせてダンス（システム音声キャプチャ）

権限がない場合は**機能が制限されます**：自動ダンスを行わず、アンビエントライトは通常の手動ライトにフォールバックします。それ以外の機能は正常に動作します。

⚠️ **ad-hoc署名の注意**：デフォルトのビルドはad-hoc署名（`codesign -s -`）のため、macOSは再ビルドのたびに「新しいアプリ」とみなし、画面収録権限が毎回リセットされます。リセットと再許可：

```bash
tccutil reset ScreenCapture com.Shinymoon.MateEngineX
# アプリを再起動 → プロンプトで「許可」→ 完全終了して再起動
```

更新をまたいで権限を維持したい場合は、正式な証明書で署名（任意で公証）してください：

```bash
SIGN_IDENTITY="Developer ID Application: あなたの名前 (TEAMID)" NOTARIZE=1 ./Tools/build_macos.sh
```

### 🛠 ビルドと実行（macOS）

**前提条件**：macOS 12.0+、[Unity 6000.4.8f1](https://unity.com/releases/editor/whats-new/6000.4.8f1)、Xcode Command Line Tools（`clang`）。

```bash
./Tools/build_macos.sh        # Builds/macOS/MateEngineX.app をビルド（ネイティブプラグイン → Unityビルド → 署名 → アーキテクチャ確認）
./Tools/launch_test.sh        # アプリを起動し、音声キャプチャの診断ログを表示
./Tools/install_macos.sh      # /Applications/MateEngineX.app にインストール
```

出力は `Builds/macOS/MateEngineX.app`。`/Applications/` にコピーすればインストール完了です。

**ビルドパラメータ（環境変数）**

| 変数 | 説明 |
|---|---|
| `UNITY_BIN` | Unity実行ファイルのパス（6000.4.8f1を自動検出） |
| `SIGN_IDENTITY` | 署名ID（デフォルト：ad-hoc `-`） |
| `NOTARIZE=1` | Apple公証を実行（`APPLE_ID` / `APPLE_TEAM_ID` / `APPLE_ID_PASSWORD` が必要） |
| `PACKAGE_DMG=1` | `.dmg` ディスクイメージも生成 |

### ⚖️ ライセンス

本プロジェクトは元リポジトリのライセンスを引き継ぎます：**GNU AGPL v3 & MateProv2** — ライセンス条項をよくお読みください。

- デフォルトアバターは [Yorshka Shop](https://yorshkasencho.booth.pm/) が全権利を保有します。このモデルを自作ビルドで再配布しないでください。
- 本移植で追加されたスクリプトとネイティブプラグインのコードは同じライセンスで公開されます。

### ❤️ 公式プロジェクトを支援

これはコミュニティ移植です。機能や今後のアップデートは原作者に依存しているため、ぜひ支援してください：

- **Steamで購入**：[MateEngine](https://store.steampowered.com/app/3625270/MateEngine/) — 購入は開発と今後のアップデートに役立ちます。GitHubでは今後も完全無料です。
- **初音ミク無料VRM**：[booth.pm](https://booth.pm/en/items/3226395)

### 🙏 クレジット

- [shinyflvre/Mate-Engine](https://github.com/shinyflvre/Mate-Engine) — 公式元リポジトリ、原作者
- [BNDSer/Mate-Engine-Mac](https://github.com/BNDSer/Mate-Engine-Mac) — 二次元リポジトリ；macOS移植の基盤作業（v1〜v8、ウィンドウ座りの基礎、LLM/TTSの差し替え）
- [maoxig/MateEngine-CustomDancePlayer](https://github.com/maoxig/MateEngine-CustomDancePlayer) — コミュニティMod：カスタムダンスプレイヤー
- 元リポジトリの完全なREADME（EN/JA/ZH）とDesktop Mateとの機能比較は [公式リポジトリ](https://github.com/shinyflvre/Mate-Engine) にあります

</details>
