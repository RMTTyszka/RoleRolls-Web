using RoleRollsPocketEdition.Core.Entities;
using RoleRollsPocketEdition.Templates.Entities;

namespace RoleRollsPocketEdition.Itens.Configurations;

public class ItemConfiguration : Entity
{
    public ItemConfiguration()
    {
    }

    public ItemConfiguration(CampaignTemplate campaignTemplate, ItemConfigurationModel? templateItemConfiguration) :
        this(campaignTemplate)
    {
        if (templateItemConfiguration is not null)
        {
            ArmorDefense1 = templateItemConfiguration.ArmorDefense1;
            ArmorDefense2 = templateItemConfiguration.ArmorDefense2;
            MeleeLightWeaponHitProperty = templateItemConfiguration.MeleeLightWeaponHitProperty;
            MeleeMediumWeaponHitProperty = templateItemConfiguration.MeleeMediumWeaponHitProperty;
            MeleeHeavyWeaponHitProperty = templateItemConfiguration.MeleeHeavyWeaponHitProperty;
            MeleeLightWeaponDamageProperty = templateItemConfiguration.MeleeLightWeaponDamageProperty;
            MeleeMediumWeaponDamageProperty = templateItemConfiguration.MeleeMediumWeaponDamageProperty;
            MeleeHeavyWeaponDamageProperty = templateItemConfiguration.MeleeHeavyWeaponDamageProperty;
            RangedLightWeaponHitProperty = templateItemConfiguration.RangedLightWeaponHitProperty;
            RangedMediumWeaponHitProperty = templateItemConfiguration.RangedMediumWeaponHitProperty;
            RangedHeavyWeaponHitProperty = templateItemConfiguration.RangedHeavyWeaponHitProperty;
            RangedLightWeaponDamageProperty = templateItemConfiguration.RangedLightWeaponDamageProperty;
            RangedMediumWeaponDamageProperty = templateItemConfiguration.RangedMediumWeaponDamageProperty;
            RangedHeavyWeaponDamageProperty = templateItemConfiguration.RangedHeavyWeaponDamageProperty;
            BlockProperty = templateItemConfiguration.BlockProperty;
            EvadeProperty = templateItemConfiguration.EvadeProperty;
        }
    }

    public ItemConfiguration(CampaignTemplate campaignTemplate)
    {
        CampaignTemplate = campaignTemplate;
        CampaignTemplateId = campaignTemplate.Id;
    }

    public CampaignTemplate CampaignTemplate { get; set; }
    public Guid CampaignTemplateId { get; set; }
    public Guid? ArmorDefense1 { get; set; }
    public Guid? ArmorDefense2 { get; set; }
    public Property? MeleeLightWeaponHitProperty { get; set; }
    public Property? MeleeMediumWeaponHitProperty { get; set; }
    public Property? MeleeHeavyWeaponHitProperty { get; set; }
    public Property? MeleeLightWeaponDamageProperty { get; set; }
    public Property? MeleeMediumWeaponDamageProperty { get; set; }
    public Property? MeleeHeavyWeaponDamageProperty { get; set; }
    public Property? RangedLightWeaponHitProperty { get; set; }
    public Property? RangedMediumWeaponHitProperty { get; set; }
    public Property? RangedHeavyWeaponHitProperty { get; set; }
    public Property? RangedLightWeaponDamageProperty { get; set; }
    public Property? RangedMediumWeaponDamageProperty { get; set; }
    public Property? RangedHeavyWeaponDamageProperty { get; set; }

    public Property? BlockProperty { get; set; }
    public Property? EvadeProperty { get; set; }

    public void Update(ItemConfigurationModel model)
    {
        ArmorDefense1 = model.ArmorDefense1;
        ArmorDefense2 = model.ArmorDefense2;
        MeleeLightWeaponHitProperty = model.MeleeLightWeaponHitProperty;
        MeleeMediumWeaponHitProperty = model.MeleeMediumWeaponHitProperty;
        MeleeHeavyWeaponHitProperty = model.MeleeHeavyWeaponHitProperty;
        MeleeLightWeaponDamageProperty = model.MeleeLightWeaponDamageProperty;
        MeleeMediumWeaponDamageProperty = model.MeleeMediumWeaponDamageProperty;
        MeleeHeavyWeaponDamageProperty = model.MeleeHeavyWeaponDamageProperty;
        RangedLightWeaponHitProperty = model.RangedLightWeaponHitProperty;
        RangedMediumWeaponHitProperty = model.RangedMediumWeaponHitProperty;
        RangedHeavyWeaponHitProperty = model.RangedHeavyWeaponHitProperty;
        RangedLightWeaponDamageProperty = model.RangedLightWeaponDamageProperty;
        RangedMediumWeaponDamageProperty = model.RangedMediumWeaponDamageProperty;
        RangedHeavyWeaponDamageProperty = model.RangedHeavyWeaponDamageProperty;
        BlockProperty = model.BlockProperty;
        EvadeProperty = model.EvadeProperty;
    }

    // Sem propriedade à distância configurada, a de corpo a corpo da mesma categoria é usada.
    public Property? GetWeaponHitProperty(WeaponCategory weaponCategory, bool isRanged = false)
    {
        return weaponCategory switch
        {
            WeaponCategory.Light or WeaponCategory.None or WeaponCategory.LightShield =>
                isRanged ? RangedLightWeaponHitProperty ?? MeleeLightWeaponHitProperty : MeleeLightWeaponHitProperty,
            WeaponCategory.Medium or WeaponCategory.MediumShield =>
                isRanged ? RangedMediumWeaponHitProperty ?? MeleeMediumWeaponHitProperty : MeleeMediumWeaponHitProperty,
            WeaponCategory.Heavy or WeaponCategory.HeavyShield =>
                isRanged ? RangedHeavyWeaponHitProperty ?? MeleeHeavyWeaponHitProperty : MeleeHeavyWeaponHitProperty,
            _ => throw new ArgumentOutOfRangeException(nameof(weaponCategory), weaponCategory, null)
        };
    }

    public Property? GetWeaponDamageProperty(WeaponCategory weaponCategory, bool isRanged = false)
    {
        return weaponCategory switch
        {
            WeaponCategory.Light or WeaponCategory.None or WeaponCategory.LightShield =>
                isRanged ? RangedLightWeaponDamageProperty : MeleeLightWeaponDamageProperty,
            WeaponCategory.Medium or WeaponCategory.MediumShield =>
                isRanged ? RangedMediumWeaponDamageProperty : MeleeMediumWeaponDamageProperty,
            WeaponCategory.Heavy or WeaponCategory.HeavyShield =>
                isRanged ? RangedHeavyWeaponDamageProperty : MeleeHeavyWeaponDamageProperty,
            _ => throw new ArgumentOutOfRangeException(nameof(weaponCategory), weaponCategory, null)
        };
    }
}
