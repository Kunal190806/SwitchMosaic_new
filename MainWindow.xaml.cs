using System;
using System.Diagnostics;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using SwitchMosaic_new.Models;
using SwitchMosaic_new.ViewModels;
using System.Threading.Tasks;
using SwitchMosaic_new.Services.Audio;
using Microsoft.UI.Xaml.Controls.Primitives;
using System.Threading;
using Microsoft.UI.Xaml.Shapes;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using SwitchMosaic_new.Services.System;
using System.Linq;
using Windows.Media.Control;
using Microsoft.UI.Xaml.Hosting;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.System;
using System.Collections.ObjectModel;
using System.Collections.Generic;

namespace SwitchMosaic_new
{
    public sealed partial class MainWindow : Window
    {
        private readonly MainViewModel _vm;
        private readonly Timer _uiTimer;
        private readonly Random _rand = new();
        private readonly SystemStatsService _stats;

        public MainWindow()
        {
            // Initialize view model before component initialization
            _vm = new MainViewModel();

            InitializeComponent();
            RootGrid.DataContext = _vm;

            // add keyboard accelerators to RootGrid
            try
            {
                var kaPlay = new KeyboardAccelerator { Key = VirtualKey.P, Modifiers = VirtualKeyModifiers.Control | VirtualKeyModifiers.Menu };
                kaPlay.Invoked += OnPlayPauseAcceleratorInvoked;
                RootGrid.KeyboardAccelerators.Add(kaPlay);

                var kaNext = new KeyboardAccelerator { Key = VirtualKey.Right, Modifiers = VirtualKeyModifiers.Control | VirtualKeyModifiers.Menu };
                kaNext.Invoked += OnNextAcceleratorInvoked;
                RootGrid.KeyboardAccelerators.Add(kaNext);

                var kaPrev = new KeyboardAccelerator { Key = VirtualKey.Left, Modifiers = VirtualKeyModifiers.Control | VirtualKeyModifiers.Menu };
                kaPrev.Invoked += OnPrevAcceleratorInvoked;
                RootGrid.KeyboardAccelerators.Add(kaPrev);
            }
            catch { }

            // Register loaded handler on RootGrid
            RootGrid.Loaded += MainWindow_Loaded;
            _vm.AudioService.MasterVolumeChanged += AudioService_MasterVolumeChanged;
            _vm.AudioService.MasterPeakChanged += AudioService_MasterPeakChanged;

            _stats = new SystemStatsService();
            // UI timer for clock and real stats
            _uiTimer = new Timer(_ => UpdateUiStats(), null, 500, 1000);
        }

        private Windows.UI.Color GetLedBaseColor(int index)
        {
            // index 0 is bottom, 9 is top
            // mapping: 0-4 white, 5-6 green, 7-8 yellow, 9 red
            if (index <= 4) return Windows.UI.Color.FromArgb(255, 255, 255, 255);
            if (index <= 6) return Windows.UI.Color.FromArgb(255, 0, 200, 0);
            if (index <= 8) return Windows.UI.Color.FromArgb(255, 255, 200, 0);
            return Windows.UI.Color.FromArgb(255, 255, 0, 0);
        }

        private void UpdateUiStats()
        {
            try
            {
                var q = this.DispatcherQueue;
                if (q != null)
                {
                    q.TryEnqueue(() =>
                    {
                        var now = DateTime.Now;
                        var clock = RootGrid.FindName("ClockText") as TextBlock;
                        var date = RootGrid.FindName("DateText") as TextBlock;
                        var day = RootGrid.FindName("DayText") as TextBlock;
                        var cpu = RootGrid.FindName("CpuText") as TextBlock;
                        var ram = RootGrid.FindName("RamText") as TextBlock;
                        var fan = RootGrid.FindName("FanText") as TextBlock;

                        if (clock != null) clock.Text = now.ToString("h:mm tt");
                        if (date != null) date.Text = now.ToString("dd/MM/yyyy");
                        if (day != null) day.Text = now.ToString("dddd");

                        try
                        {
                            var cpuVal = Math.Round(_stats.GetCpuUsage(), 1);
                            if (cpu != null)
                                cpu.Text = $"{cpuVal}%";
                        }
                        catch { }

                        try
                        {
                            var ramVal = Math.Round(_stats.GetRamUsagePercent(), 1);
                            if (ram != null)
                                ram.Text = $"{ramVal}%";
                        }
                        catch { }

                        try
                        {
                            var fanVal = _stats.GetFanSpeedRpm();
                            if (fan != null)
                                fan.Text = fanVal.HasValue ? $"{fanVal.Value} RPM" : "N/A";
                        }
                        catch { }
                    });
                }
            }
            catch { }
        }

