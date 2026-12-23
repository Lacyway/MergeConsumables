using Diz.LanguageExtensions;
using EFT;
using EFT.InventoryLogic;
using MergeConsumables.Models;
using SPTushonka.GameClasses;

namespace MergeConsumables.Results;

[GameClass]
public sealed partial class MergeMedsResult : Il2CppSystem.Object, ITransferOrMergeResult, ISyncOperationResult
{
    public Meds Source;
    public Meds Target;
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

    public partial MergeMedsResult();

    public bool CanExecute(ItemController itemController)
    {
        return Source != null && Target != null && Source.TemplateId == Target.TemplateId;
    }

    public OperationResult Execute()
    {
        return ItemManipulatorExtensions.MergeMeds(Source, Target, Count, ItemController, false);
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

        Source.MedKitComponent.HpResource += Count;
        Target.MedKitComponent.HpResource -= Count;
    }

    public CombineItemsModel ToCombineItemsModel()
    {
        return new CombineItemsModel
        {
            SourceItem = Source.Id,
            TargetItem = Target.Id,
            SourceAmount = Source.MedKitComponent.HpResource,
            TargetAmount = Target.MedKitComponent.HpResource,
            TransferAmount = Count,
            Type = "medical"
        };
    }
}
