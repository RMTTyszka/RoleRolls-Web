using RoleRollsPocketEdition.Bonuses;
using RoleRollsPocketEdition.Core.Entities;

namespace RoleRollsPocketEdition.Creatures.Entities;

public record PropertyInput(
    Property? Property,
    Property? OverriderAttribute = null,
    // The property is being tested by itself, instead of feeding an attack, evasion, block or formula.
    bool IsTest = false
);

public partial class Creature
{
    public PropertyValue GetPropertyValue(PropertyInput input)
    {
        if (input.Property == null)
            return new PropertyValue();

        var result = new PropertyValue();
        var property = input.Property;

        switch (property.Type)
        {
            case PropertyType.Attribute:
                result.Value = GetAttributeValue(property.Id, input);
                break;

            case PropertyType.Skill when input.IsTest:
                ProcessSkillTest(property.Id, result, input);
                break;

            case PropertyType.Skill:
                ProcessSkillProperty(property.Id, result, input);
                break;

            case PropertyType.MinorSkill:
                ProcessMinorSkillProperty(property.Id, result, input);
                break;

            case PropertyType.Defense:
                ProcessDefenseProperty(property.Id, result);
                break;

            case PropertyType.Vitality:
                ProcessVitalityProperty(property.Id, result);
                break;

            case PropertyType.CreatureCondition:
                result.Value = 0;
                result.Bonus = 0;
                break;

            default:
                ProcessUnknownPropertyType(property, result, input);
                break;
        }

        ApplyBonuses(result, property, input.IsTest);
        return result;
    }

    private int GetAttributeValue(Guid? attributeId, PropertyInput input)
    {
        if (input.OverriderAttribute != null)
        {
            var overrideAttr = Attributes.FirstOrDefault(at => at.AttributeTemplateId == input.OverriderAttribute.Id);
            return overrideAttr?.Points ?? 0;
        }
        var attribute = Attributes.First(at => at.AttributeTemplateId == attributeId);
        return attribute.Points;
    }

    private Attribute FindAttribute(Guid id)
    {
        return Attributes.First(at => at.AttributeTemplateId == id);
    }

    private Attribute? FindAttributeOrDefault(Guid id)
    {
        return Attributes.FirstOrDefault(at => at.AttributeTemplateId == id);
    }

    private void ProcessSkillProperty(Guid skillId, PropertyValue result, PropertyInput input)
    {
        var skill = FindSkill(skillId);

        result.Value = skill.Points;
        
        result.Bonus = 0;
    }

    // A skill is tested with its linked attribute. Without one, whoever rolls picks the attribute.
    private void ProcessSkillTest(Guid skillId, PropertyValue result, PropertyInput input)
    {
        var skill = FindSkill(skillId);
        var attributeId = TestAttributeId(skill, input.OverriderAttribute);
        if (attributeId is null)
        {
            // Only automatic rolls get here (initiative): there is nobody to pick an attribute.
            result.Value = skill.Points;
            return;
        }

        result.Value = FindAttribute(attributeId.Value).Points;
        ApplyBonuses(result, new Property(attributeId.Value, PropertyType.Attribute), isTest: true);
    }

    private static Guid? TestAttributeId(Skill skill, Property? chosenAttribute) =>
        skill.SkillTemplate?.AttributeTemplateId ?? chosenAttribute?.Id;

    private Skill FindSkill(Guid skillId) => Skills.First(sk => sk.Id == skillId || sk.SkillTemplateId == skillId);

    /// <summary>Refuses a skill test that has neither a linked nor a chosen attribute.</summary>
    public void EnsureSkillHasAttribute(Property? property, Property? chosenAttribute)
    {
        if (property?.Type == PropertyType.Skill &&
            TestAttributeId(FindSkill(property.Id), chosenAttribute) is null)
        {
            throw new SkillAttributeRequiredException();
        }
    }

    private void ProcessMinorSkillProperty(Guid minorSkillId, PropertyValue result, PropertyInput input)
    {
        var minorSkill = SpecificSkills.First(ms => ms.SpecificSkillTemplateId == minorSkillId);
        
        if (minorSkill.AttributeId.HasValue)
        {
            var attribute = Attributes.First(at => at.Id == minorSkill.AttributeId.Value);
            result.Value = GetAttributeValue(attribute.AttributeTemplateId, input);
        }
        
        
        result.Bonus = minorSkill.Points;
    }

    private void ProcessDefenseProperty(Guid defenseId, PropertyValue result)
    {
        var defense = Defenses.FirstOrDefault(d => d.Id == defenseId || d.DefenseTemplateId == defenseId);
        if (defense is null)
        {
            return;
        }

        result.Value = ApplyFormula(defense.Formula, defense.FormulaTokens);
        result.Bonus = 0;
    }

    private void ProcessVitalityProperty(Guid vitalityId, PropertyValue result)
    {
        var vitality = Vitalities.FirstOrDefault(v => v.Id == vitalityId || v.VitalityTemplateId == vitalityId);
        if (vitality is null)
        {
            return;
        }

        result.Value = vitality.CalculateMaxValue(this);
        result.Bonus = 0;
    }

    private void ProcessUnknownPropertyType(Property property, PropertyValue result, PropertyInput input)
    {
        if (TryProcessAsAttribute(property, result, input))
            return;
        
        if (TryProcessAsSkill(property, result, input))
            return;
        
        TryProcessAsMinorSkill(property, result, input);
    }

    private bool TryProcessAsAttribute(Property property, PropertyValue result, PropertyInput input)
    {
        var attr = FindAttributeOrDefault(property.Id);
        
        if (attr == null)
            return false;
        
        result.Value = input.OverriderAttribute != null
            ? FindAttributeOrDefault(input.OverriderAttribute.Id)?.Points ?? attr.Points
            : attr.Points;
        
        return true;
    }

    private bool TryProcessAsSkill(Property property, PropertyValue result, PropertyInput input)
    {
        var skill = Skills.FirstOrDefault(sk => sk.Id == property.Id || sk.SkillTemplateId == property.Id);
        if (skill is null)
            return false;

        result.Value = skill.Points;
        result.Bonus = 0;
        return true;
    }

    private void TryProcessAsMinorSkill(Property property, PropertyValue result, PropertyInput input)
    {
        var minorSkill = Skills.SelectMany(skill => skill.SpecificSkills)
            .FirstOrDefault(ms => ms.SpecificSkillTemplateId == property.Id);

        if (minorSkill?.Attribute != null)
        {
            result.Value = GetAttributeValue(minorSkill.Attribute.AttributeTemplateId, input);
            result.Bonus = minorSkill.Points;
        }
    }

    private void ApplyBonuses(PropertyValue result, Property property, bool isTest)
    {
        // Race/type and class bonuses count only in a test of the attribute or skill itself. They do not
        // reach specialties, attacks, evasion, block or formulas.
        var bonuses = isTest && property.Type is PropertyType.Attribute or PropertyType.Skill ? AllBonuses : Bonuses;
        result.AddBonusValue(GetTotalBonus(bonuses, BonusApplication.Property, BonusType.Advantage, property));
        result.AddBonusBonus(GetTotalBonus(bonuses, BonusApplication.Property, BonusType.Buff, property));
    }
}


