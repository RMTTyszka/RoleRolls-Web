import {Equipment} from 'app/campaigns/models/equipment';
import { Entity } from '../../models/Entity.model';
import { Inventory } from 'app/campaigns/models/inventory';
import { CreatureCategory } from 'app/campaigns/models/CreatureCategory';



export class Creature implements Entity {
  public id: string;
  public name!: string;
  public attributes: Attribute[] = [];
  public skills: Skill[] = [];
  // Back-compat: skills no longer carry attributes directly.
  public get attributelessSkills(): Skill[] { return this.skills ?? []; }
  public vitalities: Vitality[] = [];
  public defenses: Defense[] = [];
  public category!: CreatureCategory;
  public inventory: Inventory = new Inventory();
  public equipment: Equipment = new Equipment();
  public ownerId!: string;
  public level!: number;
  public maxAttributePoints!: number;
  public attributePointsLimit?: number | null;
  public isTemplate!: boolean;
  public creatureType?: CreatureOption | null;
  public archetype?: CreatureOption | null;
  public totalSkillsPoints!: number;
  public maxPointsPerSpecificSkill!: number;
  public minPointsPerSpecificSkill!: number;
}

export interface CreatureOption {
  id: string;
  name: string;
}

export class Attribute implements Entity {
  public id: string;
  public name!: string;
  public value!: number;
  public attributeTemplateId!: string;
}

export class Skill implements Entity {
  public id: string;
  public name!: string;
  public attributeId?: string | null;
  public skillTemplateId!: string;
  public value!: number;
  public specificSkills: SpecificSkill[] = [];
  public pointsLimit!: number;
  public usedPoints!: number;

}
export class SpecificSkill implements Entity {
  public id: string;
  public name!: string;
  public skillId!: string;
  public attributeId?: string | null;
  public specificSkillTemplateId!: string;
  public points!: number;
}
export class Vitality implements Entity {
  public id: string;
  public vitalityTemplateId: string;
  public name!: string;
  public value!: number;
  public maxValue!: number;
  public formulaDescription?: string;
  public formulaExpression?: string;
}
export class Defense implements Entity {
  public id: string;
  public name!: string;
  public value!: number;
  public formulaDescription?: string;
  public formulaExpression?: string;
}
export enum PocketSkillProficience {
  Expert = 0, // +4
  Good = 1, // +2
  Normal = 3, // 0
  Bad = 4, // + -1
  Crap = 5 // -3
}
