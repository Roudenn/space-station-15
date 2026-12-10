using Content.Shared.Store;
using Content.Shared.Store.Components;
using Robust.Shared.Prototypes;

namespace Content.Shared.EntityConditions.Conditions.Store;

/// <summary>
/// Handles <see cref="OutOfStockCondition"/>.
/// </summary>
public sealed partial class OutOfStockEntityConditionSystem : EntityConditionSystem<StoreComponent, OutOfStockCondition>
{
    protected override void Condition(Entity<StoreComponent> ent, ref EntityConditionEvent<OutOfStockCondition> args)
    {
        var amount = int.MaxValue;
        foreach (var listing in ent.Comp.FullListingsCatalog)
        {
            if (listing.Data.ID != args.Condition.Id)
                continue;

            amount = listing.Data.PurchaseAmount;
            break;
        }

        args.Result = amount < args.Condition.Stock;
    }
}

/// <summary>
/// Returns true if a specified listing in the target store ran out of available purchases.
/// </summary>
public sealed partial class OutOfStockCondition : EntityConditionBase<OutOfStockCondition>
{
    /// <summary>
    /// ID of the listing to check.
    /// </summary>
    [DataField(required: true)]
    public ProtoId<ListingPrototype> Id;

    /// <summary>
    /// The amount of times this listing can be purchased.
    /// </summary>
    [DataField(required: true)]
    public int Stock;

    public override string EntityConditionGuidebookText(IPrototypeManager prototype)
    {
        return Loc.GetString("entity-condition-guidebook-stock-condition",
            ("name", prototype.Index(Id).Data.Name ?? Id),
            ("stock", Stock));
    }
}
