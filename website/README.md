# 下載頁模板

`index.html` 是一個可直接部署的單頁下載頁，繁體預設、可切換簡體，沒有外部依賴（字型、CDN、框架都不用）。

## 直接部署

把整個 `website/` 資料夾上傳到你的靜態主機即可：

- Cloudflare Pages / Netlify / Vercel：把 `website/` 設為輸出目錄
- GitHub Pages：把 `website/` 的內容放到 `gh-pages` 分支
- 傳統虛擬主機 / WordPress：上傳到 `public_html/download/` 之類的目錄

本機預覽（不要直接雙擊，`file://` 下複製按鈕可能被瀏覽器限制）：

```powershell
cd C:\Users\ander\PomodoroGlobal\website
python -m http.server 8080
# 開 http://localhost:8080
```

## 上線前要改的三個地方

都在 `index.html` 裡：

1. **下載網址** — 搜尋 `var DOWNLOAD_URL`，換成你自己的檔案位址，例如
   `"/download/PomodoroGlobal-latest-win.zip"`。
2. **SHA-256** — 搜尋 `var SHA256`，換成新檔案的雜湊；同時更新頁面上 `<code id="sha">` 的顯示值。
3. **版本與大小** — 搜尋 `v1.0.0` 與 `74,678 bytes`，一共有三處（hero meta、download meta、download 按鈕下方）。換版時一起改。

如果你把 repo 改名，記得同步 `index.html` 裡的 GitHub 連結（共 4 處）。

## 建議補上的東西

- 一張**真實的 SmartScreen 截圖**：在乾淨的 Windows 上執行下載後的 exe，拍下「Windows 已保護您的電腦」畫面，放到 `assets/smartscreen.png`，在 03 區塊補一個 `<img>`。這比文字更有說服力。
- 隱私政策頁：目前頁面已寫明「不連網、無遙測」，但如果要投廣告或做 SEO，建議補一頁。
- 下載按鈕的點擊統計：Plausible / Umami / GA4 都可以，事件名稱建議用 `download_zip`。

## 檢查清單

- [ ] 桌面 1440、平板 768、手機 390 三個寬度都沒有橫向捲動
- [ ] 右上角「簡 / 繁」切換正常，重新整理後會記住
- [ ] 下載按鈕指向正確的 zip，點擊後真的開始下載
- [ ] SHA-256 跟實際檔案一致（`Get-FileHash` 或 `sha256sum`）
- [ ] 鍵盤 Tab 可以走完所有連結與按鈕，Focus 樣式可見
- [ ] 把 `<html lang>` 與頁面語言對上（預設 `zh-Hant`）

## 目前使用的中文用語

頁面預設繁體，但保留簡體切換。若你的受眾以簡體為主，把 `index.html` 的 `lang="zh-Hant"` 改成 `zh-Hans`，並把 JS 裡的 `var current = "hant"` 改成 `"hans"` 即可。
