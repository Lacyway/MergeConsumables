using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;

namespace MergeConsumablesFika;

[BepInDependency("com.fika.core", BepInDependency.DependencyFlags.HardDependency)]
[BepInDependency("com.lacyway.mc", BepInDependency.DependencyFlags.HardDependency)]
[BepInPlugin("com.lacyway.mcf", "MergeConsumablesFika", "2.0.0")]
internal class MCF_Plugin : BasePlugin
{
    internal static ManualLogSource MC_Logger;

    public override void Load()
    {
        MC_Logger = Log;
        MC_Logger.LogInfo($"{nameof(MCF_Plugin)} has been loaded.");
        MergeConsumablesSerialization.AddMergeConsumableTypes(MC_Logger);
    }
}
