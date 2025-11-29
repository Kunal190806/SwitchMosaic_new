using System;
using System.ComponentModel;
using System.IO;
using System.Threading.Tasks;
using Microsoft.UI.Xaml.Media.Imaging;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Drawing;
using System.Drawing.Imaging;

namespace SwitchMosaic_new.Models
{
    public class ShortcutModel : INotifyPropertyChanged
    {
        private string _name = "";
        private string _exePath = "";
        private string? _iconPath;
        private BitmapImage? _iconImage;

        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(nameof(Name)); }
        }

        public string ExePath
        {
            get => _exePath;
            set { _exePath = value; OnPropertyChanged(nameof(ExePath)); }
        }

        // Optional path to an explicit icon file
        public string? IconPath
        {
            get => _iconPath;
            set { _iconPath = value; OnPropertyChanged(nameof(IconPath)); }
        }

        // BitmapImage suitable for binding to an Image control
        public BitmapImage? IconImage
        {
            get => _iconImage;
            private set { _iconImage = value; OnPropertyChanged(nameof(IconImage)); }
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged(string propName) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));

        // Try loading the icon. If IconPath is set and points to a file, use it. Otherwise extract associated icon from ExePath.
        public async Task LoadIconAsync()
        {
            try
            {
                if (!string.IsNullOrEmpty(IconPath) && File.Exists(IconPath))
                {
                    var img = new BitmapImage(new Uri(PathToFileUri(IconPath)));
                    IconImage = img;
                    return;
                }

                if (!string.IsNullOrEmpty(ExePath) && File.Exists(ExePath))
                {
                    // Use System.Drawing to extract icon and convert to BitmapImage via memory stream
                    using Icon sysIcon = Icon.ExtractAssociatedIcon(ExePath) ?? SystemIcons.Application;
                    using var bmp = sysIcon.ToBitmap();
                    using var ms = new MemoryStream();
                    bmp.Save(ms, ImageFormat.Png);
                    ms.Position = 0;

                    var ras = ms.AsRandomAccessStream();
                    var bi = new BitmapImage();
                    await bi.SetSourceAsync(ras);
                    IconImage = bi;
                    return;
                }

                // Fallback: null. UI should show placeholder
                IconImage = null;
            }
            catch
            {
                // Swallow errors to avoid crashing UI; leave IconImage null
                IconImage = null;
            }
        }

        private static string PathToFileUri(string filePath)
        {
            // Ensure absolute path
            var full = Path.GetFullPath(filePath);
            return new Uri(full).AbsoluteUri; // file:///...
        }
    }
}
