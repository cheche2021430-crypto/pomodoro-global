# 番茄鐘（Windows 全域版）

[简体中文](README.md) | 繁體中文

一個獨立的 Windows 桌面番茄鐘，不依賴 DeepSeek，關閉主視窗後仍在系統匣執行。時間到會在**所有視窗上方**彈出提醒。

## 直接使用

從 [Releases](../../releases/latest) 下載 `PomodoroGlobal-vX.Y.Z-win.zip`，解壓後雙擊 `PomodoroGlobal.exe`。
免安裝，不需要管理員權限；設定儲存在 `%APPDATA%\PomodoroGlobal\settings.ini`。

- **簡 / 繁切換**：右上角「简 繁」小開關，點一下整套介面切換（標題、按鈕、提示、系統匣選單、彈窗都跟著變），選擇會記住
- 專注 / 休息時長可直接輸入，也可用 `−` / `+` 調整（專注 1–180 分鐘，休息 1–60 分鐘）
- 點「開始專注」開始，再點「暫停」；「重置」恢復目前階段
- 專注結束會彈出「專注完成」，可直接開始休息；休息結束同理
- 右上角圖釘切換「總在最前」，`×` 隱藏到系統匣（計時繼續）
- 系統匣圖示右鍵：顯示、開始/暫停、重置、開機啟動、結束
- 彈窗使用置頂視窗，會覆蓋一般視窗；獨佔全螢幕程式可能除外

## 第一次開啟被 Windows 攔住了？

程式沒有購買數位簽章憑證，所以 Windows SmartScreen 可能提示「Windows 已保護您的電腦」。
這不是報毒，是未簽章小工具的常態：點「更多資訊」→「仍要執行」即可。

不放心的話，可以先上傳到 [VirusTotal](https://www.virustotal.com/) 檢查，或直接閱讀本倉庫原始碼。

## 切換專注 / 休息的規則

- **倒數進行中**：點「專注」或「休息」都不會打斷計時，也不會重置；底部會提示「倒數進行中，暫停後才能切換」
- 點目前已經選取的那一頁：什麼都不會發生，剩餘時間保持不變
- **暫停後**：可以切換到另一頁，新階段從完整時長開始
- 一輪結束會自動切到下一階段並彈窗

## 檔案

- `PomodoroGlobal.exe` — 主程式（.NET Framework 4.8，Windows 內建執行階段）
- `PomodoroEngine.cs` — 計時狀態機（含不重置的切換規則）
- `PomodoroUI.cs` — 介面、系統匣、全域彈窗
- `Localization.cs` — 簡體 / 繁體兩套文案
- `SettingsStore.cs` — 設定與開機啟動
- `Chime.cs` — 提示音
- `Program.cs` — 入口、單一實例、DPI
- `Pomodoro.ico` / `Pomodoro.png` — 圖示
- `build.ps1` — 重新編譯
- `preview/` — 介面截圖

## 重新編譯

```powershell
powershell -ExecutionPolicy Bypass -File .\build.ps1
```

編譯使用 Windows 內建的 `csc.exe`（.NET Framework 4.8），不需要安裝 Visual Studio。

## 打包發佈

把 `PomodoroGlobal.exe`、`使用說明.txt`、`LICENSE` 壓成 zip，上傳到 GitHub Releases 即可。
`dist/` 已被 `.gitignore` 排除，發佈包不要提交進倉庫。

## 授權

免費使用，禁止轉售。可自由下載、使用、原樣分享原始壓縮包；
不得販售、不得作為付費商品、課程或會員福利收費，也不得移除授權聲明。
完整條款見 [LICENSE](LICENSE)。
