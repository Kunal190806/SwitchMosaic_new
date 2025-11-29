# MainWindow.xaml - RESTORE THIS FILE

This is the complete XAML content that should be in `MainWindow.xaml`. 
Copy and paste this entire content into the empty MainWindow.xaml file.

```xml
<?xml version="1.0" encoding="utf-8"?>
<Window
    x:Class="SwitchMosaic_new.MainWindow"
    xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
    xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
    xmlns:d="http://schemas.microsoft.com/expression/blend/2008"
    xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
    xmlns:local="using:SwitchMosaic_new"
    mc:Ignorable="d"
    Title="SwitchMosaic">

    <Window.SystemBackdrop>
        <MicaBackdrop />
    </Window.SystemBackdrop>

    <Grid x:Name="RootGrid" Padding="20" Background="Black">
        <Grid.Resources>
            <Style x:Key="CircularButtonStyle" TargetType="Button">
                <Setter Property="Width" Value="70"/>
                <Setter Property="Height" Value="70"/>
                <Setter Property="Margin" Value="0,15"/>
                <Setter Property="Padding" Value="0"/>
                <Setter Property="Template">
                    <Setter.Value>
                        <ControlTemplate TargetType="Button">
                            <Grid>
                                <Ellipse Fill="White"/>
                                <ContentPresenter HorizontalAlignment="Center" VerticalAlignment="Center" Foreground="Black"/>
                            </Grid>
                        </ControlTemplate>
                    </Setter.Value>
                </Setter>
            </Style>

            <Style x:Key="RoundedAppButtonStyle" TargetType="Button">
                <Setter Property="Height" Value="70"/>
                <Setter Property="Margin" Value="0,15"/>
                <Setter Property="HorizontalAlignment" Value="Stretch"/>
                <Setter Property="Template">
                    <Setter.Value>
                        <ControlTemplate TargetType="Button">
                            <Border Background="{TemplateBinding Background}" CornerRadius="15">
                                <ContentPresenter HorizontalAlignment="Center" VerticalAlignment="Center"/>
                            </Border>
                        </ControlTemplate>
                    </Setter.Value>
                </Setter>
            </Style>

            <Style x:Key="InfoBlockBorderStyle" TargetType="Border">
                <Setter Property="BorderBrush" Value="White"/>
                <Setter Property="BorderThickness" Value="3"/>
                <Setter Property="CornerRadius" Value="15"/>
                <Setter Property="Margin" Value="0,15"/>
                <Setter Property="Padding" Value="10"/>
                <Setter Property="Background" Value="Black"/>
            </Style>

            <Style x:Key="InfoTextStyle" TargetType="TextBlock">
                <Setter Property="Foreground" Value="White"/>
                <Setter Property="FontSize" Value="18"/>
                <Setter Property="FontWeight" Value="Bold"/>
                <Setter Property="HorizontalAlignment" Value="Center"/>
            </Style>
        </Grid.Resources>

        <Grid.ColumnDefinitions>
            <ColumnDefinition Width="*"/>
            <ColumnDefinition Width="*"/>
            <ColumnDefinition Width="Auto"/>
            <ColumnDefinition Width="*"/>
            <ColumnDefinition Width="*"/>
        </Grid.ColumnDefinitions>

        <Border Grid.Column="0" Margin="5" BorderBrush="#FF7F00FF" BorderThickness="3" CornerRadius="5">
            <StackPanel VerticalAlignment="Center">
                <ItemsControl ItemsSource="{Binding Shortcuts}">
                    <ItemsControl.ItemsPanel>
                        <ItemsPanelTemplate>
                            <StackPanel Orientation="Vertical"/>
                        </ItemsPanelTemplate>
                    </ItemsControl.ItemsPanel>
                    <ItemsControl.ItemTemplate>
                        <DataTemplate x:DataType="models:ShortcutModel" xmlns:models="using:SwitchMosaic_new.Models">
                            <Button Style="{StaticResource CircularButtonStyle}" Click="OnLaunchShortcutClick" Holding="OnShortcutHolding">
                                <Image Source="{Binding IconImage}" Width="32" Height="32"/>
                            </Button>
                        </DataTemplate>
                    </ItemsControl.ItemTemplate>
                </ItemsControl>
            </StackPanel>
        </Border>

        <StackPanel Grid.Column="1" Margin="15,0" VerticalAlignment="Center">
            <Button Style="{StaticResource CircularButtonStyle}" Click="OnMediaPrevClick">
                <FontIcon FontFamily="Segoe MDL2 Assets" Glyph="&#xE720;" FontSize="32"/>
            </Button>
            <Button Style="{StaticResource CircularButtonStyle}" Click="OnMediaPlayPauseClick">
                <FontIcon FontFamily="Segoe MDL2 Assets" Glyph="&#xE7F6;" FontSize="32"/>
            </Button>
            <Button Style="{StaticResource CircularButtonStyle}" Click="OnMediaNextClick">
                <FontIcon FontFamily="Segoe MDL2 Assets" Glyph="&#xE72D;" FontSize="32"/>
            </Button>
            <Button Background="#FF1DB954" Style="{StaticResource RoundedAppButtonStyle}">
                <SymbolIcon Symbol="Audio" Foreground="White"/>
            </Button>
        </StackPanel>

        <Grid Grid.Column="2" Margin="15,0">
            <Grid.RowDefinitions>
                <RowDefinition Height="*"/>
                <RowDefinition Height="Auto"/>
            </Grid.RowDefinitions>

            <Border Grid.Row="0" Background="#FF111111" CornerRadius="10" Padding="10,20" Margin="0,15">
                <Grid>
                    <Grid.ColumnDefinitions>
                        <ColumnDefinition Width="Auto"/>
                        <ColumnDefinition Width="Auto"/>
                        <ColumnDefinition Width="Auto"/>
                    </Grid.ColumnDefinitions>

                    <Grid Grid.Column="0" VerticalAlignment="Center" Margin="6,0" Height="{Binding ElementName=CenterVolumeSlider, Path=ActualHeight}">
                        <Grid.RowDefinitions>
                            <RowDefinition Height="*"/><RowDefinition Height="*"/><RowDefinition Height="*"/><RowDefinition Height="*"/><RowDefinition Height="*"/>
                            <RowDefinition Height="*"/><RowDefinition Height="*"/><RowDefinition Height="*"/><RowDefinition Height="*"/><RowDefinition Height="*"/>
                        </Grid.RowDefinitions>
                        <Ellipse x:Name="LedL9" Grid.Row="0" Width="14" Height="14" VerticalAlignment="Center" HorizontalAlignment="Center"/>
                        <Ellipse x:Name="LedL8" Grid.Row="1" Width="14" Height="14" VerticalAlignment="Center" HorizontalAlignment="Center"/>
                        <Ellipse x:Name="LedL7" Grid.Row="2" Width="14" Height="14" VerticalAlignment="Center" HorizontalAlignment="Center"/>
                        <Ellipse x:Name="LedL6" Grid.Row="3" Width="14" Height="14" VerticalAlignment="Center" HorizontalAlignment="Center"/>
                        <Ellipse x:Name="LedL5" Grid.Row="4" Width="14" Height="14" VerticalAlignment="Center" HorizontalAlignment="Center"/>
                        <Ellipse x:Name="LedL4" Grid.Row="5" Width="14" Height="14" VerticalAlignment="Center" HorizontalAlignment="Center"/>
                        <Ellipse x:Name="LedL3" Grid.Row="6" Width="14" Height="14" VerticalAlignment="Center" HorizontalAlignment="Center"/>
                        <Ellipse x:Name="LedL2" Grid.Row="7" Width="14" Height="14" VerticalAlignment="Center" HorizontalAlignment="Center"/>
                        <Ellipse x:Name="LedL1" Grid.Row="8" Width="14" Height="14" VerticalAlignment="Center" HorizontalAlignment="Center"/>
                        <Ellipse x:Name="LedL0" Grid.Row="9" Width="14" Height="14" VerticalAlignment="Center" HorizontalAlignment="Center"/>
                    </Grid>

                    <Slider x:Name="CenterVolumeSlider" Grid.Column="1" Orientation="Vertical" HorizontalAlignment="Center" Height="300" Value="70" Maximum="100" Minimum="0" ValueChanged="OnCenterSliderValueChanged" TickFrequency="10" TickPlacement="Outside" SmallChange="1" LargeChange="10"/>

                    <Grid Grid.Column="2" VerticalAlignment="Center" Margin="6,0" Height="{Binding ElementName=CenterVolumeSlider, Path=ActualHeight}">
                        <Grid.RowDefinitions>
                            <RowDefinition Height="*"/><RowDefinition Height="*"/><RowDefinition Height="*"/><RowDefinition Height="*"/><RowDefinition Height="*"/>
                            <RowDefinition Height="*"/><RowDefinition Height="*"/><RowDefinition Height="*"/><RowDefinition Height="*"/><RowDefinition Height="*"/>
                        </Grid.RowDefinitions>
                        <Ellipse x:Name="LedR9" Grid.Row="0" Width="14" Height="14" VerticalAlignment="Center" HorizontalAlignment="Center"/>
                        <Ellipse x:Name="LedR8" Grid.Row="1" Width="14" Height="14" VerticalAlignment="Center" HorizontalAlignment="Center"/>
                        <Ellipse x:Name="LedR7" Grid.Row="2" Width="14" Height="14" VerticalAlignment="Center" HorizontalAlignment="Center"/>
                        <Ellipse x:Name="LedR6" Grid.Row="3" Width="14" Height="14" VerticalAlignment="Center" HorizontalAlignment="Center"/>
                        <Ellipse x:Name="LedR5" Grid.Row="4" Width="14" Height="14" VerticalAlignment="Center" HorizontalAlignment="Center"/>
                        <Ellipse x:Name="LedR4" Grid.Row="5" Width="14" Height="14" VerticalAlignment="Center" HorizontalAlignment="Center"/>
                        <Ellipse x:Name="LedR3" Grid.Row="6" Width="14" Height="14" VerticalAlignment="Center" HorizontalAlignment="Center"/>
                        <Ellipse x:Name="LedR2" Grid.Row="7" Width="14" Height="14" VerticalAlignment="Center" HorizontalAlignment="Center"/>
                        <Ellipse x:Name="LedR1" Grid.Row="8" Width="14" Height="14" VerticalAlignment="Center" HorizontalAlignment="Center"/>
                        <Ellipse x:Name="LedR0" Grid.Row="9" Width="14" Height="14" VerticalAlignment="Center" HorizontalAlignment="Center"/>
                    </Grid>
                </Grid>
            </Border>

            <Button x:Name="SpeakerMuteButton" Grid.Row="1" Background="White" Style="{StaticResource RoundedAppButtonStyle}" Click="OnSpeakerMuteClick">
                <FontIcon x:Name="SpeakerIcon" FontFamily="Segoe MDL2 Assets" Glyph="&#xE767;" Foreground="Black" FontSize="32"/>
            </Button>

            <TextBlock x:Name="CenterVolumeLabel" Visibility="Collapsed"/>
            <Slider x:Name="MasterSlider" Visibility="Collapsed" Minimum="0" Maximum="1" ValueChanged="OnMasterSliderValueChanged"/>
            <ToggleButton x:Name="MasterMuteToggle" Visibility="Collapsed" Checked="OnMasterMuteToggled" Unchecked="OnMasterMuteToggled"/>
        </Grid>

        <StackPanel Grid.Column="3" Margin="15,0" VerticalAlignment="Center">
            <Button Background="#FFFF0000" Style="{StaticResource RoundedAppButtonStyle}">
                <FontIcon FontFamily="Segoe MDL2 Assets" Glyph="&#xE768;" Foreground="White" FontSize="32"/>
            </Button>
            <Button Background="Black" BorderBrush="White" BorderThickness="1" Style="{StaticResource RoundedAppButtonStyle}">
                <TextBlock Text="N" Foreground="Red" FontSize="40" FontWeight="Bold"/>
            </Button>
            <Button Background="White" Style="{StaticResource RoundedAppButtonStyle}">
                <TextBlock Text="ChatGPT" Foreground="Black" FontSize="18" FontWeight="Bold"/>
            </Button>
            <Button Background="White" Style="{StaticResource RoundedAppButtonStyle}">
                <FontIcon FontFamily="Segoe MDL2 Assets" Glyph="&#xE715;" Foreground="#FFDB4437" FontSize="32"/>
            </Button>
        </StackPanel>

        <StackPanel Grid.Column="4" Margin="15,0" VerticalAlignment="Center">
            <Border Style="{StaticResource InfoBlockBorderStyle}">
                <StackPanel>
                    <TextBlock x:Name="ClockText" Text="9:48 PM" Style="{StaticResource InfoTextStyle}"/>
                    <TextBlock x:Name="DateText" Text="27/07/2024" Style="{StaticResource InfoTextStyle}"/>
                    <TextBlock x:Name="DayText" Text="Monday" Style="{StaticResource InfoTextStyle}"/>
                </StackPanel>
            </Border>
            <Border Style="{StaticResource InfoBlockBorderStyle}">
                <StackPanel VerticalAlignment="Center">
                    <TextBlock Text="Cpu" Style="{StaticResource InfoTextStyle}"/>
                    <TextBlock x:Name="CpuText" Text="10%" Style="{StaticResource InfoTextStyle}" FontSize="24" Foreground="#FF00FF00"/>
                </StackPanel>
            </Border>
            <Border Style="{StaticResource InfoBlockBorderStyle}">
                <StackPanel VerticalAlignment="Center">
                    <TextBlock Text="Ram" Style="{StaticResource InfoTextStyle}"/>
                    <TextBlock x:Name="RamText" Text="10%" Style="{StaticResource InfoTextStyle}" FontSize="24" Foreground="#FF00FF00"/>
                </StackPanel>
            </Border>
            <Border Style="{StaticResource InfoBlockBorderStyle}">
                <StackPanel VerticalAlignment="Center">
                    <TextBlock Text="Fan" Style="{StaticResource InfoTextStyle}"/>
                    <TextBlock x:Name="FanText" Text="10%" Style="{StaticResource InfoTextStyle}" FontSize="24" Foreground="#FF00FF00"/>
                </StackPanel>
            </Border>
        </StackPanel>

    </Grid>
</Window>
```

## How to Restore

1. **In Visual Studio:**
   - Right-click on MainWindow.xaml
   - Select "Open With" ? "XML Editor"
   - Delete all current content (Ctrl+A, Delete)
   - Paste the XML above
   - Save (Ctrl+S)

2. **Or in File Explorer:**
   - Navigate to `C:\Users\Kunal Mule\source\repos\SwitchMosaic_new\`
   - Right-click MainWindow.xaml ? Open With ? Notepad
   - Delete all content
   - Paste the XML above
   - Save

3. **Build & Run:**
   - Close and reopen Visual Studio
   - Rebuild Solution (Ctrl+Shift+F5)
   - Should compile without errors

---

**All UI elements are now present and properly connected to MainWindow.xaml.cs event handlers.**
