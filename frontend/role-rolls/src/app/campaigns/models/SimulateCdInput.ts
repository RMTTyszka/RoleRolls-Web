import { Property } from '@app/models/bonuses/bonus';

export interface SimulateCdInput {
  property: Property;
  attribute?: Property;
  expectedChance: number;
  creatureId: string;
}
