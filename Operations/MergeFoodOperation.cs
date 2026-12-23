using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using MergeConsumables.Descriptors;
using MergeConsumables.Results;
using SPTushonka.GameClasses;
using SPTushonka.Reflection.Il2Cpp;

namespace MergeConsumables.Operations;

[GameClass]
public sealed partial class MergeFoodOperation : AbstractAsyncOperation<MergeFoodResult>
{
    public Item SourceItem;
    public ItemAddress SourceAddress;
    public Item TargetItem;
    public ItemAddress TargetAddress;
    public MergeFoodResult Result;

    public partial MergeFoodOperation(ushort id, ItemController controller, MergeFoodResult result);

    partial void OnCreated(ushort id, ItemController controller, MergeFoodResult result)
    {
        Result = result;
        SourceItem = result.Item;
        SourceAddress = SourceItem.Parent;
        TargetItem = result.TargetItem;
        TargetAddress = TargetItem.Parent;
    }

    public override Il2CppSystem.Threading.Tasks.Task<IResult> ExecuteInternal()
    {
        return ExecuteAsync().ToIl2Cpp();
    }

    private async Task<IResult> ExecuteAsync()
    {
        await OutProcess(SourceItem, SourceAddress, TargetAddress, new RemoveSuboperation(SourceItem, this)).AsManaged();
        Execute();
        await InProcess(TargetItem, TargetAddress, new AddSuboperation(TargetItem, TargetAddress, this)).AsManaged();
        return FinishExecution();
    }

    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        var command = Result.ToCombineItemsModel();
        command.FromOwner = ConvertOwner(GetRealOwner(SourceAddress, SourceItem.OriginalAddress), ownerId);
        command.ToOwner = ConvertOwner(TargetAddress.GetOwner(), ownerId);
        return command;
    }

    public override string ToString()
    {
        return $"Merging {SourceItem.ToFullString()} with {TargetItem.ToFullString()}, Count: {Result.Count}";
    }

    public override InventoryOperationDescriptor ToDescriptor()
    {
        return new MergeFoodDescriptor
        {
            Operation = this,
            OwnerId = OwnerId,
            OperationId = Id,
            SourceItem = SourceItem.Id,
            TargetItem = TargetItem.Id,
            Count = Result.Count
        };
    }
}
