import { EquipableSlot } from '@app/models/itens/equipable-slot';
import { WeaponCategory } from '@app/models/itens/ItemTemplateModel';

export interface EvadeInput {
  attackerId: string;
  weaponSlot: EquipableSlot;
  unarmedCategory: WeaponCategory | null;
  maneuverId: string | null;
  maneuverAllyId: string | null;
  luck: number;
  advantage: number;
}

export interface VitalityDamage {
  vitality: string;
  previousValue: number;
  currentValue: number;
}

export interface EvadeResult {
  success: boolean;
  weaponName: string;
  baseDice: number;
  difficulty: number;
  evadeBonus: number;
  /** Best results up to the base dice, already with the evade bonus. */
  keptResults: number[];
  numberOfHits: number;
  block: number;
  damageBonus: number;
  totalDamage: number;
  vitalityDamage: VitalityDamage[];
}

export interface SpecialAttackInput {
  targetId: string;
  specialSkillId: string;
  defenseId: string;
  luck: number;
  advantage: number;
}

export interface SpecialAttackResult {
  success: boolean;
  specialSkillName: string;
  defenseName: string;
  complexity: number;
  numberOfSuccesses: number;
  bonus: number;
  /** JSON array with every result, already with the bonus. */
  rolledDices: string;
}
