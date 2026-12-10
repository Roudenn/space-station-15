using Content.Shared.EntityConditions;

namespace Content.Shared.Store;

[ImplicitDataDefinitionForInheritors]
public partial interface IListingCondition
{
    /// <summary>
    /// If true, then this conditions will cause the listing to be locked instead of disappearing from the shop UI.
    /// </summary>
    bool Lock { get; set; }
}
