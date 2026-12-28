import { Creature } from '@app/campaigns/models/creature';
import { attackWeapon, unarmedOptions } from '@app/campaign-session/creature-actions/models/attack-weapon';
import { EquipableSlot } from '@app/models/itens/equipable-slot';
import { WeaponCategory } from '@app/models/itens/ItemTemplateModel';

const sword = { name: 'Sword' };
const dagger = { name: 'Dagger' };
const creature = (mainHand: unknown, offHand: unknown) =>
  ({ equipment: { mainHand, offHand } } as unknown as Creature);

describe('attackWeapon', () => {
  it('uses the asked hand when both hold a weapon', () => {
    expect(attackWeapon(creature(sword, dagger), EquipableSlot.MainHand)).toBe(sword);
    expect(attackWeapon(creature(sword, dagger), EquipableSlot.OffHand)).toBe(dagger);
  });

  it('treats the only armed hand as the main one', () => {
    expect(attackWeapon(creature(null, dagger), EquipableSlot.MainHand)).toBe(dagger);
    expect(attackWeapon(creature(sword, null), EquipableSlot.OffHand)).toBe(sword);
  });

  it('is null when unarmed', () => {
    expect(attackWeapon(creature(null, null), EquipableSlot.MainHand)).toBeNull();
    expect(attackWeapon(null, EquipableSlot.MainHand)).toBeNull();
  });

  it('offers only light, medium and heavy to unarmed attackers', () => {
    expect(unarmedOptions.map(option => option.value))
      .toEqual([WeaponCategory.Light, WeaponCategory.Medium, WeaponCategory.Heavy]);
  });
});
