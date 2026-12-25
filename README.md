<div align="center">

# Mate Engine for macOS

**A VRM companion for your Mac desktop**

[![Release](https://img.shields.io/github/v/release/CJackHwang/Mate-Engine-Mac-X?label=Download&color=6959CD)](https://github.com/CJackHwang/Mate-Engine-Mac-X/releases/latest)
![macOS](https://img.shields.io/badge/macOS-12%2B-24292F)
![Universal](https://img.shields.io/badge/Universal-Apple%20Silicon%20%2B%20Intel-38596B)

[**Download DMG**](https://github.com/CJackHwang/Mate-Engine-Mac-X/releases/latest/download/MateEngineX.dmg)　·　[Releases](https://github.com/CJackHwang/Mate-Engine-Mac-X/releases)　·　[Issues](https://github.com/CJackHwang/Mate-Engine-Mac-X/issues)

<img src="picture1.jpg" width="760" alt="Mate Engine on macOS">

</div>

<details open>
<summary><strong>English</strong></summary>

An unofficial community port of [Mate Engine](https://github.com/shinyflvre/Mate-Engine), built on [BNDSer’s macOS port](https://github.com/BNDSer/Mate-Engine-Mac). Bring your own VRM character, sit them on a window or let them dance to your music.

### How this port differs from the public Windows source

| Feature | Windows source | This Mac port |
| --- | --- | --- |
| Desktop | Application windows and taskbar | Sits on the top or bottom edge of Mac windows. Adjust height and depth or let the app choose the edge. |
| Music | Windows audio loopback | ScreenCaptureKit captures system audio for dance detection. |
| Lighting | Manual controls | Optional ambient lighting follows desktop colors. Manual controls work without screen access. |
| Chat and voice | Local Qwen | Configure an Anthropic-compatible chat endpoint and optional GPT-SoVITS speech. |
| Settings and import | Original menu and Windows file dialog | 13 settings sections, native Mac file picker and on-demand model previews. |
| Steam Workshop | Windows integration | Online subscriptions remain unverified. Use local VRM or ME files. |

### Get started

1. Quit the old version. Open [MateEngineX.dmg](https://github.com/CJackHwang/Mate-Engine-Mac-X/releases/latest/download/MateEngineX.dmg) and drag the app to **Applications**. The build is ad hoc signed and has no Apple notarization.
2. Choose a language, then use **VRM/ME** to import a model you have permission to use.
3. Right-click the character or press **M** for settings. Enable desktop walking under window behavior. The player lists 17 dances and 6 idle clips after custom mods.


### Permissions and privacy

For music detection and automatic lighting, grant the requested audio and screen access in **System Settings → Privacy & Security**, then restart the app. Updates may prompt again.

Chat and speech send requests to the services you configure. Tokens are stored locally. Remove credentials and private paths before sharing logs in [Issues](https://github.com/CJackHwang/Mate-Engine-Mac-X/issues). Include your Mac chip, macOS and app versions, model format and steps to reproduce.

### Build from source

Install Unity **6000.4.8f1** with Mac Build Support and Xcode Command Line Tools. Close the project in Unity and run from the repository root.

```bash
./Tools/build_macos.sh
./Tools/launch_test.sh
```

- Output · `Builds/macOS/MateEngineX.app`
- Install after testing · `./Tools/install_macos.sh`
- DMG · `PACKAGE_DMG=1 ./Tools/build_macos.sh`

### License and credits

See [LICENSE.md](LICENSE.md) for code and asset terms. The default model belongs to [Yorshka Shop](https://yorshkasencho.booth.pm/). Do not redistribute it in your builds. This port grants no paid DLC rights.

Thanks to [shinyflvre](https://github.com/shinyflvre/Mate-Engine), [BNDSer](https://github.com/BNDSer/Mate-Engine-Mac) and [@saivinay1805](https://github.com/saivinay1805/Mate-Engine-Mac-X/releases/tag/v2.0.0) for the original project, Mac port and community fixes. [Support the original on Steam](https://store.steampowered.com/app/3625270/MateEngine/).

</details>

<details>
<summary><strong>简体中文</strong></summary>

这是 [Mate Engine](https://github.com/shinyflvre/Mate-Engine) 的非官方社区移植版，基于 [BNDSer 的 macOS 移植](https://github.com/BNDSer/Mate-Engine-Mac) 继续开发。导入自己的 VRM 角色，让它坐在窗口边缘，或随音乐起舞。

### 与官方 Windows 开源版的区别

| 功能 | Windows 开源版 | 本 Mac 移植版 |
| --- | --- | --- |
| 桌面交互 | 可坐在窗口和任务栏上 | 可坐在 Mac 窗口上缘或下缘，支持自动选边及高度、深度微调。 |
| 音乐 | Windows 音频回环 | 通过 ScreenCaptureKit 捕获系统音频，触发舞蹈。 |
| 灯光 | 手动调节 | 可根据桌面颜色自动调光。未授权屏幕访问时仍可手动调节。 |
| 聊天与语音 | 本地 Qwen | 可配置兼容 Anthropic 的聊天接口和可选的 GPT-SoVITS 语音。 |
| 设置与导入 | 原版菜单和 Windows 文件对话框 | 13 个设置分区、Mac 原生文件选择器和按需加载的模型预览。 |
| Steam 创意工坊 | Windows 集成 | 在线订阅尚未验证，建议使用本地 VRM 或 ME 文件。 |

### 快速开始

1. 退出旧版，打开 [MateEngineX.dmg](https://github.com/CJackHwang/Mate-Engine-Mac-X/releases/latest/download/MateEngineX.dmg)，将应用拖入「应用程序」。此构建使用临时签名，未经 Apple 公证。
2. 选择语言，通过 **VRM/ME** 导入有权使用的模型。
3. 右键点击角色或按 **M** 打开设置。在「窗口行为」中开启桌面行走。播放器在自定义模组后列出 17 个舞蹈和 6 个待机动作。


### 权限与隐私

音乐检测和自动调光需要相应的音频和屏幕访问权限。请在「系统设置 → 隐私与安全性」按需授权并重启应用。更新后可能再次提示。

聊天和语音请求会发送到你配置的服务。令牌保存在本地。向 [Issues](https://github.com/CJackHwang/Mate-Engine-Mac-X/issues) 提交日志前请移除凭据和个人路径，并注明芯片、系统与应用版本、模型格式和复现步骤。

### 从源码构建

安装 Unity **6000.4.8f1**、Mac 构建支持和 Xcode 命令行工具。在 Unity 中关闭项目，从仓库根目录运行以下命令。

```bash
./Tools/build_macos.sh
./Tools/launch_test.sh
```

- 默认输出 · `Builds/macOS/MateEngineX.app`
- 测试后安装 · `./Tools/install_macos.sh`
- DMG · `PACKAGE_DMG=1 ./Tools/build_macos.sh`

### 许可与致谢

代码和素材条款见 [LICENSE.md](LICENSE.md)。默认模型归 [Yorshka Shop](https://yorshkasencho.booth.pm/) 所有，请勿随自行发布的构建再分发。此移植版不授予付费 DLC 权益。

感谢 [shinyflvre](https://github.com/shinyflvre/Mate-Engine) 的原作、[BNDSer](https://github.com/BNDSer/Mate-Engine-Mac) 的 Mac 移植和 [@saivinay1805](https://github.com/saivinay1805/Mate-Engine-Mac-X/releases/tag/v2.0.0) 分享的社区修复。[在 Steam 支持原作](https://store.steampowered.com/app/3625270/MateEngine/)。

</details>

<details>
<summary><strong>日本語</strong></summary>

[Mate Engine](https://github.com/shinyflvre/Mate-Engine) の非公式コミュニティ版です。[BNDSer の macOS 移植版](https://github.com/BNDSer/Mate-Engine-Mac) をベースにしています。お気に入りの VRM キャラクターを読み込み、ウィンドウの端に座らせたり、音楽に合わせて踊らせたりできます。

### 公式 Windows 公開ソース版との違い

| 機能 | Windows 公開ソース版 | この Mac 版 |
| --- | --- | --- |
| デスクトップ | ウィンドウとタスクバーに着席 | Mac のウィンドウの上下端に着席。端の自動選択と高さ・奥行きの調整に対応。 |
| 音楽 | Windows のループバック録音 | ScreenCaptureKit でシステム音声を取得し、ダンスを開始。 |
| 照明 | 手動調整 | デスクトップの色に合わせて自動調光。画面へのアクセスを許可しなくても手動調整が可能。 |
| チャットと音声 | ローカル Qwen | Anthropic 互換のチャット接続先と、任意の GPT-SoVITS 音声を設定可能。 |
| 設定と読み込み | 従来のメニューと Windows のファイル選択 | 13 区分の設定画面、Mac 標準のファイル選択、必要時に読み込むモデルプレビュー。 |
| Steam ワークショップ | Windows 版に統合 | オンライン購読は未検証です。ローカルの VRM または ME ファイルをご利用ください。 |

### 使い方

1. 旧版を終了し、[MateEngineX.dmg](https://github.com/CJackHwang/Mate-Engine-Mac-X/releases/latest/download/MateEngineX.dmg) を開いて「アプリケーション」にドラッグします。アドホック署名済みで、Apple の公証は受けていません。
2. 言語を選び、**VRM/ME** から利用権のあるモデルを読み込みます。
3. キャラクターを右クリックするか **M** キーで設定を開き、ウィンドウの動作設定からデスクトップ歩行を有効にできます。プレイヤーではカスタム Mod の後にダンス 17 種と待機モーション 6 種が並びます。


### 権限とプライバシー

音楽検出と自動調光には音声や画面へのアクセスが必要です。「システム設定 → プライバシーとセキュリティ」で必要な権限を許可し、アプリを再起動してください。更新後に再度確認される場合があります。

チャットと音声のリクエストは設定したサービスに送信され、トークンはローカルに保存されます。[Issues](https://github.com/CJackHwang/Mate-Engine-Mac-X/issues) にログを添付する前に認証情報と個人用パスを削除し、チップ、macOS とアプリのバージョン、モデル形式、再現手順を記載してください。

### ソースからビルド

Unity **6000.4.8f1**、Mac Build Support、Xcode コマンドラインツールをインストールし、Unity でプロジェクトを閉じてリポジトリのルートから実行します。

```bash
./Tools/build_macos.sh
./Tools/launch_test.sh
```

- 出力先 · `Builds/macOS/MateEngineX.app`
- テスト後にインストール · `./Tools/install_macos.sh`
- DMG · `PACKAGE_DMG=1 ./Tools/build_macos.sh`

### ライセンスと謝辞

コードと素材の条件は [LICENSE.md](LICENSE.md) をご覧ください。既定モデルは [Yorshka Shop](https://yorshkasencho.booth.pm/) に帰属します。独自ビルドに含めて再配布しないでください。この移植版は有料 DLC の利用権を付与しません。

原作者の [shinyflvre](https://github.com/shinyflvre/Mate-Engine)、Mac 移植の [BNDSer](https://github.com/BNDSer/Mate-Engine-Mac)、修正を共有してくださった [@saivinay1805](https://github.com/saivinay1805/Mate-Engine-Mac-X/releases/tag/v2.0.0) に感謝します。[Steam で原作を応援する](https://store.steampowered.com/app/3625270/MateEngine/)。

</details>
