// Copyright (c) 2025-2026 cyu194
// SPDX-License-Identifier: MIT
using System;
using System.IO;
using System.Linq;
internal static class Tests {
    static int count;
    static void Check(bool result) {
        if (!result) throw new Exception("Failure at test " + (count+1));
        count++;
    }
    static void HeadsetTests() {
        var group = Guid.NewGuid();
        var device = new Bluetooth.Node { Primary=true, Group=group, Label="耳機", Online=true };
        var hfp = new Bluetooth.Node { Role="HFP", Group=group, Online=true, Level=71 };
        var remote = new Bluetooth.Node { Label="耳機 Avrcp Transport", Group=group, Online=false };
        var nodes = new System.Collections.Generic.List<Bluetooth.Node>{ remote, hfp, device };
        var rows=Bluetooth.Merge(nodes);
        Check(rows.Count == 1 && rows["耳機"].Valid == 71);
        Check(MonitorApp.Average(rows.Values) == 71);
        var old = new[]{"耳機","耳機 Avrcp Transport"}.Select(Bluetooth.Canonical).Distinct();
        Check(old.Single() == "耳機");
        Check(Bluetooth.Canonical("耳機 AVRCP Transport") == "耳機");
        device.Online=false;
        Check(!Bluetooth.Merge(nodes)["耳機"].Active);
        device.Online=true;
        hfp.Online=false;
        var cached=Bluetooth.Merge(nodes)["耳機"];
        Check(cached.Valid == 71);
        Check(MonitorApp.Tooltip(Bluetooth.Merge(nodes), new[]{"耳機"}) == "耳機  71%");
        device.Online=false;
        Check(MonitorApp.Tooltip(Bluetooth.Merge(nodes), new[]{"耳機"}) == "");
        device.Online=true;
        var active = new Bluetooth.Node { Group=group, Online=true, Level=49 };
        nodes.Add(active);
        Check(Bluetooth.Merge(nodes)["耳機"].Valid == 49);
        nodes.Remove(active);
        hfp.Online=null;
        Check(Bluetooth.Merge(nodes)["耳機"].Valid == 71);
        hfp.Group=Guid.NewGuid();
        hfp.Label="耳機 Hands-Free AG";
        Check(Bluetooth.Merge(nodes)["耳機"].Level == null);
        device.Mac=Bluetooth.ExtractAddress(null, @"BTHENUM\DEV_001122334455\7&ABC&0");
        hfp.Mac=Bluetooth.ExtractAddress(null, @"BTHENUM\{0000111E-0000}\8&ABCD&0&001122334455_C00000000");
        Check(device.Mac=="001122334455" && device.Mac==hfp.Mac);
        Check(Bluetooth.Merge(nodes)["耳機"].Valid == 71);
        device.Level=0;
        Check(Bluetooth.Merge(nodes)["耳機"].Valid == 0);
        device.Level=null;
        hfp.Mac=null;
        hfp.Group=Guid.Empty;
        Check(Bluetooth.Merge(nodes)["耳機"].Valid == 71);
        hfp.Label=null;
        Check(Bluetooth.Merge(nodes)["耳機"].Level == null);
    }
    static void Main() {
        Check(MonitorApp.ReadNotice("LICENSE").Contains("Copyright (c) 2025-2026 cyu194"));
        Check(MonitorApp.ReadNotice("LICENSE").Contains("Permission is hereby granted"));
        Check(MonitorApp.ReadNotice("NOTICE.txt").Contains("Branding is separate"));
        HeadsetTests();
        var a = new Reading();
        a.Add(false, 60);
        Check(!a.Active && a.Valid == null);
        a.Add(true, null);
        Check(a.Active && a.Level == null);
        a.Add(true, 0);
        Check(a.Valid == 0);
        var b = new Reading();
        b.Add(null, 100);
        Check(b.Valid == null);
        b.Add(true, 100);
        Check(b.Valid == 100);
        Check(MonitorApp.Average(new[]{a,b}) == 50);
        var readings = new System.Collections.Generic.Dictionary<string,Reading>{
            {"Mouse",a},{"耳機",b},{"Keyboard",new Reading()},{"Hidden",b}};
        Check(MonitorApp.Tooltip(readings,new[]{"耳機","Mouse","Keyboard","Absent"}) == "Mouse  0%\n耳機  100%");
        Check(MonitorApp.Tooltip(readings,new[]{"Absent","Keyboard"}) == "");
        var longName=new string('長',80);
        readings.Add(longName,b);
        Check(MonitorApp.Tooltip(readings,new[]{longName,"Mouse"}).EndsWith("100%"));
        Check(MonitorApp.BatteryColor(null)==System.Drawing.Color.Silver);
        Check(MonitorApp.BatteryColor(0)==System.Drawing.Color.Red);
        Check(MonitorApp.BatteryColor(30)==System.Drawing.Color.Red);
        Check(MonitorApp.BatteryColor(31)==System.Drawing.Color.Gold);
        Check(MonitorApp.BatteryColor(60)==System.Drawing.Color.Gold);
        Check(MonitorApp.BatteryColor(61)==System.Drawing.Color.LimeGreen);
        b.Add(true, 90);
        Check(b.Conflict && b.Valid == null);
        Check(MonitorApp.Average(new[]{b}) == null);
        var c = new Reading();
        c.Add(true, -1);
        c.Add(true, 101);
        Check(c.Valid == null);
        string p = Path.Combine(Path.GetTempPath(),Guid.NewGuid().ToString()+".json");
        try {
            Check(MonitorApp.Load(p).Length == 0);
            File.WriteAllText(p, "[\"耳機 & Headphones\"]");
            Check(MonitorApp.Load(p).Single()=="耳機 & Headphones");
            MonitorApp.Save(p, new[]{"鍵盤","Mouse"});
            Check(MonitorApp.Load(p).SequenceEqual(new[]{"鍵盤","Mouse"}));
        } finally { File.Delete(p); }
        var rows=Bluetooth.Scan();
        Console.WriteLine("{0} checks passed. Devices: {1}, live readings: {2}",count,rows.Count,rows.Values.Count(x=>x.Valid.HasValue));
    }
}
