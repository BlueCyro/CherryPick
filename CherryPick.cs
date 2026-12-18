using HarmonyLib;
using ResoniteModLoader;
using FrooxEngine;

namespace CherryPick;

public partial class CherryPick : ResoniteMod
{
    public override string Name => "<color=hero.green>🍃</color><color=hero.red>🍒</color> CherryPick"; // May remove this flair if it gets obnoxious
    public override string Author => "Cyro";
    public override string Version => typeof(CherryPick).Assembly!.GetName().Version!.ToString();
    public override string Link => "https://github.com/BlueCyro/CherryPick";
    public static ModConfiguration? Config;

    public override void OnEngineInit()
    {
        Harmony harmony = new("net.Cyro.CherryPick");
        Config = GetConfiguration();
        Config?.Save(true);
        harmony.PatchAll();

        // The component library is not thread safe, so scan it during a world update.
        Engine.Current.RunPostInit(() => Userspace.UserspaceWorld?.RunSynchronously(() => CherryPicker.TryScanWorkers()));
    }
}
