using System.Reflection;
using Diz.LanguageExtensions;
using EFT.UI.DragAndDrop;
using MergeConsumables.Results;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace MergeConsumables.Patches;

public sealed class GetHighlightColor_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return typeof(GridView)
            .GetMethod(nameof(GridView.GetHighlightColor));
    }

    [PatchPostfix]
    public static void Postfix(OperationResult possibleOperation, ref Color __result)
    {
        if (possibleOperation.Value is MergeFoodResult or MergeMedsResult)
        {
            __result = GridView._splitMergeColor;
        }
    }
}
