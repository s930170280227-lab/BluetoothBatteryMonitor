# Easy BT battery

A lightweight Windows tray app for checking Bluetooth battery levels.

[English](#english) · [繁體中文](#繁體中文) · [Windows](Windows/) · [Source](Source/) · [MIT](LICENSE)

## 繁體中文

**把滑鼠移到 Windows 系統匣的電池圖示，就知道哪台藍牙裝置最需要充電。**

Easy BT battery 用一個圖示追蹤藍牙滑鼠、鍵盤和耳機的電量。圖示顏色代表整體電量，滑鼠移上去就能看到各台裝置的百分比，電量最低的排在最前面。

[下載 Windows x64 版](https://github.com/s930170280227-lab/BluetoothBatteryMonitor/raw/refs/heads/main/Windows/BluetoothBatteryMonitor.exe) · [建置與貢獻](Source/docs/CONTRIBUTING.md) · [MIT](LICENSE)

## 開始使用

1. 在 Windows 連接你想追蹤的藍牙裝置。
2. 將 `BluetoothBatteryMonitor.exe` 存到可寫入的資料夾，按兩下執行，無需安裝。
3. 在工作列右下角找到電池圖示。若沒看到，按一下 **∧** 展開隱藏的圖示。
4. 在圖示上按右鍵，選擇 **顯示／隱藏裝置電量**，勾選想追蹤的裝置。

程式會記住你的選擇。電量每分鐘更新一次，開啟右鍵選單時也會重新讀取。

## 怎麼看電量？

| 操作 | 顯示內容 |
| --- | --- |
| 看圖示顏色 | 🟢 61–100%　🟡 31–60%　🔴 0–30% |
| 將滑鼠移到圖示上 | 各裝置的電量，由低到高排列。沒有讀值的裝置會自動略過 |
| 在圖示上按右鍵 | 查看各裝置的電量與連線狀態、選擇裝置或設定開機啟動 |

圖示顏色取決於已勾選、已連線且有電量讀值的裝置平均值。**灰色橫線**表示目前沒有可用讀值。

## 常見問題

**為什麼有些裝置看不到電量？**  
程式讀取 Windows 提供的藍牙電量資料。部分裝置或驅動程式不提供電量。耳機的通話服務待機時，Windows 提供的電量可能稍有延遲。

**設定存在哪裡？**  
裝置選擇會儲存在執行檔旁的 `selected_devices.json`。程式啟動時會依 Windows 顯示語言選擇介面，中文環境使用繁體中文，其他語言使用英文。

---

## 想自己改程式？

在 Windows 10 或 11 x64 下載完整原始碼，於專案根目錄開啟 PowerShell 7，執行 `.\Source\build.ps1`。腳本會先執行測試，再產生 `Source\bin\BluetoothBatteryMonitor.exe`。不需要另裝 Python 或下載 NuGet 套件。

[MIT 授權](LICENSE)允許你修改、商用及散布程式碼和文件，請保留版權與授權聲明。官方圖示、商店素材與品牌另行處理，詳見 [NOTICE](Source/NOTICE.txt)。自行建置時預設不使用官方圖示。

[下載檔校驗值](Source/SHA256SUMS) · [隱私說明](Source/docs/PRIVACY.md) · [回報問題](Source/docs/CONTRIBUTING.md) · [安全通報](Source/docs/SECURITY.md) · [更新紀錄](Source/docs/CHANGELOG.md)

## English

**Hover over one icon in the Windows system tray to see which Bluetooth device needs charging first.**

Easy BT battery tracks your Bluetooth mouse, keyboard, and headphones. The icon changes color with the average battery level. Hover over it to see individual percentages, lowest first.

[Download for Windows x64](https://github.com/s930170280227-lab/BluetoothBatteryMonitor/raw/refs/heads/main/Windows/BluetoothBatteryMonitor.exe) · [Build and contribute](Source/docs/CONTRIBUTING.md)

### Get started

1. Connect your Bluetooth devices in Windows.
2. Save `BluetoothBatteryMonitor.exe` to a writable folder and double-click it. No installation is required.
3. Find the battery icon in the system tray. If it’s hidden, click **∧** on the taskbar.
4. Right-click the icon, choose **Show/Hide Device Battery**, and check the devices you want to track.

The app remembers your choices. Readings refresh every minute and whenever you open the tray menu.

### Read the battery icon

| Action | What you’ll see |
| --- | --- |
| Check the icon color | 🟢 61–100%　🟡 31–60%　🔴 0–30% |
| Hover | Individual percentages, lowest first. Devices without readings are hidden |
| Right-click | Battery levels, connection status, device selection, and startup settings |

The average includes only selected, connected devices with a battery reading. A **gray dash** means no readings are available.

### FAQ

**Why is a battery level missing?**  
The app relies on battery information from Windows. Some devices or drivers don’t report a percentage. When a headset’s hands-free service is idle, its reading may lag behind the actual battery level.

**Where are my preferences saved?**  
The app saves your device selection in `selected_devices.json` next to the executable. It follows the Windows display language at launch, using Traditional Chinese for Chinese language settings and English otherwise.

---

### Build and license

Download the full source tree and run `.\Source\build.ps1` from the repository root in PowerShell 7 on Windows 10 or 11 x64. This runs the tests and builds `Source\bin\BluetoothBatteryMonitor.exe` with the system .NET Framework compiler. No Python or NuGet installation is required.

Code and documentation in this release are available under the [MIT License](LICENSE). Keep the copyright and permission notices with copies or substantial portions. The official artwork and branding are separate. The default source build omits the official icon. See [NOTICE](Source/NOTICE.txt).

[Verify downloads](Source/SHA256SUMS) · [Privacy](Source/docs/PRIVACY.md) · [Contributing](Source/docs/CONTRIBUTING.md) · [Security](Source/docs/SECURITY.md) · [Changelog](Source/docs/CHANGELOG.md)

## Support / 支持開發

If Easy BT battery makes your day a little easier, you can [buy me a coffee on Ko-fi](https://ko-fi.com/cyu194). Thanks for helping me keep the project going!

如果 Easy BT battery 讓你的日常更方便，歡迎到 [Ko-fi 請我喝杯咖啡](https://ko-fi.com/cyu194)。謝謝你支持我繼續維護這個專案！

[![Buy me a coffee on Ko-fi / 請我喝杯咖啡](https://img.shields.io/badge/Ko--fi-Buy_me_a_coffee-FF5E5B?logo=kofi&logoColor=white)](https://ko-fi.com/cyu194)

© 2025–2026 cyu194
