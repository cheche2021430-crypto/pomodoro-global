# 番茄钟（Windows 全局版）

简体中文 | [繁體中文](README.zh-TW.md)

一个独立的 Windows 桌面番茄钟，不依赖 DeepSeek，关闭主窗口后仍在系统托盘运行。时间到会在**所有窗口上方**弹出提醒。

## 直接使用

从 [Releases](../../releases/latest) 下载 `PomodoroGlobal-vX.Y.Z-win.zip`，解压后双击 `PomodoroGlobal.exe`。
免安装，不需要管理员权限；设置保存在 `%APPDATA%\PomodoroGlobal\settings.ini`。

- **简 / 繁切换**：右上角「简 繁」小开关，点一下整套界面切换（标题、按钮、提示、托盘菜单、弹窗都跟着变），选择会记住
- 专注 / 休息时长可直接输入，也可用 `−` / `+` 调整（专注 1–180 分钟，休息 1–60 分钟）
- 点「开始专注」开始，再点「暂停」；「重置」恢复当前阶段
- 专注结束会弹出「专注完成」，可直接开始休息；休息结束同理
- 右上角图钉切换「总在最前」，`×` 隐藏到系统托盘（计时继续）
- 托盘图标右键：显示、开始/暂停、重置、开机启动、退出
- 弹窗使用置顶窗口，会覆盖普通窗口；独占全屏程序可能除外

## 第一次打开被 Windows 拦住了？

程序没有购买数字签名证书，所以 Windows SmartScreen 可能提示「Windows 已保护你的电脑」。
这不是报毒，是未签名小工具的常态：点「更多信息」→「仍要运行」即可。

不放心的话，可以先上传到 [VirusTotal](https://www.virustotal.com/) 检查，或直接阅读本仓库源码。

## 切换专注 / 休息的规则

- **倒计时进行中**：点「专注」或「休息」都不会打断计时，也不会重置；底部会提示「倒计时进行中，暂停后才能切换」
- 点当前已选中的那一页：什么都不会发生，剩余时间保持不变
- **暂停后**：可以切换到另一页，新阶段从完整时长开始
- 一轮结束会自动切到下一阶段并弹窗

## 文件

- `PomodoroGlobal.exe` — 主程序（.NET Framework 4.8，Windows 自带运行时）
- `PomodoroEngine.cs` — 计时状态机（含不重置的切换规则）
- `PomodoroUI.cs` — 界面、托盘、全局弹窗
- `Localization.cs` — 简体 / 繁体两套文案
- `SettingsStore.cs` — 设置与开机启动
- `Chime.cs` — 提示音
- `Program.cs` — 入口、单实例、DPI
- `Pomodoro.ico` / `Pomodoro.png` — 图标
- `build.ps1` — 重新编译
- `installer/pomodoro.iss` — 可选安装版脚本（Inno Setup 6）
- `docs/` — 下载页（GitHub Pages 来源）
- `preview/` — 界面截图

## 重新编译

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

编译使用 Windows 自带的 `csc.exe`（.NET Framework 4.8），不需要安装 Visual Studio。

## 打包发布

```powershell
# 编译
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

把 `PomodoroGlobal.exe`、`使用說明.txt`、`LICENSE` 压成 zip，上传到 GitHub Releases 即可。
`dist/` 已被 `.gitignore` 排除，发布包不要提交进仓库。

安装版（可选）：

```powershell
# 需要先安装 Inno Setup 6，然后把 ISCC.exe 加到 PATH
ISCC.exe installer\pomodoro.iss
```

输出 `dist\PomodoroGlobal-Setup-v1.0.0.exe`，安装到用户目录，不需要管理员权限。

## 授权

免费使用，禁止转售。可自由下载、使用、原样分享原始压缩包；
不得销售、不得作为付费商品、课程或会员福利收费，也不得移除授权声明。
完整条款见 [LICENSE](LICENSE)。
