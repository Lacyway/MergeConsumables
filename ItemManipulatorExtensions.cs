using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using MergeConsumables.Results;
using UnityEngine;

namespace MergeConsumables;

public static class ItemManipulatorExtensions
{
    public static OperationResult<MergeMedsResult> MergeMeds(Meds item, Meds targetItem, float count, ItemController itemController, bool simulate)
    {
        if (item.TemplateId != targetItem.TemplateId)
        {
            return new StringError("Not same item");
        }

        if (item.Id == targetItem.Id)
        {
            return new StringError("Same item?");
        }

        var rootComponent = item.MedKitComponent;
        var targetComponent = targetItem.MedKitComponent;

        if (targetComponent.HpResource >= targetComponent.MaxHpResource)
        {
            return new StringError("Already max");
        }

        var originalRootHp = rootComponent.HpResource;
        var originalTargetHp = targetComponent.HpResource;

        var maxTransferable = Mathf.Min(targetComponent.MaxHpResource - originalTargetHp, originalRootHp);
        var transferAmount = count > 0 ? Mathf.Min(count, maxTransferable) : maxTransferable;

        rootComponent.HpResource = originalRootHp - transferAmount;
        targetComponent.HpResource = originalTargetHp + transferAmount;

        var from = item.CurrentAddress;
        DiscardResult discarded = null;
        if (rootComponent.HpResource < 1f)
        {
            var discard = ItemManipulator.Discard(item, itemController, false);
            if (discard.Failed)
            {
                rootComponent.HpResource = originalRootHp;
                targetComponent.HpResource = originalTargetHp;

                MC_Plugin.MC_Logger.LogError(discard.Error.ToString());
                return discard.Error;
            }

            discarded = discard.Value;
        }

        if (simulate)
        {
            discarded?.RollBack();

            rootComponent.HpResource = originalRootHp;
            targetComponent.HpResource = originalTargetHp;
        }

        return new MergeMedsResult
        {
            Source = item,
            From = from,
            Target = targetItem,
            Count = transferAmount,
            Discarded = discarded,
            ItemController = itemController
        };
    }

    public static OperationResult<MergeFoodResult> MergeFood(FoodDrink item, FoodDrink targetItem, float count, ItemController itemController, bool simulate)
    {
        if (item.TemplateId != targetItem.TemplateId)
        {
            return new StringError("Not same item");
        }

        if (item.Id == targetItem.Id)
        {
            return new StringError("Same item?");
        }

        var rootComponent = item.FoodDrinkComponent;
        var targetComponent = targetItem.FoodDrinkComponent;

        if (targetComponent.HpPercent >= targetComponent.MaxResource)
        {
            return new StringError("Already max");
        }

        var originalRootHp = rootComponent.HpPercent;
        var originalTargetHp = targetComponent.HpPercent;

        var maxTransferable = Mathf.Min(targetComponent.MaxResource - originalTargetHp, originalRootHp);
        var transferAmount = count > 0 ? Mathf.Min(count, maxTransferable) : maxTransferable;

        rootComponent.HpPercent = originalRootHp - transferAmount;
        targetComponent.HpPercent = originalTargetHp + transferAmount;

        var from = item.CurrentAddress;
        DiscardResult discarded = null;
        if (rootComponent.HpPercent < 1f)
        {
            var discard = ItemManipulator.Discard(item, itemController, false);
            if (discard.Failed)
            {
                rootComponent.HpPercent = originalRootHp;
                targetComponent.HpPercent = originalTargetHp;

                MC_Plugin.MC_Logger.LogError(discard.Error.ToString());
                return discard.Error;
            }

            discarded = discard.Value;
        }

        if (simulate)
        {
            discarded?.RollBack();

            rootComponent.HpPercent = originalRootHp;
            targetComponent.HpPercent = originalTargetHp;
        }

        return new MergeFoodResult
        {
            Source = item,
            From = from,
            Target = targetItem,
            Count = transferAmount,
            Discarded = discarded,
            ItemController = itemController
        };
    }
}
