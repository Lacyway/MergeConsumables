using Diz.LanguageExtensions;
using EFT;
using EFT.InventoryLogic;
using MergeConsumables.Models;
using SPTushonka.GameClasses;

namespace MergeConsumables.Results;

[GameClass]
public sealed partial class MergeFoodResult : Il2CppSystem.Object, ITransferOrMergeResult, ISyncOperationResult
{
    public FoodDrink Source;
    public FoodDrink Target;
    public DiscardResult Discarded;

    public ItemAddress From { get; set; }
    public float Count { get; set; }
    public ItemController ItemController { get; set; }

    public Item Item
    {
        get
        {
            return Source;
        }
    }

    public Item ResultItem
    {
        get
        {
            return Target;
        }
    }

    public Item TargetItem
    {
        get
        {
            return Target;
        }
    }

    public partial MergeFoodResult();

    public bool CanExecute(ItemController itemController)
    {
        return Source != null && Target != null && Source.TemplateId == Target.TemplateId;
    }

    public OperationResult Execute()
    {
        return ItemManipulatorExtensions.MergeFood(Source, Target, Count, ItemController, false);
    }

    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        if (Discarded != null)
        {
            Discarded.RaiseEvents(controller, status);
        }
        else
        {
            Source.RaiseRefreshEvent(false, true);
        }

        Target.RaiseRefreshEvent(false, true);
    }

    public void RollBack()
    {
        Discarded?.RollBack();

        Source.FoodDrinkComponent.HpPercent += Count;
        Target.FoodDrinkComponent.HpPercent -= Count;
    }

    public CombineItemsModel ToCombineItemsModel()
    {
        return new CombineItemsModel
        {
            SourceItem = Source.Id,
            TargetItem = Target.Id,
            SourceAmount = Source.FoodDrinkComponent.HpPercent,
            TargetAmount = Target.FoodDrinkComponent.HpPercent,
            TransferAmount = Count,
            Type = "food"
        };
    }
}
