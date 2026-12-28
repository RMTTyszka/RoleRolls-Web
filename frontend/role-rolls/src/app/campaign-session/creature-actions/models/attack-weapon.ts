import { Creature } from '@app/campaigns/models/creature';
import { ItemModel } from '@app/campaigns/models/item-model';
import { RROption } from '@app/models/RROption';
import { EquipableSlot } from '@app/models/itens/equipable-slot';
import { WeaponCategory, weaponCategoryLabel } from '@app/models/itens/ItemTemplateModel';

/** How an unarmed attacker can choose to fight. */
export const unarmedOptions: RROption<WeaponCategory>[] =
  [WeaponCategory.Light, WeaponCategory.Medium, WeaponCategory.Heavy]
    .map(value => ({ label: weaponCategoryLabel(value), value } as RROption<WeaponCategory>));

/** Same rule as the API: with a weapon in only one hand, that hand is the main one. Null when unarmed. */
export function attackWeapon(creature: Creature | null, slot: EquipableSlot): ItemModel | null {
  const mainHand = creature?.equipment?.mainHand ?? null;
  const offHand = creature?.equipment?.offHand ?? null;
  if (!mainHand || !offHand) {
    return mainHand ?? offHand;
  }

  return slot === EquipableSlot.OffHand ? offHand : mainHand;
}
