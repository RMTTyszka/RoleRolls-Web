export interface RollModifiers {
  dice: number;
  value: number;
}

export interface CombatManeuver {
  id: string;
  name: string;
  isFullAction: boolean;
  needsAlly: boolean;
  requiresRangedWeapon: boolean;
  isLasting: boolean;
  hit: RollModifiers;
  evasion: RollModifiers;
  allyEvasion: RollModifiers;
}

/** A maneuver a creature is under: from its last action, or a lasting one. */
export interface CombatManeuverStance {
  creatureId: string;
  maneuverId: string;
  allyId: string | null;
}

export interface CombatManeuvers {
  maneuvers: CombatManeuver[];
  stances: CombatManeuverStance[];
}

export interface CombatManeuverInput {
  maneuverId: string | null;
  allyId: string | null;
}

function signed(value: number): string {
  return value > 0 ? `+${value}` : `−${-value}`;
}

function describeModifiers(modifiers: RollModifiers, roll: string): string[] {
  const parts: string[] = [];
  if (modifiers.dice) {
    parts.push(`${signed(modifiers.dice)} ${Math.abs(modifiers.dice) === 1 ? 'die' : 'dice'} ${roll}`);
  }
  if (modifiers.value) {
    parts.push(`${signed(modifiers.value)} on each die ${roll}`);
  }
  return parts;
}

export function describeManeuver(maneuver: CombatManeuver): string {
  const own = [
    ...describeModifiers(maneuver.hit, 'to hit'),
    ...describeModifiers(maneuver.evasion, 'to evade')
  ];
  const ally = describeModifiers(maneuver.allyEvasion, 'to evade');
  return [
    maneuver.isFullAction ? 'Takes the whole turn, no attack' : '',
    maneuver.requiresRangedWeapon ? 'Ranged weapons only' : '',
    own.join(', '),
    ally.length ? `ally: ${ally.join(', ')}` : ''
  ].filter(part => part).join('. ');
}
