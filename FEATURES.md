# SwitchMosaic - Feature Implementation Checklist

## Project Overview
**SwitchMosaic** is a custom-built desktop control interface (Stream Deck clone) created using WinUI 3 (.NET 8) running on a secondary 7-inch HDMI TFT display as a dedicated PC control panel.

**Goal:** Create a dynamic, customizable, touch-friendly command center that controls apps, audio, workflows, and system actions.

---

## ? IMPLEMENTED FEATURES

### ??? A. Dynamic App Shortcuts
- [x] **Shortcut Tiles Grid**
  - [x] App name storage
  - [x] Executable path storage
  - [x] Custom icon extraction (System.Drawing.Icon.ExtractAssociatedIcon)
  - [x] One-tap app launching
  - [x] Drag-and-drop reordering
  - [x] Inline name editing (click pencil button)
  
- [x] **Data Persistence**
  - [x] Save/load shortcuts to JSON (ShortcutModel.cs)
  - [x] Add/remove shortcuts via context menu (long-press/hold)
  - [x] Edit dialog with name, path, icon fields
  
- [x] **UI Responsiveness**
  - [x] ItemsControl binding to ObservableCollection
  - [x] Touch-friendly button sizing (96x96 tiles)
  - [x] Wrap grid layout for tiles

### ?? B. Vertical Volume Sliders & Audio Control
- [x] **System Master Volume**
  - [x] Global system volume slider (vertical, 0-100%)
  - [x] Volume display label (auto-updated percentage)
  - [x] Speaker mute button (toggles with icon change: &#xE767; / &#xE74F;)
  - [x] Media playback controls (Play/Pause, Next, Previous)
  
- [x] **LED Volume Indicator**
  - [x] 10 left & right LEDs aligned with slider
  - [x] LED thresholds: 10%, 20%, ..., 100%
  - [x] Color-coded feedback: White (10-50%), Green (60-70%), Yellow (80-90%), Red (100%)
  - [x] Brightness scaling with volume
  - [x] Audio peak pulsing animation
  
- [x] **Audio Session Management**
  - [x] Dynamic app-specific audio sessions detection
  - [x] Per-app volume sliders
  - [x] Per-app mute toggles
  - [x] Session refresh on demand
  
- [x] **Keyboard Shortcuts (Media Control)**
  - [x] Ctrl+Alt+P ? Play/Pause
  - [x] Ctrl+Alt+Right ? Next Track
  - [x] Ctrl+Alt+Left ? Previous Track

### ?? C. System Widgets Panel
- [x] **Real-time System Stats**
  - [x] Clock (auto-updating, 12-hour format)
  - [x] Date display
  - [x] Day of week
  - [x] CPU usage % (via GetSystemTimes API)
  - [x] RAM usage % (via GlobalMemoryStatusEx API)
  - [x] Fan speed RPM (via WMI Win32_Fan)
  
- [x] **UI Updates**
  - [x] Background sampling every 500ms
  - [x] EMA smoothing for stable readings
  - [x] Green text display (#FF00FF00)
  - [x] Bordered info blocks

### ??? D. UI/UX Enhancements
- [x] **Responsive Layout**
  - [x] 5-column grid design
  - [x] Auto-scaling elements
  - [x] Touch-friendly button sizing (70x70 media controls, 96x96 tiles)
  
- [x] **Visual Polish**
  - [x] Black background with MicaBackdrop
  - [x] Smooth animations for slider & LED updates
  - [x] Scale transforms on button hover/press
  - [x] Border-based styling for rounded rectangles
  
- [x] **Color Scheme**
  - [x] White circular media buttons
  - [x] Green audio button (#FF1DB954)
  - [x] Red, black, white app tile buttons
  - [x] Green system stats text
  - [x] LED gradient (white?green?yellow?red)

### ?? E. Data & Services Architecture
- [x] **Models**
  - [x] ShortcutModel (name, icon, executable path)
  
- [x] **ViewModels**
  - [x] MainViewModel (data binding, collection management)
  
- [x] **Services**
  - [x] SystemStatsService (CPU, RAM, Fan readings)
  - [x] AudioSessionService (volume, mute, session detection)

---

## ? PARTIALLY IMPLEMENTED / TODO

### ?? Lock Screen with Slide-to-Unlock
- [ ] Lock screen UI overlay
- [ ] Wallpaper background display
- [ ] Slide-up gesture detection
- [ ] Smooth unlock animation
- [ ] Lock state persistence

### ?? Long-Press Editing for Shortcuts (In Progress)
- [x] Hold detection (HoldingRoutedEventArgs)
- [x] Context menu (Edit/Remove options)
- [x] Edit dialog
- [ ] Visual feedback during hold (e.g., highlight/scale)

### ?? App-Specific Control Panels
- [ ] Discord panel (mute/deafen/status)
- [ ] Adobe Premiere Pro panel (play/pause/timeline)
- [ ] Spotify/Music panel (play/pause/skip)
- [ ] OBS panel (start/stop streaming)
- [ ] Generic fallback panel

### ??? Save/Load Profiles (Layouts)
- [ ] Multiple layout profiles
- [ ] "Gaming", "Editing", "Work" presets
- [ ] Profile save/load UI
- [ ] Quick switch buttons

---

## ?? PLANNED / NOT YET STARTED

### ?? Plugin/Extension Support
- [ ] Plugin discovery system
- [ ] Custom panel registration
- [ ] Third-party developer API

### ?? Phone-Like Widgets
- [ ] Weather widget
- [ ] Clock widget
- [ ] Mini music controller widget
- [ ] Calendar widget

### ?? Network-Based Control
- [ ] Phone app companion
- [ ] Remote control over local network
- [ ] Cloud sync (optional)

### ?? Advanced Features
- [ ] Macro recording
- [ ] Automation workflows
- [ ] Gesture support (swipe, long-press combinations)
- [ ] Haptic feedback (if display supports it)
- [ ] Multi-touch support

---

## ?? CURRENT FILE STRUCTURE

```
SwitchMosaic_new/
??? App.xaml / App.xaml.cs          # WinUI entry point
??? MainWindow.xaml / .cs           # Main UI & event handlers
??? Models/
?   ??? ShortcutModel.cs            # Shortcut data model
??? ViewModels/
?   ??? MainViewModel.cs            # MVVM ViewModel
??? Services/
?   ??? Audio/
?   ?   ??? AudioSessionService.cs  # Volume & session mgmt
?   ??? System/
?       ??? SystemStatsService.cs   # CPU, RAM, Fan readings
??? SwitchMosaic_new.csproj         # .NET 8 WinUI project
```

---

## ?? KNOWN ISSUES & LIMITATIONS

1. **Fan Speed Reading**
   - Only available on systems with WMI-enabled fan sensors
   - Shows "N/A" if unavailable (expected on many consumer PCs)

2. **Audio Session Detection**
   - Requires Windows 11+ CoreAudio APIs
   - Some apps may not register audio sessions

3. **Icon Extraction**
   - Uses System.Drawing for icon extraction
   - Some modern apps use custom icon formats (may fail gracefully)

4. **Touch Support**
   - Full touch support via native WinUI3 (press, hold, drag)
   - No multi-touch advanced gestures yet

---

## ?? STATISTICS

| Category | Count | Status |
|----------|-------|--------|
| **Implemented Features** | 8 | ? Complete |
| **Partial Features** | 2 | ? In Progress |
| **Planned Features** | 4 | ?? Not Started |
| **Total Code Files** | 6 | ? Active |
| **.NET Version** | 8 | ? Latest |
| **Framework** | WinUI 3 | ? Modern |

---

## ?? NEXT STEPS RECOMMENDED

1. **Complete Lock Screen** - Add security layer
2. **Add App-Specific Panels** - Start with Discord & OBS
3. **Profile Support** - Allow multiple layouts
4. **Plugin API** - Enable community extensions
5. **Gesture Support** - Swipe and multi-touch

---

**Last Updated:** 2025-01-XX
**Status:** Beta (Core Features Complete)
**Maintainer:** Kunal Mule

