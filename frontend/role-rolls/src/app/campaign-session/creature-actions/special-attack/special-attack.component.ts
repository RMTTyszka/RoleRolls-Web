import { ChangeDetectionStrategy, Component, computed, inject, input, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { firstValueFrom } from 'rxjs';
import { ButtonModule } from 'primeng/button';
import { Select } from 'primeng/select';

import { CampaignSessionService } from '@app/campaign-session/campaign-session.service';
import { CampaignScene } from '@app/campaigns/models/campaign-scene-model';
import { Campaign } from '@app/campaigns/models/campaign';
import { SpecialAttackResult } from '@app/campaigns/models/combat-actions';
import { Creature, SpecificSkill } from '@app/campaigns/models/creature';
import { CreatureCategory } from '@app/campaigns/models/CreatureCategory';
import { CampaignsService } from '@app/campaigns/services/campaigns.service';
import { FieldTitleDirective } from '@app/components/form-field-wrapper/field-title.directive';
import { FormFieldWrapperComponent } from '@app/components/form-field-wrapper/form-field-wrapper.component';
import { AdvantageSelectComponent } from '@app/rolls/advantage-select/advantage-select.component';
import { LuckSelectComponent } from '@app/rolls/luck-select/luck-select.component';

/** Specific skill against a defense. It never deals damage: the power or spell being used defines the effect. */
@Component({
  selector: 'rr-special-attack',
  imports: [
    FormsModule,
    Select,
    ButtonModule,
    FormFieldWrapperComponent,
    FieldTitleDirective,
    AdvantageSelectComponent,
    LuckSelectComponent
  ],
  templateUrl: './special-attack.component.html',
  changeDetection: ChangeDetectionStrategy.Eager
})
export class SpecialAttackComponent {
  private readonly sessionService = inject(CampaignSessionService);
  private readonly campaignsService = inject(CampaignsService);

  public attacker = input.required<Creature>();
  public campaign = input.required<Campaign>();
  public scene = input.required<CampaignScene>();

  public targets = computed(() => {
    const heroes = this.sessionService.heroes();
    const monsters = this.sessionService.monsters();
    return this.attacker().category === CreatureCategory.Ally ? monsters.concat(heroes) : heroes.concat(monsters);
  });
  public skillGroups = computed(() => this.attacker().skills
    .filter(skill => skill.specificSkills.length > 0)
    .map(skill => ({
      label: skill.name,
      items: skill.specificSkills.map(specificSkill => ({
        label: `${specificSkill.name} (${this.skillTotal(specificSkill)})`,
        value: specificSkill.specificSkillTemplateId
      }))
    })));
  public defenses = computed(() => this.campaign().campaignTemplate.defenses);

  public target = signal<Creature | null>(null);
  public skillId = signal<string | null>(null);
  public defenseId = signal<string | null>(null);
  public advantage = 0;
  public luck = 0;
  public rolling = signal(false);
  public result = signal<SpecialAttackResult | null>(null);
  public rolls = computed<number[]>(() => JSON.parse(this.result()?.rolledDices || '[]'));
  public valid = computed(() => Boolean(this.target() && this.skillId() && this.defenseId()));

  public async attack() {
    if (!this.valid() || this.rolling()) {
      return;
    }

    this.rolling.set(true);
    this.result.set(null);
    try {
      this.result.set(await firstValueFrom(
        this.campaignsService.specialAttack(this.campaign().id, this.scene().id, this.attacker().id, {
          targetId: this.target().id,
          specialSkillId: this.skillId(),
          defenseId: this.defenseId(),
          advantage: this.advantage,
          luck: this.luck
        })));
    } finally {
      this.rolling.set(false);
    }
  }

  private skillTotal(specificSkill: SpecificSkill): number {
    const attribute = this.attacker().attributes.find(a => a.id === specificSkill.attributeId);
    return (attribute?.value ?? 0) + specificSkill.points;
  }
}
