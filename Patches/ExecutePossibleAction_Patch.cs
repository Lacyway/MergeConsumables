using System.Reflection;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace MergeConsumables.Patches;

public sealed class ExecutePossibleAction_Patch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemController), nameof(ItemController.ExecutePossibleAction),
            [typeof(ItemContext), typeof(Item), typeof(bool), typeof(bool)]);
    }

    [PatchPrefix]
    public static bool Prefix(ItemController __instance, ItemContext itemContext, Item targetItem, bool simulate, ref OperationResult __result)
    {
        var item = itemContext.Item;
        if (item == null || targetItem == null || item.TemplateId != targetItem.TemplateId || !itemContext.MergeAvailable)
        {
            return true;
        }

        if (item is Meds rootMedItem
            && rootMedItem.MedKitComponent != null
            && targetItem is Meds targetMedItem)
        {
            __result = ItemManipulatorExtensions.MergeMeds(rootMedItem, targetMedItem, 0, __instance, simulate);
            return false;
        }

        if (item is FoodDrink rootFoodItem
            && rootFoodItem.FoodDrinkComponent != null
            && targetItem is FoodDrink targetFoodItem)
        {
            __result = ItemManipulatorExtensions.MergeFood(rootFoodItem, targetFoodItem, 0, __instance, simulate);
            return false;
        }

        return true;
    }
}
