// Copyright (c) 2025-2026 cyu194
// SPDX-License-Identifier: MIT
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Text;
using System.Linq;
using System.Text.RegularExpressions;

internal sealed class Reading
{
    public bool Active, Confirmed, Conflict;

    public int? Level;
    public void Add(bool? connected, int? level)
    {
        if (connected == false) return;
        Active = true;
        if (!level.HasValue || level < 0 || level > 100) return;
        if (Level.HasValue && Level != level) Conflict = true;
        Level = level;
        Confirmed |= connected == true;
    }
    public int? Valid { get { return Confirmed && !Conflict ? Level : null; } }
}

internal static class Bluetooth
{
    [StructLayout(LayoutKind.Sequential)]
    struct Device { public int Size; public Guid Class; public uint Id; public IntPtr Reserved; }
    [StructLayout(LayoutKind.Sequential)]
    struct Key {
        public Guid Format;
        public uint Id;
        public Key(string format, uint id) { Format = new Guid(format); Id = id; }
    }
    static readonly Key Name = new Key("A45C254E-DF1C-4EFD-8020-67D146A850E0", 14);
    static readonly Key Container = new Key("8C7ED206-3F8A-4827-B3AB-AE9E1FAEFC6C", 2);
    static readonly Key Address = new Key("2BD67D8B-8BEB-48D5-87E0-6CDA3428040A", 1);
    static readonly Guid BluetoothClass = new Guid("e0cbf06c-cd8b-4647-bb8a-263b43f0f974");
    static readonly Guid LocalMachine = new Guid("00000000-0000-0000-ffff-ffffffffffff");
    static readonly Key Connected = new Key("83DA6326-97A6-4088-9453-A1923F573B29", 15);
    static readonly Key Battery = new Key("104EA319-6EE2-4701-BD47-8DDBF425BBE5", 2);

    [DllImport("setupapi.dll", SetLastError=true, ExactSpelling=true)]
    static extern IntPtr SetupDiGetClassDevsW(IntPtr cls, IntPtr filter, IntPtr owner, uint flags);
    [DllImport("setupapi.dll", SetLastError=true)]
    static extern bool SetupDiEnumDeviceInfo(IntPtr set, uint index, ref Device dev);
    [DllImport("setupapi.dll", SetLastError=true, ExactSpelling=true)]
    static extern bool SetupDiGetDevicePropertyW(IntPtr set, ref Device dev, ref Key key,
        out uint type, [Out] byte[] buffer, int length, out int size, int flags);
    [DllImport("setupapi.dll")]
    static extern bool SetupDiDestroyDeviceInfoList(IntPtr set);

    static object Read(IntPtr set, Device dev, Key key)
    {
        byte[] bytes = new byte[1024];
        int size;
        uint type;
        if (!SetupDiGetDevicePropertyW(set, ref dev, ref key, out type, bytes, bytes.Length, out size, 0)) {
            int error = Marshal.GetLastWin32Error();
            if (error == 5 && dev.Class == BluetoothClass && key.Format == Name.Format) throw new Win32Exception(error);
            return null;
        }
        if (type == 13 && size == 16) return new Guid(bytes.Take(16).ToArray());
        if (type == 18) return Encoding.Unicode.GetString(bytes, 0, size).TrimEnd('\0');
        if (type == 17) return bytes[0] != 0;
        // Integer DEVPROP types only. Do not interpret flags or timestamps as percentages.
        if (type >= 2 && type <= 9 && size > 0 && bytes[0] <= 100) {
            for (int i = 1; i < size; i++) if (bytes[i] != 0) return null;
            return (int)bytes[0];
        }
        return null;
    }

    [DllImport("setupapi.dll", CharSet=CharSet.Unicode, ExactSpelling=true)]
    static extern bool SetupDiGetDeviceInstanceIdW(IntPtr set, ref Device dev, StringBuilder id, int length, out int needed);

    // Physical devices and profile nodes (HFP, AVRCP, GATT) need not share a setup class.
    internal sealed class Node
    {
        internal string Label, Mac, Role;
        internal Guid Group;
        internal bool? Online;
        internal int? Level;
        internal bool Primary;
    }

    static readonly Regex InstanceAddress = new Regex(@"(?:DEV_|&0&)([A-F0-9]{12})(?:_|\\|$)", RegexOptions.IgnoreCase);

    internal static string ExtractAddress(string property, string instance)
    {
        string value = (property ?? "").Replace(":", "").Replace("-", "").ToUpperInvariant();
        if (!Regex.IsMatch(value, "^[0-9A-F]{12}$"))
            value = InstanceAddress.Match(instance).Groups[1].Value.ToUpperInvariant();
        return value.Length == 12 && value != "000000000000" ? value : null;
    }

    internal static string Canonical(string name)
    {
        const string suffix = " Avrcp Transport";
        return name.Length > suffix.Length && name.EndsWith(suffix, StringComparison.OrdinalIgnoreCase)
            ? name.Substring(0, name.Length - suffix.Length) : name;
    }

