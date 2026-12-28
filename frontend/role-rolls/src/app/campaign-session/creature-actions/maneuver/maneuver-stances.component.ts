import { ChangeDetectionStrategy, Component, computed, input, output } from '@angular/core';
import { ButtonModule } from 'primeng/button';

import { CombatManeuvers, describeManeuver } from '@app/campaigns/models/combat-maneuvers';
import { Creature } from '@app/campaigns/models/creature';

/** The maneuvers that change the evasion of a creature right now. */
@Component({
  selector: 'rr-maneuver-stances',
  imports: [ButtonModule],
  template: `
    @for (stance of active(); track stance.key) {
      <div class="flex items-center justify-between gap-2 mb-2" data-testid="maneuver-stance">
        <span>{{ stance.text }}</span>
        @if (stance.own && canEnd()) {
          <p-button label="End" size="small" severity="secondary" (click)="ended.emit()"></p-button>
        }
      </div>
    }
  `,
  changeDetection: ChangeDetectionStrategy.Eager
})
export class ManeuverStancesComponent {
  public creature = input.required<Creature | null>();
  public maneuvers = input.required<CombatManeuvers>();
  public creatures = input.required<Creature[]>();
  public canEnd = input(false);
  public ended = output<void>();

  public active = computed(() => {
    const creature = this.creature();
    const data = this.maneuvers();
    if (!creature) {
      return [];
    }

    return data.stances
      .filter(stance => stance.creatureId === creature.id || stance.allyId === creature.id)
      .flatMap(stance => {
        const maneuver = data.maneuvers.find(item => item.id === stance.maneuverId);
        if (!maneuver) {
          return [];
        }

        const own = stance.creatureId === creature.id;
        const source = own ? creature : this.creatures().find(item => item.id === stance.creatureId);
        const who = own ? `${creature.name} is using` : `${creature.name} is covered by ${source?.name ?? 'an ally'}:`;
        const duration = own && maneuver.isLasting && this.canEnd() ? ' Press End when your next turn starts.' : '';
        return [{
          key: `${stance.creatureId}-${stance.maneuverId}`,
          own,
          text: `${who} ${maneuver.name} (${describeManeuver(maneuver)}).${duration}`
        }];
      });
  });
}
