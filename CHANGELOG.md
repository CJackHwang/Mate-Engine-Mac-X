# 更新记录

## [1.2.0](https://github.com/CJackHwang/Mate-Engine-Mac-X/releases/tag/v1.2.0)

- 设置菜单分为 13 个区域。展开语言列表时主列表保持原位，舞蹈片段数量与固定编号可以分别编辑。
- 导入模型时使用独立的 macOS 文件选择器。模型库按需加载预览，区分同名文件，按住删除按钮 1 秒可移除记录。
- 启动时检查标准文件描述符，未检测到 Discord 本地套接字时延后连接。仍在跟踪 [Mac mini M4 启动崩溃](https://github.com/CJackHwang/Mate-Engine-Mac-X/issues/5)。
- 拖动角色和贴窗时提高窗口跟踪频率，闲置时保留低频采样。
- 在“窗口行为”中开启“桌面行走”，可进一步选择“轻快行走与转身”。默认关闭。
- 动作播放器加入 17 个内置舞蹈和 6 个待机动作，排在自定义模组之后。
- 调整自定义角色的饰品灯光和骨骼绑定。辉光只叠加颜色，保留透明窗口原有的透明度。
- 恢复聊天和语音设置，改善切换舞蹈失败后的状态恢复。

### 社区贡献

特别感谢 [@saivinay1805](https://github.com/saivinay1805) 在 [Issue #5](https://github.com/CJackHwang/Mate-Engine-Mac-X/issues/5#issuecomment-5822189104) 分享他的 [macOS 分支](https://github.com/saivinay1805/Mate-Engine-Mac-X/releases/tag/v2.0.0)。本版参考并改编了他的[启动保护](https://github.com/saivinay1805/Mate-Engine-Mac-X/commit/f2a6a64beb)、[原生文件选择器](https://github.com/saivinay1805/Mate-Engine-Mac-X/commit/5a2310a61b)、[窗口跟踪](https://github.com/saivinay1805/Mate-Engine-Mac-X/commit/8df7726fef)、[模型删除](https://github.com/saivinay1805/Mate-Engine-Mac-X/commit/1fb4d6d886)、[辉光透明度](https://github.com/saivinay1805/Mate-Engine-Mac-X/commit/6b2161d370)、[行走风格](https://github.com/saivinay1805/Mate-Engine-Mac-X/commit/65afdadcde)、[内置动作列表](https://github.com/saivinay1805/Mate-Engine-Mac-X/commit/edd574e4bf)和[饰品灯光](https://github.com/saivinay1805/Mate-Engine-Mac-X/commit/47787b17ed)修复。
