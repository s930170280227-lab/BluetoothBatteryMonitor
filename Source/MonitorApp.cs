// Copyright (c) 2025-2026 cyu194
// SPDX-License-Identifier: MIT
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Json;
using System.Windows.Forms;
using Microsoft.Win32;

[assembly: AssemblyTitle("Easy BT battery")]
[assembly: AssemblyCompany("cyu194")]
[assembly: AssemblyCopyright("© 2025–2026 cyu194")]
[assembly: AssemblyProduct("Easy BT battery")]
[assembly: AssemblyDescription("Battery levels for Bluetooth devices in the Windows system tray")]


internal sealed class MonitorApp : IDisposable
{
    const string App = "BluetoothBatteryMonitor";
    const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    static readonly bool Store = String.Equals(Path.GetFileName(Application.ExecutablePath), "Easy BT battery.exe", StringComparison.OrdinalIgnoreCase);
    static readonly string Folder = Store ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "EasyBTbattery") : Application.StartupPath;
    static readonly string FileName = Path.Combine(Folder, "selected_devices.json");
    static readonly DataContractJsonSerializer Json = new DataContractJsonSerializer(typeof(string[]));
    static readonly bool Chinese = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "zh";
    static string T(string zh, string en) { return Chinese ? zh : en; }

    readonly NotifyIcon tray = new NotifyIcon();
    readonly ContextMenuStrip menu = new ContextMenuStrip();
    readonly Timer timer = new Timer { Interval = 60000 };
    readonly SortedSet<string> selected = new SortedSet<string>(StringComparer.Ordinal);
    Dictionary<string, Reading> rows;
    string error;
    int? lastLevel;

    internal static string[] Load(string path)
    {
        if (!File.Exists(path)) return new string[0];
        using (var stream = File.OpenRead(path)) {
            var names = Json.ReadObject(stream) as string[];
            if (names == null || names.Any(String.IsNullOrEmpty)) throw new InvalidDataException(path);
            return names;
        }
    }

    internal static void Save(string path, string[] names)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        string temp = path + ".tmp";
        try {
            using (var stream = File.Create(temp)) Json.WriteObject(stream, names);
            if (File.Exists(path)) File.Replace(temp, path, null);
            else File.Move(temp, path);
        } finally { if (File.Exists(temp)) File.Delete(temp); }
    }

    [DllImport("user32.dll")]
    static extern bool DestroyIcon(IntPtr icon);

    internal static Color BatteryColor(int? level)
    {
        if (!level.HasValue) return Color.Silver;
        return level > 60 ? Color.LimeGreen : level > 30 ? Color.Gold : Color.Red;
    }

    static Icon BatteryIcon(int? level)
    {
        using (var image = new Bitmap(64, 64))
        using (var g = Graphics.FromImage(image))
        using (var brush = new SolidBrush(BatteryColor(level)))
        using (var pen = new Pen(brush, 5)) {
            g.DrawRectangle(pen, 10, 11, 44, 49);
            g.FillRectangle(brush, 24, 2, 16, 8);
            if (!level.HasValue) g.DrawLine(pen, 22, 36, 42, 36);
            else {
                int h = 2 + level.Value * 39 / 100;
                g.FillRectangle(brush, 15, 56-h, 34, h);
            }
            IntPtr handle = image.GetHicon();
            try { return (Icon)Icon.FromHandle(handle).Clone(); }
            finally { DestroyIcon(handle); }
        }
    }

    internal static int? Average(IEnumerable<Reading> readings)
    {
        var levels = readings.Where(r => r.Valid.HasValue).Select(r => r.Valid.Value).ToArray();
        return levels.Length == 0 ? (int?)null : levels.Sum() / levels.Length;
    }

    internal static string Tooltip(IDictionary<string, Reading> devices, IEnumerable<string> names)
    {
        return String.Join("\n", names.Where(n => devices.ContainsKey(n) && devices[n].Valid.HasValue)
            .OrderBy(n => devices[n].Valid.Value).ThenBy(n => n, StringComparer.Ordinal)
            .Select(n => n.Replace('\n', ' ').Replace('\r', ' ') + "  " + devices[n].Valid.Value + "%"));
    }

    // .NET Framework NotifyIcon.Text accepts at most 63 UTF-16 code units.
    // Longer device lists get a non-activating popup so no percentages are lost.
    sealed class LongTip : Form
    {
        readonly Label label = new Label { AutoSize = true, UseMnemonic = false, Padding = new Padding(9, 6, 9, 6) };
        readonly Timer watch = new Timer { Interval = 100 };
        Rectangle hoverArea;

        protected override bool ShowWithoutActivation { get { return true; } }

        internal LongTip()
        {
            ShowInTaskbar = false;
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            TopMost = true;
            BackColor = SystemColors.Info;
            ForeColor = SystemColors.InfoText;
            Controls.Add(label);
            watch.Tick += delegate { if (!hoverArea.Contains(Cursor.Position)) Hide(); };
            VisibleChanged += delegate { watch.Enabled = Visible; };
        }

        internal void Display(string text)
        {
            Point p = Cursor.Position;
            var area = Screen.FromPoint(p).WorkingArea;
            hoverArea = new Rectangle(p.X - 12, p.Y - 12, 25, 25);
            if (Visible && label.Text == text) return;
            label.MaximumSize = new Size(Math.Min(area.Width, 520), 0);
            label.Text = text;
            ClientSize = label.PreferredSize;
            int y = p.Y - Height - 18;
            if (y < area.Top) y = p.Y + 24;
            Location = new Point(Math.Max(area.Left, Math.Min(p.X - Width/2, area.Right - Width)),
                Math.Max(area.Top, Math.Min(y, area.Bottom - Height)));
            Show();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) watch.Dispose();
            base.Dispose(disposing);
        }
    }

    LongTip longTip;
    string overflow;

    void SetTip(string text)
    {
        string next = text.Length > 63 ? text : null;
        if (next != overflow && longTip != null) longTip.Hide();
        overflow = next;
        tray.Text = overflow == null ? text : "";
    }

    void Refresh()
    {
        error = null;
        try { rows = Bluetooth.Scan(); }
        catch (System.ComponentModel.Win32Exception ex) {
            error = ex.Message;
            rows = new Dictionary<string, Reading>();
        }
        int? level = Average(rows.Where(p => selected.Contains(p.Key)).Select(p => p.Value));
        SetTip(Tooltip(rows, selected));
        if (tray.Icon == null || lastLevel != level) {
            var old = tray.Icon;
            tray.Icon = BatteryIcon(level);
            if (old != null) old.Dispose();
            lastLevel = level;
        }
    }

    string Status(string name)
    {
        Reading row;
        if (error != null) return T("讀取失敗", "Scan failed");
        if (!rows.TryGetValue(name, out row)) return T("找不到裝置", "Device not found");
        if (!row.Active) return T("已斷線", "Disconnected");
        if (row.Conflict) return T("同名裝置讀值衝突", "Conflicting readings");

        if (!row.Level.HasValue) return T("無電量資料", "No battery data");
        return row.Level + "%" + (row.Confirmed ? "" : T(" 連線狀態不明", " Connection unknown"));
    }

    void Toggle(string name)
    {
        var next = new SortedSet<string>(selected, StringComparer.Ordinal);
        if (!next.Add(name)) next.Remove(name);
        Save(FileName, next.ToArray());
        selected.Clear();
        selected.UnionWith(next);
        Refresh();
    }

    static ToolStripMenuItem Item(string text, Action action)
    {
        var item = new ToolStripMenuItem(text.Replace("&", "&&")) { Enabled = action != null };
        if (action != null) item.Click += delegate {
            try { action(); }
            catch (Exception ex) { MessageBox.Show(ex.Message, App); }
        };
        return item;
    }

    static ToolStripMenuItem Startup()
    {
        if (Store) return Item(T("Windows 啟動設定", "Windows startup settings"), () => Process.Start("ms-settings:startupapps"));
        string label = T("開機時啟動", "Start on Boot");
        try {
            bool enabled = Registry.GetValue(@"HKEY_CURRENT_USER\" + RunKey, App, null) != null;
            var item = Item(label, delegate {
                using (var key = Registry.CurrentUser.CreateSubKey(RunKey)) {
                    if (enabled) key.DeleteValue(App, false);
                    else key.SetValue(App, "\"" + Application.ExecutablePath + "\"");
                }
            });
            item.Checked = enabled;
            return item;
        } catch (UnauthorizedAccessException) { return Item(label, null); }
          catch (System.Security.SecurityException) { return Item(label, null); }
    }

    internal static string ReadNotice(string resource)
    {
        using (var input = typeof(MonitorApp).Assembly.GetManifestResourceStream(resource))
        using (var reader = new StreamReader(input)) return reader.ReadToEnd();
    }

    static void About()
    {
        using (var dialog = new Form())
        using (var text = new TextBox()) {
            dialog.Text = T("關於與授權", "About and licenses");
            dialog.StartPosition = FormStartPosition.CenterScreen;
            dialog.ClientSize = new Size(650, 460);
            dialog.MinimizeBox = false;
            text.Dock = DockStyle.Fill;
            text.Multiline = true;
            text.ReadOnly = true;
            text.ScrollBars = ScrollBars.Vertical;
            text.Font = SystemFonts.MessageBoxFont;
            text.Text = "Easy BT battery  " + Application.ProductVersion + "\r\n\r\n" +
                (ReadNotice("LICENSE") + "\n\n" + ReadNotice("NOTICE.txt")).Replace("\r\n", "\n").Replace("\n", "\r\n");
            text.SelectionStart = 0;
            dialog.Controls.Add(text);
            dialog.ShowDialog();
        }
    }

    void BuildMenu()
    {
        Refresh();
        while (menu.Items.Count > 0) menu.Items[0].Dispose();
        if (selected.Count == 0) menu.Items.Add(Item(T("請先勾選裝置", "Select a device first"), null));
        foreach (string name in selected) menu.Items.Add(Item(name + ": " + Status(name), null));
        if (error != null) menu.Items.Add(Item(T("查看錯誤", "Show error"), () => MessageBox.Show(error, App)));
        menu.Items.Add(new ToolStripSeparator());
        var list = new ToolStripMenuItem(T("顯示／隱藏裝置電量", "Show/Hide Device Battery"));
        foreach (string name in selected.Union(rows.Keys).OrderBy(n => n)) {
            string device = name;
            var item = Item(device, () => Toggle(device));
            item.Checked = selected.Contains(device);
            list.DropDownItems.Add(item);
        }
        if (!list.HasDropDownItems) list.DropDownItems.Add(Item(T("找不到裝置", "No devices"), null));
        menu.Items.Add(list);
        menu.Items.Add(Startup());
        menu.Items.Add(Item(T("關於與授權", "About and licenses"), About));
        if ((Control.ModifierKeys & Keys.Shift) != 0)
            menu.Items.Add(Item(T("複製匿名診斷資料", "Copy anonymous diagnostics"),
                () => Clipboard.SetText(Bluetooth.Report())));
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(Item(T("結束", "Exit"), Application.ExitThread));
    }

    public void Dispose()
    {
        timer.Dispose();
        if (longTip != null) longTip.Dispose();
        tray.Visible = false;
        var icon = tray.Icon;
        tray.Dispose();
        if (icon != null) icon.Dispose();
        menu.Dispose();
    }

    int Run(bool test)
    {
        selected.UnionWith(Load(FileName).Select(Bluetooth.Canonical));
        BuildMenu();
        menu.Opening += delegate(object sender, System.ComponentModel.CancelEventArgs e) {
            BuildMenu();
            e.Cancel = false;
        };
        tray.MouseMove += delegate {
            if (overflow == null || menu.Visible) return;
            if (longTip == null) longTip = new LongTip();
            longTip.Display(overflow);
        };
        tray.MouseDown += delegate { if (longTip != null) longTip.Hide(); };
        tray.ContextMenuStrip = menu;
        tray.Visible = true;
        timer.Tick += delegate { Refresh(); };
        timer.Start();
        if (test) {
            Application.DoEvents();
            BuildMenu();
            return tray.Visible && error == null && menu.Items.Count >= 6 ? 0 : 1;
        }
        Application.Run();
        return 0;
    }

    [STAThread]
    static int Main(string[] args)
    {
        bool test = args.Contains("--self-test");
        bool created;
        using (var mutex = new System.Threading.Mutex(false, test ? null : App + "_Mutex_SimpleLogic", out created)) {
            if (!created && !test) return 0;
            try {
                Application.EnableVisualStyles();
                using (var app = new MonitorApp()) return app.Run(test);
            } catch (Exception ex) {
                if (!test) MessageBox.Show(ex.Message, App);
                return 1;
            }
        }
    }
}
