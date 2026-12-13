# Privacy · 隱私說明

程式在電腦上讀取 Windows 提供的裝置名稱、識別資訊、連線狀態和電量。裝置位址只在掃描時用來比對同一台裝置的服務。程式不會自動將裝置資料送到網路，也不需要帳號。

- 便攜版在執行檔旁的 `selected_devices.json` 儲存所選裝置名稱。商店版使用使用者本機應用資料目錄。
- 若放在雲端同步資料夾，同步服務可能會備份這個檔案。請勿將它提交到 GitHub。
- 便攜版的開機啟動選項會變更目前使用者的 Windows 啟動項目。商店版由 Windows 啟動設定管理。
- 按住 Shift 再按右鍵，可選擇複製診斷資料。內容包含當次的代號、服務類型、連線狀態和電量。請先檢視再分享。剪貼簿同步由系統控制。
- 如要重置設定，先關閉程式，再移除自己的設定檔。若要停用自動啟動，請先取消勾選或使用 Windows 啟動設定。

The app reads device names, identifiers, connection state and battery readings locally. It uses Bluetooth addresses in memory to match profiles. It has no telemetry, account or automatic network upload.

The portable app saves selected names in `selected_devices.json` beside the executable. The Store app uses the local application data folder. A sync provider can copy preferences saved in a synced folder. Exit the app before removing the preferences file to reset your choices.

Startup uses the current user's Run entry for the portable app and Windows startup settings for the Store build. Shift + right-click lets you copy diagnostics with scan-local identifiers, service types, connection states and percentages. Review before sharing. Windows clipboard synchronization may apply.
