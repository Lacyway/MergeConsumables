using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Extensions;
using SPTarkov.Server.Core.Helpers.Profile;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Eft.ItemEvent;
using SPTarkov.Server.Core.Routers;
using SPTarkov.Server.Core.Utils;

namespace MergeConsumables;

[Injectable]
public sealed class CombineItemController(ISptLogger<CombineItemController> logger, EventOutputHolder eventOutputHolder,
    InventoryHelper inventoryHelper, HttpResponseUtil httpResponseUtil)
{
    public async ValueTask<ItemEventRouterResponse> CombineItems(PmcData pmcData, CombineItemsModel body, string sessionId, CancellationToken cancellationToken)
    {
        var output = eventOutputHolder.GetOutput(sessionId);

        if (body is null || body.SourceItem is null || body.TargetItem is null || body.Type is null)
        {
            return httpResponseUtil.AppendErrorToOutput(output, "Missing data in body");
        }

        logger.Debug($"Received request to merge: SourceItem: {body.SourceItem}, TargetItem: {body.TargetItem}, SourceAmount: {body.SourceAmount}, TargetAmount: {body.TargetAmount}");

        var inventories = inventoryHelper.GetOwnerInventoryItems(body, body.SourceItem.Value, sessionId);
        var sourceItem = inventories.From?.FirstOrDefault(i => i.Id == body.SourceItem);
        var targetItem = inventories.To?.FirstOrDefault(i => i.Id == body.TargetItem);

        if (sourceItem == null || targetItem == null)
        {
            return httpResponseUtil.AppendErrorToOutput(output, $"Could not find source or target item! Source: {body.SourceItem}, Target: {body.TargetItem}");
        }

        if (sourceItem.Template != targetItem.Template)
        {
            return httpResponseUtil.AppendErrorToOutput(output, $"Items are not the same! Source: {sourceItem.Template}, Target: {targetItem.Template}");
        }

        sourceItem.AddUpd();
        targetItem.AddUpd();

        var noUses = body.SourceAmount <= body.TransferAmount;

        // An unused item has no MedKit or FoodDrink yet, so it starts with the amount the client has
        switch (body.Type)
        {
            case "medical":
                var sourceMedKit = sourceItem.Upd!.MedKit ??= new UpdMedKit { HpResource = body.SourceAmount };
                var targetMedKit = targetItem.Upd!.MedKit ??= new UpdMedKit { HpResource = body.TargetAmount };

                sourceMedKit.HpResource -= body.TransferAmount;
                targetMedKit.HpResource += body.TransferAmount;

                noUses |= sourceMedKit.HpResource < 1d;
                break;
            case "food":
                var sourceFoodDrink = sourceItem.Upd!.FoodDrink ??= new UpdFoodDrink { HpPercent = body.SourceAmount };
                var targetFoodDrink = targetItem.Upd!.FoodDrink ??= new UpdFoodDrink { HpPercent = body.TargetAmount };

                sourceFoodDrink.HpPercent -= body.TransferAmount;
                targetFoodDrink.HpPercent += body.TransferAmount;

                noUses |= sourceFoodDrink.HpPercent < 1d;
                break;
            default:
                return httpResponseUtil.AppendErrorToOutput(output, $"Unknown type: {body.Type}");
        }

        if (noUses)
        {
            // RemoveItem only finds items in the PMC inventory
            if (inventories.From == pmcData.Inventory?.Items)
            {
                inventoryHelper.RemoveItem(pmcData, body.SourceItem.Value, sessionId);
            }
            else
            {
                inventories.From!.Remove(sourceItem);
            }
        }

        return output;
    }
}