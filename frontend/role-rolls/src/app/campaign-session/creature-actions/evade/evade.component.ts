import { ChangeDetectionStrategy, Component, computed, inject, input, linkedSignal, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import { ButtonModule } from 'primeng/button';
import { Select } from 'primeng/select';

import { CampaignSessionService } from '@app/campaign-session/campaign-session.service';
import { CampaignScene } from '@app/campaigns/models/campaign-scene-model';
import { Campaign } from '@app/campaigns/models/campaign';
import { EvadeResult } from '@app/campaigns/models/combat-actions';
import { CombatManeuvers, describeManeuver } from '@app/campaigns/models/combat-maneuvers';
import { ManeuverStancesComponent } from '@app/campaign-session/creature-actions/maneuver/maneuver-stances.component';
import { Creature } from '@app/campaigns/models/creature';
import { ItemModel } from '@app/campaigns/models/item-model';
import { CampaignsService } from '@app/campaigns/services/campaigns.service';
import { FieldTitleDirective } from '@app/components/form-field-wrapper/field-title.directive';
import { FormFieldWrapperComponent } from '@app/components/form-field-wrapper/form-field-wrapper.component';
import { RROption } from '@app/models/RROption';
import { EquipableSlot } from '@app/models/itens/equipable-slot';
import { ItemType, WeaponTemplateModel } from '@app/models/itens/ItemTemplateModel';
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
    LuckSelectComponent,
    ManeuverStancesComponent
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
  public maneuvers = signal<CombatManeuvers>({ maneuvers: [], stances: [] });
  /** Maneuvers the attacker can use together with the attack. */
  public attackManeuvers = computed(() => {
    const equipment = this.attacker()?.equipment;
    const weapon = this.weaponSlot() === EquipableSlot.OffHand ? equipment?.offHand : equipment?.mainHand;
    const ranged = !!(weapon?.template as WeaponTemplateModel | undefined)?.isRanged;
    return this.maneuvers().maneuvers
      .filter(maneuver => !maneuver.isFullAction && (!maneuver.requiresRangedWeapon || ranged));
  });
  public maneuverId = signal<string | null>(null);
  public maneuver = computed(() => this.attackManeuvers().find(item => item.id === this.maneuverId()) ?? null);
  public allyId = signal<string | null>(null);
  public allies = computed(() => this.sessionService.monsters()
    .concat(this.sessionService.heroes())
    .filter(creature => creature.id !== this.attacker()?.id));
  public creatures = computed(() => this.sessionService.monsters().concat(this.sessionService.heroes()));
  protected readonly describeManeuver = describeManeuver;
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

  ngOnInit() {
    void this.loadManeuvers();
  }

  public async endManeuver() {
    await firstValueFrom(this.campaignsService.useManeuver(
      this.campaign().id, this.scene().id, this.defender().id, { maneuverId: null, allyId: null }));
    await this.loadManeuvers();
  }

  public async evade() {
    const attacker = this.attacker();
    const maneuver = this.maneuver();
    if (!attacker || this.rolling() || (maneuver?.needsAlly && !this.allyId())) {
      return;
    }

    this.rolling.set(true);
    this.result.set(null);
    try {
      this.result.set(await firstValueFrom(
        this.campaignsService.evade(this.campaign().id, this.scene().id, this.defender().id, {
          attackerId: attacker.id,
          weaponSlot: this.weaponSlot(),
          maneuverId: maneuver?.id ?? null,
          maneuverAllyId: maneuver?.needsAlly ? this.allyId() : null,
          advantage: this.advantage,
          luck: this.luck
        })));
      this.sessionService.heroTookDamage.next();
      // A maneuver is worth one action.
      this.maneuverId.set(null);
      this.allyId.set(null);
      await this.loadManeuvers();
    } finally {
      this.rolling.set(false);
    }
  }

  private async loadManeuvers() {
    this.maneuvers.set(await firstValueFrom(
      this.campaignsService.getManeuvers(this.campaign().id, this.scene().id)));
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