    static List<Node> Enumerate()
    {
        const uint presentAllClasses = 2 | 4;
        IntPtr set = SetupDiGetClassDevsW(IntPtr.Zero, IntPtr.Zero, IntPtr.Zero, presentAllClasses);
        if (set == new IntPtr(-1)) throw new Win32Exception(Marshal.GetLastWin32Error());
        var nodes = new List<Node>();
        try {
            Device dev = new Device { Size = Marshal.SizeOf(typeof(Device)) };
            var buffer = new StringBuilder(512);
            for (uint i = 0; ; i++) {
                if (!SetupDiEnumDeviceInfo(set, i, ref dev)) {
                    int error = Marshal.GetLastWin32Error();
                    if (error == 259) break;
                    throw new Win32Exception(error);
                }
                int needed;
                buffer.Clear();
                if (!SetupDiGetDeviceInstanceIdW(set, ref dev, buffer, buffer.Capacity, out needed)) continue;
                string id = buffer.ToString().ToUpperInvariant();
                bool remote = id.StartsWith(@"BTHENUM\") || id.StartsWith(@"BTHLE\");
                int? level = Read(set, dev, Battery) as int?;
                if (!remote && !level.HasValue && !id.StartsWith("BTHHF")) continue;
                string label = Read(set, dev, Name) as string;
                bool primary = remote && (id.StartsWith(@"BTHENUM\DEV_") || id.StartsWith(@"BTHLE\DEV_"));
                Guid group = Read(set, dev, Container) as Guid? ?? Guid.Empty;
                bool hfp = id.StartsWith("BTHHF") || id.Contains("{0000111E-");
                nodes.Add(new Node {
                    Label = label, Level = level, Primary = primary,
                    Role = primary ? "device" : hfp ? "HFP" : id.Contains("{0000110") ? "audio" : "service",
                    Group = group == LocalMachine ? Guid.Empty : group,
                    Mac = ExtractAddress(Read(set, dev, Address) as string, id),
                    Online = Read(set, dev, Connected) as bool?
                });
            }
            return nodes;
        } finally { SetupDiDestroyDeviceInfoList(set); }
    }

    internal static bool Matches(Node device, Node service)
    {
        if (device == service) return true;
        if (device.Group != Guid.Empty && device.Group == service.Group) return true;
        if (device.Mac != null && service.Mac != null) return device.Mac == service.Mac;
        // A name alone must not pair two different containers.
        if (device.Group != Guid.Empty && service.Group != Guid.Empty) return false;
        if (String.IsNullOrEmpty(service.Label)) return false;
        return device.Label == Canonical(service.Label) ||
            (service.Role == "HFP" && String.Equals(service.Label, device.Label + " Hands-Free AG", StringComparison.OrdinalIgnoreCase));
    }

    internal static Dictionary<string, Reading> Merge(List<Node> nodes)
    {
        var rows = new Dictionary<string, Reading>();
        var devices = nodes.Where(n => n.Primary && !String.IsNullOrEmpty(n.Label)).ToList();
        foreach (var device in devices) {
            string name = Canonical(device.Label);
            Reading row;
            if (!rows.TryGetValue(name, out row)) rows[name] = row = new Reading();
            // A disconnected parent must never inherit a cached service percentage.
            if (device.Online == false) continue;
            row.Add(device.Online, device.Level);
            if (device.Level.HasValue) continue;
            var sources = nodes.Where(n => !n.Primary && n.Level.HasValue && Matches(device, n)).ToList();
            // A profile can be idle while the headphones are connected.
            // Use a single Windows profile value only if the device itself is connected
            // and no live source supplied a reading. Never reuse data across scans.
            var cached = sources.Where(n => n.Online == false).Select(n => n.Level).Distinct().ToList();

            foreach (var source in sources) {
                if (source.Online == false) continue;
                row.Add(source.Online ?? device.Online, source.Level);
            }
            if (cached.Count == 1 && device.Online == true && !sources.Any(n => n.Online != false))
                row.Add(true, cached[0]);
        }
        return rows;
    }

    internal static Dictionary<string, Reading> Scan() { return Merge(Enumerate()); }

    // Only expose short per-scan group numbers; never export names, MACs or instance IDs.
    internal static string Report()
    {
        var nodes = Enumerate();
        var groups = new List<Guid>();
        var addresses = new List<string>();
        var text = new StringBuilder("Easy BT battery / " + typeof(Bluetooth).Assembly.GetName().Version + "\r\n");
        foreach (var n in nodes) {
            if (n.Group != Guid.Empty && !groups.Contains(n.Group)) groups.Add(n.Group);
            if (n.Mac != null && !addresses.Contains(n.Mac)) addresses.Add(n.Mac);
            text.AppendFormat("G{0} A{1} {2} online={3} battery={4}\r\n",
                groups.IndexOf(n.Group)+1, addresses.IndexOf(n.Mac)+1, n.Role,
                n.Online.HasValue ? n.Online.ToString() : "?", n.Level.HasValue ? n.Level.ToString() : "-");
        }
        return text.ToString();
    }
}
