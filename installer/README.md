# 安装版（可选）

用 Inno Setup 6 打包的免管理员安装程序。

## 构建

1. 安装 [Inno Setup 6](https://jrsoftware.org/isinfo.php)（6.7 以上）
2. 确认 `ISCC.exe` 在 PATH，或直接用完整路径
3. 在仓库根目录执行：

```powershell
ISCC.exe installer\pomodoro.iss
```

输出：`dist\PomodoroGlobal-Setup-v1.0.0.exe`

安装到 `%LOCALAPPDATA%\Programs\PomodoroGlobal`，不需要管理员权限，不会触发 UAC；
会建立开始菜单、可选桌面快捷方式与卸载项。

## 中文向导

`ChineseSimplified.isl` 与 `ChineseTraditional.isl` 来自 Inno Setup 官方仓库
`jrsoftware/issrc` 的 `Files/Languages/`，遵循 Inno Setup 自身的许可；
升级 Inno Setup 时建议重新下载这两个文件。

## 测试

```powershell
# 静默安装到临时目录
.\dist\PomodoroGlobal-Setup-v1.0.0.exe /VERYSILENT /SUPPRESSMSGBOXES /NORESTART /SP- /DIR="C:\temp\pomo-test"

# 卸载
C:\temp\pomo-test\unins000.exe /VERYSILENT /SUPPRESSMSGBOXES /NORESTART
```

## 注意

安装版和 ZIP 版一样**没有数字签名**，第一次执行仍可能被 SmartScreen 拦截。
安装版会创建快捷方式与卸载项，看起来更“正式”，但未签名时也更容易让人犹豫；
建议等有代码签名证书后再把安装版作为主要下载。
