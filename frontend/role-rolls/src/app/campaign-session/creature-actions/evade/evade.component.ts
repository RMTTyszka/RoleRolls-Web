import { ChangeDetectionStrategy, Component, computed, inject, input, linkedSignal, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import { ButtonModule } from 'primeng/button';
import { Select } from 'primeng/select';

import { CampaignSessionService } from '@app/campaign-session/campaign-session.service';
import { CampaignScene } from '@app/campaigns/models/campaign-scene-model';
import { Campaign } from '@app/campaigns/models/campaign';
import { EvadeResult } from '@app/campaigns/models/combat-actions';
import { Creature } from '@app/campaigns/models/creature';
import { ItemModel } from '@app/campaigns/models/item-model';
import { CampaignsService } from '@app/campaigns/services/campaigns.service';
import { FieldTitleDirective } from '@app/components/form-field-wrapper/field-title.directive';
import { FormFieldWrapperComponent } from '@app/components/form-field-wrapper/form-field-wrapper.component';
import { RROption } from '@app/models/RROption';
import { EquipableSlot } from '@app/models/itens/equipable-slot';
import { ItemType } from '@app/models/itens/ItemTemplateModel';
import { AdvantageSelectComponent } from '@app/rolls/advantage-select/advantage-select.component';
import { LuckSelectComponent } from '@app/rolls/luck-select/luck-select.component';

/** The defender's player rolls against the static values of the attacking creature, which rolls nothing. */
@Component({
  selector: 'rr-evade',
  imports: [
    FormsModule,
    Select,
    ButtonModule,
    FormFieldWrapperComponent,
    FieldTitleDirective,
    AdvantageSelectComponent,
    LuckSelectComponent
  ],
  templateUrl: './evade.component.html',
  changeDetection: ChangeDetectionStrategy.Eager
})
export class EvadeComponent {
  private readonly sessionService = inject(CampaignSessionService);
  private readonly campaignsService = inject(CampaignsService);

  public defender = input.required<Creature>();
  public campaign = input.required<Campaign>();
  public scene = input.required<CampaignScene>();

  public attackers = computed(() => this.sessionService.monsters()
    .concat(this.sessionService.heroes())
    .filter(creature => creature.id !== this.defender().id));
  public attacker = signal<Creature | null>(null);
  public weapons = computed(() => this.buildWeaponOptions(this.attacker()));
  public weaponSlot = linkedSignal<EquipableSlot>(() => this.weapons()[0].value);
  public advantage = 0;
  public luck = 0;
  public rolling = signal(false);
  public result = signal<EvadeResult | null>(null);

  constructor() {
    const monsters = this.sessionService.monsters();
    if (monsters.length === 1) {
      this.attacker.set(monsters[0]);
    }
  }

  public async evade() {
    const attacker = this.attacker();
    if (!attacker || this.rolling()) {
      return;
    }

    this.rolling.set(true);
    this.result.set(null);
    try {
      this.result.set(await firstValueFrom(
        this.campaignsService.evade(this.campaign().id, this.scene().id, this.defender().id, {
          attackerId: attacker.id,
          weaponSlot: this.weaponSlot(),
          advantage: this.advantage,
          luck: this.luck
        })));
      this.sessionService.heroTookDamage.next();
    } finally {
      this.rolling.set(false);
    }
  }

  private buildWeaponOptions(attacker: Creature | null): RROption<EquipableSlot>[] {
    const mainHand = attacker?.equipment?.mainHand;
    const offHand = attacker?.equipment?.offHand;
    const options = [{
      label: this.isWeapon(mainHand) ? mainHand.name : 'Unarmed',
      value: EquipableSlot.MainHand
    } as RROption<EquipableSlot>];

    if (this.isWeapon(offHand)) {
      options.push({ label: `${offHand.name} (off hand)`, value: EquipableSlot.OffHand } as RROption<EquipableSlot>);
    }

    return options;
  }

  private isWeapon(item: ItemModel | null | undefined): boolean {
    return item?.template?.type === ItemType.Weapon;
  }
}
