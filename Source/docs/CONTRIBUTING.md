# Contributing · 參與開發

歡迎修正裝置相容性、改善介面、翻譯和文件。修改前可先用 Issue 討論。請勿在公開討論中貼上裝置名稱、藍牙位址、序號或個人設定檔。

## Build and test · 建置及測試

1. Fork or download the source. Use Windows 10/11 x64 with .NET Framework 4.7.2 or later.
2. Run the following in PowerShell 7 from the Source directory. The build needs no administrator rights and does not download packages.

```powershell
.\build.ps1
.\bin\Tests.exe
.\bin\BluetoothBatteryMonitor.exe
```

腳本會編譯並執行測試。沒有連線中的裝置時，測試仍能檢查模擬讀值、斷線、耳機服務、圖示顏色與設定檔。實際讀值仍須在相容裝置上比對。

- **Bluetooth.cs** reads Windows device properties and combines related profiles.
- **MonitorApp.cs** manages the tray, local preferences, startup and localization.
- **Tests.cs** exercises the merge logic, tooltip, settings and license resources.

For a modified build with your own icon, run `.\build.ps1 -IconPath C:\Art\my.ico`. Use your own product branding for forks. The prebuilt executable uses the publisher's icon. Its checksum is not expected to match a local build.

## Pull requests

Make a branch for one change. Add a regression test for a bug, run the build, then describe what changed and which hardware was tested. Check connection, disconnection, reconnection and both languages where relevant. Keep personal settings, build outputs, publisher credentials, and Store packages out of the change. Maintainers update the official EXE and checksum separately.

By contributing code or documentation you agree to make your contribution available under the project's MIT license. Submit only material you have permission to share. Read [the code of conduct](CODE_OF_CONDUCT.md) and [security policy](SECURITY.md).