        private void AudioService_MasterVolumeChanged(float volume, bool muted)
        {
            // volume from audio service is 0..1; convert to 0..100
            var percent = (int)Math.Round(volume * 100);
            try
            {
                var q = this.DispatcherQueue;
                if (q != null)
                {
                    q.TryEnqueue(() =>
                    {
                        try
                        {
                            var centerSlider = RootGrid.FindName("CenterVolumeSlider") as Slider;
                            if (centerSlider != null) centerSlider.Value = percent;

                            UpdateLeds(percent);
                            UpdateSpeakerIcon();
                        }
                        catch { }
                    });
                }
            }
            catch { }
        }

        private void AudioService_MasterPeakChanged(float peak)
        {
            // peak 0..1
            var q = this.DispatcherQueue;
            if (q == null) return;
            q.TryEnqueue(() =>
            {
                // If peak above threshold, pulse the lit LEDs
                if (peak > 0.02f)
                {
                    PulseLitLeds(peak);
                }
            });
        }

        private void PulseLitLeds(float peak)
        {
            // pulse magnitude based on peak (0..1) mapped to opacity multiplier
            double pulseTo = 1.0 + (peak * 0.6); // up to 1.6
            var sb = new Storyboard();

            for (int i = 0; i < 10; i++)
            {
                var l = RootGrid.FindName($"LedL{i}") as Ellipse;
                var r = RootGrid.FindName($"LedR{i}") as Ellipse;
                if (l != null && l.Opacity > 0.5)
                {
                    var a1 = new DoubleAnimation { To = pulseTo, Duration = TimeSpan.FromMilliseconds(120), EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut } };
                    var a2 = new DoubleAnimation { To = 1.0, BeginTime = TimeSpan.FromMilliseconds(120), Duration = TimeSpan.FromMilliseconds(220), EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseIn } };

                    sb.Children.Add(a1);
                    sb.Children.Add(a2);

                    // ensure transform exists
                    if (l.RenderTransform == null || !(l.RenderTransform is ScaleTransform))
                    {
                        l.RenderTransformOrigin = new Windows.Foundation.Point(0.5, 0.5);
                        l.RenderTransform = new ScaleTransform { ScaleX = 1, ScaleY = 1 };
                    }

                    Storyboard.SetTarget(a1, l);
                    Storyboard.SetTargetProperty(a1, "RenderTransform.ScaleX");
                    Storyboard.SetTarget(a2, l);
                    Storyboard.SetTargetProperty(a2, "RenderTransform.ScaleX");
                }
                if (r != null && r.Opacity > 0.5)
                {
                    var a1 = new DoubleAnimation { To = pulseTo, Duration = TimeSpan.FromMilliseconds(120), EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut } };
                    var a2 = new DoubleAnimation { To = 1.0, BeginTime = TimeSpan.FromMilliseconds(120), Duration = TimeSpan.FromMilliseconds(220), EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseIn } };

                    sb.Children.Add(a1);
                    sb.Children.Add(a2);

                    if (r.RenderTransform == null || !(r.RenderTransform is ScaleTransform))
                    {
                        r.RenderTransformOrigin = new Windows.Foundation.Point(0.5, 0.5);
                        r.RenderTransform = new ScaleTransform { ScaleX = 1, ScaleY = 1 };
                    }

