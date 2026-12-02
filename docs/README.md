# 下載頁模板

`index.html` 是一個可直接部署的單頁下載頁，繁體預設、可切換簡體，沒有外部依賴（字型、CDN、框架都不用）。

## 直接部署

這個資料夾就是 GitHub Pages 的發佈來源（分支 `main`、目錄 `/docs`），目前線上網址：

`https://cheche2021430-crypto.github.io/pomodoro-global/`

要放到自己的網站，把整個 `docs/` 資料夾上傳即可：

- Cloudflare Pages / Netlify / Vercel：把 `docs/` 設為輸出目錄
- GitHub Pages：Settings → Pages → Source 選 `main` / `/docs`
- 傳統虛擬主機 / WordPress：上傳到 `public_html/download/` 之類的目錄

本機預覽（不要直接雙擊，`file://` 下複製按鈕可能被瀏覽器限制）：

```powershell
cd C:\Users\ander\PomodoroGlobal\docs
python -m http.server 8080
# 開 http://localhost:8080
```

## 上線前要改的四個地方

都在 `index.html` 裡：

1. **ZIP 下載網址** — 搜尋 `var DOWNLOAD_URL`，換成你自己的檔案位址，例如
   `"/download/PomodoroGlobal-latest-win.zip"`。
2. **安裝版網址** — 搜尋 `var SETUP_URL`。如果你不想提供安裝版，把 `#setupBtn` 那一行刪掉即可。
3. **SHA-256** — 搜尋 `var SHA256`，換成新 ZIP 的雜湊；同時更新頁面上 `<code id="sha">` 的顯示值。
4. **版本與大小** — 搜尋 `v1.0.0` 與 `74,678 bytes`，一共有三處（hero meta、download meta、download 按鈕下方）。換版時一起改。

安裝版的 SHA-256 目前是
`3a98f27817cbda792efc222a58d94dd49f49df562b6dfa585ea2058be4233c7a`，
放在 Release notes 裡；頁面主校驗區只顯示 ZIP 的雜湊，避免混淆。

如果你把 repo 改名，記得同步 `index.html` 裡的 GitHub 連結（共 4 處）。

## 同時保留 GitHub Pages 與自己的網域

可以。但**不要**把自訂網域直接綁在 GitHub Pages 上：GitHub 會把 `github.io/...` 轉址到你的自訂網域，兩邊就不是獨立入口了。

建議架構：

- **GitHub Pages**：保留現在的 `github.io/pomodoro-global/`，當鏡像／備援
- **Cloudflare Pages**：接同一個 repo，輸出目錄填 `docs`，綁你的網域當主站

兩邊都從 `main` 自動部署，推一次更新兩邊。

### Cloudflare Pages 步驟

1. Cloudflare Dashboard → Workers & Pages → Create → Pages → Connect to Git
2. 選 `pomodoro-global` repo
3. Build command 留空；Build output directory 填 `docs`
4. 部署完成後到 **Custom domains** 加 `pomodoro.你的網域`
5. 網域也在 Cloudflare 的話 DNS 會自動加；不在的話照指示加 CNAME 到 `<project>.pages.dev`
6. 之後每次 `git push`，GitHub Pages 與 Cloudflare Pages 都會重建

### 上線後要改

- `docs/index.html` 的 `<link rel="canonical">` 改成你的網址（現在指向 github.io）
- 若你的網域是 apex（`example.com`）且已經有別的網站，請用子網域 `pomodoro.example.com`
- `_headers` 已放在 `docs/`，Cloudflare Pages 與 Netlify 會自動套用安全標頭；GitHub Pages 會忽略它

### 只想用 GitHub Pages + 自訂網域

那就相反：在 repo Settings → Pages 設 Custom domain，並加 `docs/CNAME`。這樣 `github.io` 會轉址到自訂網域，不能同時保留兩個獨立入口。適合「只要一個正式網址」的情況。

## 建議補上的東西

- 一張**真實的 SmartScreen 截圖**：在乾淨的 Windows 上執行下載後的 exe，拍下「Windows 已保護您的電腦」畫面，放到 `assets/smartscreen.png`，在 03 區塊補一個 `<img>`。這比文字更有說服力。
- 隱私政策頁：目前頁面已寫明「不連網、無遙測」，但如果要投廣告或做 SEO，建議補一頁。
- 下載按鈕的點擊統計：Plausible / Umami / GA4 都可以，事件名稱建議用 `download_zip`。

## 檢查清單

- [ ] 桌面 1440、平板 768、手機 390 三個寬度都沒有橫向捲動
- [ ] 右上角「簡 / 繁」切換正常，重新整理後會記住
- [ ] ZIP 與 Setup 兩個下載按鈕都指向正確檔案，點擊後真的開始下載
- [ ] SHA-256 跟實際檔案一致（`Get-FileHash` 或 `sha256sum`）
- [ ] 鍵盤 Tab 可以走完所有連結與按鈕，Focus 樣式可見
- [ ] 把 `<html lang>` 與頁面語言對上（預設 `zh-Hant`）

## 目前使用的中文用語

頁面預設繁體，但保留簡體切換。若你的受眾以簡體為主，把 `index.html` 的 `lang="zh-Hant"` 改成 `zh-Hans`，並把 JS 裡的 `var current = "hant"` 改成 `"hans"` 即可。
