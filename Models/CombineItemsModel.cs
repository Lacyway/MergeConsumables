using EFT.InventoryLogic.Operations;
using SPTushonka.GameClasses;

namespace MergeConsumables.Models;

[GameClass]
public sealed partial class CombineItemsModel : CommandWithOwners
{
    [GameField]
    public partial string Action { get; set; }

    [GameField("sourceItem")]
    public partial string SourceItem { get; set; }

    [GameField("targetItem")]
    public partial string TargetItem { get; set; }

    [GameField("sourceAmount")]
    public partial float SourceAmount { get; set; }

    [GameField("targetAmount")]
    public partial float TargetAmount { get; set; }

    [GameField("transferAmount")]
    public partial float TransferAmount { get; set; }

    [GameField("type")]
    public partial string Type { get; set; }

    public override bool Queued
    {
        get
        {
            return false;
        }
    }

    public partial CombineItemsModel();

    partial void OnCreated()
    {
        Action = "Combine";
    }
}