                    Storyboard.SetTarget(a1, r);
                    Storyboard.SetTargetProperty(a1, "RenderTransform.ScaleX");
                    Storyboard.SetTarget(a2, r);
                    Storyboard.SetTargetProperty(a2, "RenderTransform.ScaleX");
                }
            }

            try { sb.Begin(); } catch { }
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                var masterSlider = RootGrid.FindName("MasterSlider") as Slider;
                var masterMute = RootGrid.FindName("MasterMuteToggle") as ToggleButton;
                var centerSlider = RootGrid.FindName("CenterVolumeSlider") as Slider;
                var centerLabel = RootGrid.FindName("CenterVolumeLabel") as TextBlock;

                if (masterSlider != null) masterSlider.Value = _vm.AudioService.GetMasterVolume() * 100f;
                if (masterMute != null) masterMute.IsChecked = _vm.AudioService.GetMasterMute();
                if (centerSlider != null)
                {
                    centerSlider.Value = _vm.AudioService.GetMasterVolume() * 100f;
                    if (centerLabel != null) centerLabel.Text = ((int)centerSlider.Value) + "%";
                    // ensure LED brushes are initialized
                    InitializeLedBrushes();
                    UpdateLeds(centerSlider.Value);
                }
            }
            catch { }
        }

        private void InitializeLedBrushes()
        {
            for (int i = 0; i < 10; i++)
            {
                var l = RootGrid.FindName($"LedL{i}") as Ellipse;
                var r = RootGrid.FindName($"LedR{i}") as Ellipse;
                var baseColor = GetLedBaseColor(i);
                var offColor = Windows.UI.Color.FromArgb(80, baseColor.R, baseColor.G, baseColor.B); // dimmed

                if (l != null)
                {
                    l.Fill = new SolidColorBrush(offColor);
                    l.Opacity = 0.25;
                }
                if (r != null)
                {
                    r.Fill = new SolidColorBrush(offColor);
                    r.Opacity = 0.25;
                }
            }
        }

        private void OnLaunchShortcutClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button b && b.DataContext is ShortcutModel s)
            {
                try
                {
                    if (!string.IsNullOrEmpty(s.ExePath))
                    {
                        Process.Start(new ProcessStartInfo(s.ExePath) { UseShellExecute = true });
                    }
                }
                catch
                {
                    // ignore errors for now; in production show a message
                }
            }
        }

        private void OnShortcutHolding(object sender, HoldingRoutedEventArgs e)
        {
            if (sender is Button b && b.DataContext is ShortcutModel s)
            {
                var menu = new MenuFlyout();
                var edit = new MenuFlyoutItem { Text = "Edit" };
                edit.Click += async (snder, args) => await ShowEditDialogAsync(s);
                var remove = new MenuFlyoutItem { Text = "Remove" };
                remove.Click += async (snder, args) => { _vm.RemoveShortcut(s); await _vm.SaveAsync(); };
                menu.Items.Add(edit);
                menu.Items.Add(remove);
                menu.ShowAt(b);
            }
        }

        private async Task ShowEditDialogAsync(ShortcutModel s)
        {
            var dialog = new ContentDialog
            {
                Title = "Edit Shortcut",
                PrimaryButtonText = "Save",
                CloseButtonText = "Cancel",
            };

            var nameBox = new TextBox { Text = s.Name, Header = "Name" };
            var exeBox = new TextBox { Text = s.ExePath, Header = "Executable Path" };
            var iconBox = new TextBox { Text = s.IconPath, Header = "Icon Path (optional)" };

            var panel = new StackPanel { Spacing = 8 };
            panel.Children.Add(nameBox);
            panel.Children.Add(exeBox);
            panel.Children.Add(iconBox);

            dialog.Content = panel;

            var result = await dialog.ShowAsync();
            if (result == ContentDialogResult.Primary)
            {
                s.Name = nameBox.Text ?? "";
                s.ExePath = exeBox.Text ?? "";
                s.IconPath = iconBox.Text;
                await s.LoadIconAsync();
                await _vm.SaveAsync();
            }
        }

        private void OnRefreshAudioSessions(object sender, RoutedEventArgs e)
        {
            _vm.AudioService.RefreshSessions();
            // update master controls too
            try
            {
                var masterSlider = RootGrid.FindName("MasterSlider") as Slider;
                var masterMute = RootGrid.FindName("MasterMuteToggle") as ToggleButton;
                if (masterSlider != null) masterSlider.Value = _vm.AudioService.GetMasterVolume();
                if (masterMute != null) masterMute.IsChecked = _vm.AudioService.GetMasterMute();
            }
            catch { }
        }

        private void OnSessionSliderValueChanged(object sender, RangeBaseValueChangedEventArgs e)
        {
            if (sender is Slider s && s.DataContext is AudioSessionInfo info)
            {
                _vm.AudioService.SetSessionVolume(info.ProcessId, (float)e.NewValue);
            }
        }

        private void OnSessionMuteToggled(object sender, RoutedEventArgs e)
        {
            if (sender is ToggleButton tb && tb.DataContext is AudioSessionInfo info)
            {
                var isMuted = tb.IsChecked == true;
                _vm.AudioService.SetSessionMute(info.ProcessId, isMuted);
            }
        }

        private void OnMasterSliderValueChanged(object sender, RangeBaseValueChangedEventArgs e)
        {
            try
            {
                _vm.AudioService.SetMasterVolume((float)e.NewValue);
                var centerSlider = RootGrid.FindName("CenterVolumeSlider") as Slider;
                if (centerSlider != null) centerSlider.Value = e.NewValue;
                UpdateLeds(e.NewValue);
            }
            catch { }
        }

        private void OnMasterMuteToggled(object sender, RoutedEventArgs e)
        {
            try
            {
                var masterMute = RootGrid.FindName("MasterMuteToggle") as ToggleButton;
                var isMuted = masterMute?.IsChecked == true;
                _vm.AudioService.SetMasterMute(isMuted);
            }
            catch { }
        }

        private void OnCenterSliderValueChanged(object sender, RangeBaseValueChangedEventArgs e)
        {
            try
            {
                var percent = (int)Math.Round(e.NewValue);
                var centerLabel = RootGrid.FindName("CenterVolumeLabel") as TextBlock;
                if (centerLabel != null) centerLabel.Text = percent + "%";

                // set master volume (service takes 0..1)
                _vm.AudioService.SetMasterVolume((float)(percent / 100.0));

                // keep master slider in sync if present
                var masterSlider = RootGrid.FindName("MasterSlider") as Slider;
                if (masterSlider != null) masterSlider.Value = percent;

                UpdateLeds(percent);
            }
            catch { }
        }

        private void UpdateLeds(double percent)
        {
            // LEDs correspond to 10%,20%,...100%
            for (int i = 0; i < 10; i++)
            {
                var threshold = (i + 1) * 10; // 10,20,...100
                var l = RootGrid.FindName($"LedL{i}") as Ellipse;
                var r = RootGrid.FindName($"LedR{i}") as Ellipse;
                bool on = percent >= threshold;

                double brightness = on ? (0.5 + ((percent / 100.0) * 0.5)) : 0.25;
                UpdateLedColor(l, i, percent, on, brightness);
                UpdateLedColor(r, i, percent, on, brightness);
            }

            // update label
            var centerLabel = RootGrid.FindName("CenterVolumeLabel") as TextBlock;
            if (centerLabel != null) centerLabel.Text = ((int)percent) + "%";
        }

        private void UpdateLedColor(Ellipse? e, int index, double percent, bool on, double brightness)
        {
            if (e == null) return;

            var baseColor = GetLedBaseColor(index);
            if (e.Fill is SolidColorBrush scb)
            {
                scb.Color = baseColor;
            }
            else
            {
                e.Fill = new SolidColorBrush(baseColor);
            }

            var targetOpacity = on ? Math.Min(1.0, brightness) : 0.15;
            var anim = new DoubleAnimation
            {
                To = targetOpacity,
                Duration = TimeSpan.FromMilliseconds(180),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseInOut }
            };

            var sb = new Storyboard();
            sb.Children.Add(anim);
            Storyboard.SetTarget(anim, e);
            Storyboard.SetTargetProperty(anim, "Opacity");
            sb.Begin();
        }

        private async void OnMediaPlayPauseClick(object sender, RoutedEventArgs e)
        {
            try
            {
                var mgr = await GlobalSystemMediaTransportControlsSessionManager.RequestAsync();
                var session = mgr.GetCurrentSession() ?? mgr.GetSessions().FirstOrDefault();
                if (session != null)
                {
                    var status = session.GetPlaybackInfo()?.PlaybackStatus;
                    if (status == GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing)
                    {
                        await session.TryPauseAsync();
                    }
                    else
                    {
                        await session.TryPlayAsync();
                    }
                }
            }
            catch { }
        }

        private async void OnMediaNextClick(object sender, RoutedEventArgs e)
        {
            try
            {
                var mgr = await GlobalSystemMediaTransportControlsSessionManager.RequestAsync();
                var session = mgr.GetCurrentSession() ?? mgr.GetSessions().FirstOrDefault();
                if (session != null)
                {
                    await session.TrySkipNextAsync();
                }
            }
            catch { }
        }

        private async void OnMediaPrevClick(object sender, RoutedEventArgs e)
        {
            try
            {
                var mgr = await GlobalSystemMediaTransportControlsSessionManager.RequestAsync();
                var session = mgr.GetCurrentSession() ?? mgr.GetSessions().FirstOrDefault();
                if (session != null)
                {
                    await session.TrySkipPreviousAsync();
                }
            }
            catch { }
        }

        private void OnPlayPauseAcceleratorInvoked(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
        {
            OnMediaPlayPauseClick(this, null);
            args.Handled = true;
        }

        private void OnNextAcceleratorInvoked(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
        {
            OnMediaNextClick(this, null);
            args.Handled = true;
        }

        private void OnPrevAcceleratorInvoked(KeyboardAccelerator sender, KeyboardAcceleratorInvokedEventArgs args)
        {
            OnMediaPrevClick(this, null);
            args.Handled = true;
        }

        private void OnTileButtonClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button b && b.DataContext is ShortcutModel s)
            {
                try { Process.Start(new ProcessStartInfo(s.ExePath) { UseShellExecute = true }); } catch { }
            }
        }

        private void OnTileItemClick(object sender, ItemClickEventArgs e)
        {
            if (e.ClickedItem is ShortcutModel s)
            {
                try { Process.Start(new ProcessStartInfo(s.ExePath) { UseShellExecute = true }); } catch { }
            }
        }

        private void OnTileEditToggleClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button b)
            {
                // find parent DataTemplate root
                var container = VisualTreeHelper.GetParent(b) as FrameworkElement;
                while (container != null && !(container.DataContext is ShortcutModel))
                    container = VisualTreeHelper.GetParent(container) as FrameworkElement;
                if (container == null) return;

                var tb = container.FindName("NameText") as TextBlock;
                var edit = container.FindName("NameEditBox") as TextBox;
                if (tb != null && edit != null)
                {
                    if (edit.Visibility == Visibility.Collapsed)
                    {
                        tb.Visibility = Visibility.Collapsed;
                        edit.Visibility = Visibility.Visible;
                        edit.Focus(FocusState.Programmatic);
                        edit.SelectAll();
                    }
                    else
                    {
                        edit.Visibility = Visibility.Collapsed;
                        tb.Visibility = Visibility.Visible;
                    }
                }
            }
        }

        private void OnLeftShortcutItemClick(object sender, ItemClickEventArgs e)
        {
            if (e.ClickedItem is ShortcutModel s)
            {
                try { Process.Start(new ProcessStartInfo(s.ExePath) { UseShellExecute = true }); } catch { }
            }
        }

        private void OnLeftShortcutButtonClick(object sender, RoutedEventArgs e)
        {
            if (sender is Button b && b.DataContext is ShortcutModel s)
            {
                try { Process.Start(new ProcessStartInfo(s.ExePath) { UseShellExecute = true }); } catch { }
            }
        }

        private async void OnShortcutsReordered(object sender, DragItemsCompletedEventArgs e)
        {
            // Persist new order
            try
            {
                await _vm.SaveAsync();
            }
            catch { }
        }

        private async void OnNameEditBoxKeyDown(object sender, KeyRoutedEventArgs e)
        {
            if (e.Key == VirtualKey.Enter && sender is TextBox tb)
            {
                tb.Visibility = Visibility.Collapsed;
                var parent = tb.Parent as FrameworkElement;
                var container = parent?.Parent as FrameworkElement;
                var nameText = container?.FindName("NameText") as TextBlock;
                if (nameText != null) nameText.Visibility = Visibility.Visible;
                await _vm.SaveAsync();
            }
        }

        private async void OnNameEditBoxLostFocus(object sender, RoutedEventArgs e)
        {
            if (sender is TextBox tb)
            {
                tb.Visibility = Visibility.Collapsed;
                var parent = tb.Parent as FrameworkElement;
                var container = parent?.Parent as FrameworkElement;
                var nameText = container?.FindName("NameText") as TextBlock;
                if (nameText != null) nameText.Visibility = Visibility.Visible;
                await _vm.SaveAsync();
            }
        }

        private async void OnSpeakerMuteClick(object sender, RoutedEventArgs e)
        {
            try
            {
                // Toggle mute state
                bool currentMute = _vm.AudioService.GetMasterMute();
                _vm.AudioService.SetMasterMute(!currentMute);
                
                // Update icon based on mute state
                UpdateSpeakerIcon();
            }
            catch { }
        }

        private void UpdateSpeakerIcon()
        {
            try
            {
                var speakerIcon = RootGrid.FindName("SpeakerIcon") as FontIcon;
                bool isMuted = _vm.AudioService.GetMasterMute();
                
                if (speakerIcon != null)
                {
                    // Muted speaker icon: &#xE74F;  Unmuted speaker icon: &#xE767;
                    speakerIcon.Glyph = isMuted ? "\uE74F" : "\uE767";
                }
            }
            catch { }
        }
    }
}
