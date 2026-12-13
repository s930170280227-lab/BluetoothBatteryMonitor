# Easy BT battery

**把滑鼠移到 Windows 系統匣的電池圖示，就知道哪台藍牙裝置最需要充電。**

Easy BT battery 用一個圖示追蹤藍牙滑鼠、鍵盤和耳機的電量。圖示顏色代表整體電量，滑鼠移上去就能看到各台裝置的百分比，電量最低的排在最前面。

[下載 Windows x64 版](./BluetoothBatteryMonitor.exe) · [English](#english)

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
| 在圖示上按右鍵 | 查看個別電量或連線狀態、選擇裝置、設定開機啟動 |

圖示顏色取決於已勾選、已連線且有電量讀值的裝置平均值。**灰色橫線**表示目前沒有可用讀值。

## 常見問題

**為什麼有些裝置看不到電量？**  
程式讀取 Windows 提供的藍牙電量資料。部分裝置或驅動程式不提供電量。耳機的通話服務待機時，Windows 提供的電量可能稍有延遲。

**設定存在哪裡？**  
裝置選擇會儲存在執行檔旁的 `selected_devices.json`。程式啟動時會依 Windows 顯示語言選擇介面，中文環境使用繁體中文，其他語言使用英文。

---

## English

**Hover over one icon in the Windows system tray to see which Bluetooth device needs charging first.**

Easy BT battery tracks your Bluetooth mouse, keyboard, and headphones. The icon changes color with the average battery level. Hover over it to see individual percentages, lowest first.

[Download for Windows x64](./BluetoothBatteryMonitor.exe)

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

© 2025–2026 cyu194. All rights reserved.