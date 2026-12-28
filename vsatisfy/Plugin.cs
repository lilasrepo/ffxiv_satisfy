using clib;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin;
using Dalamud.Plugin.Services;

namespace Satisfy;

// porting-note(api13): upstream is an IAsyncDalamudPlugin, which this Dalamud does not have.
public sealed class Plugin : IDalamudPlugin
{
    public static Config Config { get; private set; } = null!;

    private readonly ICommandManager cmd;
    private readonly WindowSystem WindowSystem = new("vsatisfy");
    private MainWindow? _wndMain;
    private Ipc? _ipc;

    public Plugin(IDalamudPluginInterface pluginInterface, ICommandManager cmd)
    { TcMenu.Init(pluginInterface);
        this.cmd = cmd;
        if (!pluginInterface.ConfigDirectory.Exists)
            pluginInterface.ConfigDirectory.Create();

        CLibMain.Init(pluginInterface, this, CLibModule.Automation);
        Service.Initialize(this, pluginInterface);

        Config = new Config();
        Config.Load(pluginInterface.ConfigFile);
        Config.Modified += () => Config.Save(pluginInterface.ConfigFile);

        _wndMain = new();
        WindowSystem.AddWindow(_wndMain);
        _ipc = new(pluginInterface, _wndMain);

        cmd.AddHandler("/vsatisfy", new((_, _) => _wndMain.IsOpen ^= true) { HelpMessage = "Toggle main window" });

        pluginInterface.UiBuilder.Draw += WindowSystem.Draw;
        pluginInterface.UiBuilder.OpenMainUi += () => _wndMain.IsOpen = true;
        pluginInterface.UiBuilder.OpenConfigUi += () => _wndMain.IsOpen = true;
    }

    public void Dispose()
    {
        _ipc?.Dispose();
        CLibMain.Dispose();
        cmd.RemoveHandler("/vsatisfy");
        WindowSystem.RemoveAllWindows();
        _wndMain?.Dispose();
    }
}
