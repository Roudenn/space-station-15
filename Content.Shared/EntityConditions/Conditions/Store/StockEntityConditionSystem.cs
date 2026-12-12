using Content.Shared.Store;
using Content.Shared.Store.Components;
using Robust.Shared.Prototypes;

namespace Content.Shared.EntityConditions.Conditions.Store;

/// <summary>
/// Handles <see cref="StockCondition"/>.
/// </summary>
public sealed partial class StockEntityConditionSystem : EntityConditionSystem<StoreComponent, StockCondition>
{
    protected override void Condition(Entity<StoreComponent> ent, ref EntityConditionEvent<StockCondition> args)
    {
        var amount = int.MaxValue;
        foreach (var listing in ent.Comp.FullListingsCatalog)
        {
            if (listing.ID != args.Condition.Id)
                continue;

            amount = listing.PurchaseAmount;
            break;
        }

        args.Result = amount < args.Condition.Stock;
    }
}

/// <summary>
/// Returns true if a specified listing in the target store
/// was bought fewer times than the total available purchases.
/// </summary>
public sealed partial class StockCondition : EntityConditionBase<StockCondition>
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
            ("name", prototype.Index(Id).Name ?? Id),
            ("stock", Stock));
    }
}
