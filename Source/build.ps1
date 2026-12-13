# Copyright (c) 2025-2026 cyu194
# SPDX-License-Identifier: MIT
param([string]$IconPath)
$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    $compiler = "$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
    if (!(Test-Path -LiteralPath $compiler)) {throw "The Windows .NET Framework x64 compiler is required."}
    $out = New-Item -ItemType Directory -Path bin -Force
    $version = [version](Get-Content -Raw VERSION).Trim()
    ('[assembly: System.Reflection.AssemblyVersion("{0}")]' -f $version) | Set-Content "$out\Version.cs" -Encoding ascii
    $options = @("/nologo","/noconfig","/platform:x64","/optimize+","/warnaserror+",
        "/r:System.dll","/r:System.Core.dll","/r:System.Windows.Forms.dll","/r:System.Drawing.dll",
        "/r:System.Runtime.Serialization.dll","/r:System.Xml.dll","/resource:..\LICENSE,LICENSE","/resource:NOTICE.txt,NOTICE.txt",
        "MonitorApp.cs","Bluetooth.cs","$out\Version.cs")
    & $compiler /main:Tests /target:exe "/out:$out\Tests.exe" @options Tests.cs
    if ($LASTEXITCODE) {throw "Test compilation failed"}
    & "$out\Tests.exe"
    if ($LASTEXITCODE) {throw "Tests failed"}
    $iconArgs = @()
    if ($IconPath) { $iconArgs += "/win32icon:$((Resolve-Path -LiteralPath $IconPath).Path)" }
    & $compiler /target:winexe "/out:$out\BluetoothBatteryMonitor.exe" @iconArgs @options
    if ($LASTEXITCODE) {throw "Compilation failed"}
    Write-Output "Built $out\BluetoothBatteryMonitor.exe"
} finally { Pop-Location }

