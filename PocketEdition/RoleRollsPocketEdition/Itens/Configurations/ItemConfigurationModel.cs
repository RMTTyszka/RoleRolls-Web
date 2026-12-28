using RoleRollsPocketEdition.Core.Entities;

namespace RoleRollsPocketEdition.Itens.Configurations;

public class ItemConfigurationModel
{
    public Property? MeleeLightWeaponHitProperty { get; set; }
    public Property? MeleeMediumWeaponHitProperty { get; set; }
    public Property? MeleeHeavyWeaponHitProperty { get; set; }
    public Property? RangedLightWeaponHitProperty { get; set; }
    public Property? RangedMediumWeaponHitProperty { get; set; }
    public Property? RangedHeavyWeaponHitProperty { get; set; }

    public static ItemConfigurationModel FromConfiguration(ItemConfiguration? templateItemConfiguration)
    {
        if (templateItemConfiguration == null)
        {
            return new ItemConfigurationModel();
        }

        return new ItemConfigurationModel
        {
            ArmorDefense1 = templateItemConfiguration.ArmorDefense1,
            ArmorDefense2 = templateItemConfiguration.ArmorDefense2,
            MeleeLightWeaponHitProperty = templateItemConfiguration.MeleeLightWeaponHitProperty,
            MeleeMediumWeaponHitProperty = templateItemConfiguration.MeleeMediumWeaponHitProperty,
            MeleeHeavyWeaponHitProperty = templateItemConfiguration.MeleeHeavyWeaponHitProperty,
            RangedLightWeaponHitProperty = templateItemConfiguration.RangedLightWeaponHitProperty,
            RangedMediumWeaponHitProperty = templateItemConfiguration.RangedMediumWeaponHitProperty,
            RangedHeavyWeaponHitProperty = templateItemConfiguration.RangedHeavyWeaponHitProperty,
            BlockProperty = templateItemConfiguration.BlockProperty,
            EvadeProperty = templateItemConfiguration.EvadeProperty,
        };
    }

    public Property? BlockProperty { get; set; }
    public Property? EvadeProperty { get; set; }
    public Guid? ArmorDefense1 { get; set; }
    public Guid? ArmorDefense2 { get; set; }
}
