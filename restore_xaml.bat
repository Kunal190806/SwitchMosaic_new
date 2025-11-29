@echo off
REM This script restores MainWindow.xaml with the proper content
REM Run this from the SwitchMosaic_new directory

setlocal enabledelayedexpansion

cd /d "%~dp0"

REM Create MainWindow.xaml with the complete XAML content
(
echo ^<?xml version="1.0" encoding="utf-8"?^>
echo ^<Window
echo     x:Class="SwitchMosaic_new.MainWindow"
echo     xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
echo     xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
echo     xmlns:d="http://schemas.microsoft.com/expression/blend/2008"
echo     xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
echo     xmlns:local="using:SwitchMosaic_new"
echo     mc:Ignorable="d"
echo     Title="SwitchMosaic"^>
echo.
echo     ^<Window.SystemBackdrop^>
echo         ^<MicaBackdrop /^>
echo     ^</Window.SystemBackdrop^>
echo.
echo     ^<Grid x:Name="RootGrid" Padding="20" Background="Black"^>
echo         ^<Grid.Resources^>
echo             ^<Style x:Key="CircularButtonStyle" TargetType="Button"^>
echo                 ^<Setter Property="Width" Value="70"/^>
echo                 ^<Setter Property="Height" Value="70"/^>
echo                 ^<Setter Property="Margin" Value="0,15"/^>
echo                 ^<Setter Property="Padding" Value="0"/^>
echo                 ^<Setter Property="Template"^>
echo                     ^<Setter.Value^>
echo                         ^<ControlTemplate TargetType="Button"^>
echo                             ^<Grid^>
echo                                 ^<Ellipse Fill="White"/^>
echo                                 ^<ContentPresenter HorizontalAlignment="Center" VerticalAlignment="Center" Foreground="Black"/^>
echo                             ^</Grid^>
echo                         ^</ControlTemplate^>
echo                     ^</Setter.Value^>
echo                 ^</Setter^>
echo             ^</Style^>
echo         ^</Grid.Resources^>
echo.
echo         ^<Grid.ColumnDefinitions^>
echo             ^<ColumnDefinition Width="*"/^>
echo             ^<ColumnDefinition Width="*"/^>
echo             ^<ColumnDefinition Width="Auto"/^>
echo             ^<ColumnDefinition Width="*"/^>
echo             ^<ColumnDefinition Width="*"/^>
echo         ^</Grid.ColumnDefinitions^>
echo.
echo         ^<TextBlock Text="SwitchMosaic Loading..." Foreground="White" FontSize="24" VerticalAlignment="Center" HorizontalAlignment="Center"/^>
echo     ^</Grid^>
echo ^</Window^>
) > MainWindow.xaml

echo MainWindow.xaml has been restored!
pause
