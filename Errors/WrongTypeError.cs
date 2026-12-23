using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using SPTushonka.GameClasses;

namespace MergeConsumables.Errors;

[GameClass]
public sealed partial class WrongTypeError : Error
{
    public Item Item;

    public partial WrongTypeError();

    public override string ToString()
    {
        return $"Invalid item type: {Item.GetType().Name}";
    }
}
