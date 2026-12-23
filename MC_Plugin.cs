using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using MergeConsumables.Patches;

namespace MergeConsumables;

[BepInDependency("com.sptushonka.core")]
[BepInPlugin("com.lacyway.mc", "MergeConsumables", "2.0.0")]
internal sealed class MC_Plugin : BasePlugin
{
    internal static ManualLogSource MC_Logger;

    public override void Load()
    {
        MC_Logger = Log;

        new ConvertOperationResultToOperation_Patch().Enable();
        new ExecutePossibleAction_Patch().Enable();
        new GetHighlightColor_Patch().Enable();

        MC_Logger.LogInfo($"{nameof(MC_Plugin)} has been loaded.");
    }
}
