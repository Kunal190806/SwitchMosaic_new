using System.Collections.ObjectModel;
using System.Threading.Tasks;
using SwitchMosaic_new.Models;
using System.IO;
using System.Text.Json;
using System.Linq;
using System;
using SwitchMosaic_new.Services.Audio;

namespace SwitchMosaic_new.ViewModels
{
    public class MainViewModel
    {
        public ObservableCollection<ShortcutModel> Shortcuts { get; } = new();

        private readonly string _dataPath;

        public AudioSessionService AudioService { get; private set; }

        public MainViewModel()
        {
            var folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "SwitchMosaic_new");
            Directory.CreateDirectory(folder);
            _dataPath = Path.Combine(folder, "shortcuts.json");

            AudioService = new AudioSessionService();

            // Load saved shortcuts or fall back to defaults
            _ = LoadAsync();
        }

        public async Task LoadAsync()
        {
            if (File.Exists(_dataPath))
            {
                try
                {
                    var txt = await File.ReadAllTextAsync(_dataPath);
                    var list = JsonSerializer.Deserialize<ShortcutDto[]>(txt);
                    if (list != null)
                    {
                        Shortcuts.Clear();
                        foreach (var d in list)
                        {
                            Shortcuts.Add(new ShortcutModel { Name = d.Name ?? "", ExePath = d.ExePath ?? "", IconPath = d.IconPath });
                        }

                        await LoadAllIconsAsync();
                        return;
                    }
                }
                catch
                {
                    // ignore and fall back to defaults
                }
            }

            // Defaults
            Shortcuts.Clear();
            Shortcuts.Add(new ShortcutModel { Name = "Notepad", ExePath = "C:\\Windows\\notepad.exe" });
            Shortcuts.Add(new ShortcutModel { Name = "Calculator", ExePath = "C:\\Windows\\System32\\calc.exe" });
            Shortcuts.Add(new ShortcutModel { Name = "Paint", ExePath = "C:\\Windows\\System32\\mspaint.exe" });

            await LoadAllIconsAsync();
            await SaveAsync();
        }

        public async Task SaveAsync()
        {
            try
            {
                var dto = Shortcuts.Select(s => new ShortcutDto { Name = s.Name, ExePath = s.ExePath, IconPath = s.IconPath }).ToArray();
                var opts = new JsonSerializerOptions { WriteIndented = true };
                var txt = JsonSerializer.Serialize(dto, opts);
                await File.WriteAllTextAsync(_dataPath, txt);
            }
            catch
            {
                // ignore write errors for now
            }
        }

        public void AddShortcut(ShortcutModel s)
        {
            Shortcuts.Add(s);
        }

        public void RemoveShortcut(ShortcutModel s)
        {
            Shortcuts.Remove(s);
        }

        private async Task LoadAllIconsAsync()
        {
            foreach (var s in Shortcuts)
            {
                await s.LoadIconAsync();
            }
        }

        private class ShortcutDto
        {
            public string? Name { get; set; }
            public string? ExePath { get; set; }
            public string? IconPath { get; set; }
        }
    }
}
