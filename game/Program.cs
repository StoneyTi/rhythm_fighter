using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;

var nativeWindowSettings = new NativeWindowSettings()
{
    ClientSize = new Vector2i(1920, 1080),
    Title = "Rhythm Fighter",
    WindowBorder = WindowBorder.Fixed,
};

var gameWindowSettings = new GameWindowSettings()
{
    UpdateFrequency = 60.0,
};

var window = new GameWindow(gameWindowSettings, nativeWindowSettings);
window.Run();