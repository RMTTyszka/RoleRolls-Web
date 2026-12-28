namespace RoleRollsPocketEdition.Core.Authorization;

public enum CampaignPermission
{
    /// <summary>Master or invited player. Applies to every campaign route without an explicit attribute.</summary>
    Member = 0,
    Master = 1,
    /// <summary>Master of the campaign or owner of the creature in the route.</summary>
    CreatureControl = 2,
    /// <summary>Master of a campaign that uses the template, except for shared default templates.</summary>
    EditTemplate = 3
}

[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class RequirePermissionAttribute : Attribute
{
    public CampaignPermission Permission { get; }

    public RequirePermissionAttribute(CampaignPermission permission)
    {
        Permission = permission;
    }
}

/// <summary>Request body that points to a creature, which must belong to the campaign in the route.</summary>
public interface ICreatureReference
{
    Guid GetReferencedCreatureId();
}
