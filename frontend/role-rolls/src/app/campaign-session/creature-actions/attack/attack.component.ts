import { Component, computed, effect, input, signal, untracked, ChangeDetectionStrategy } from '@angular/core';
import { NgIf } from '@angular/common';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { firstValueFrom, Subscription } from 'rxjs';
import { Select } from 'primeng/select';
import { ButtonModule } from 'primeng/button';

import { CampaignSessionService } from '@app/campaign-session/campaign-session.service';
import { CreatureSelectComponent } from '@app/campaign-session/creature-select/creature-select.component';
import { PropertyByIdSelectorComponent } from '@app/components/property-by-id-selector/property-by-id-selector.component';
import { PropertySelectorComponent } from '@app/components/property-selector/property-selector.component';
import { FormFieldWrapperComponent } from '@app/components/form-field-wrapper/form-field-wrapper.component';
import { FieldTitleDirective } from '@app/components/form-field-wrapper/field-title.directive';
import { Campaign } from '@app/campaigns/models/campaign';
import { CampaignScene } from '@app/campaigns/models/campaign-scene-model';
import { CreatureCategory } from '@app/campaigns/models/CreatureCategory';
import { Creature } from '@app/campaigns/models/creature';
import { ItemConfigurationModel } from '@app/campaigns/models/item-configuration-model';
import { PropertyType } from '@app/campaigns/models/propertyType';
import { AttackInput } from '@app/campaigns/models/TakeDamangeInput';
import { attackWeapon, unarmedOptions } from '@app/campaign-session/creature-actions/models/attack-weapon';
import { CombatManeuver, CombatManeuvers, describeManeuver } from '@app/campaigns/models/combat-maneuvers';
import { ManeuverStancesComponent } from '@app/campaign-session/creature-actions/maneuver/maneuver-stances.component';
import { CampaignsService } from '@app/campaigns/services/campaigns.service';
import { RROption } from '@app/models/RROption';
import { EquipableSlot } from '@app/models/itens/equipable-slot';
import { WeaponCategory, WeaponTemplateModel } from '@app/models/itens/ItemTemplateModel';
import { Property } from '@app/models/bonuses/bonus';
import { AdvantageSelectComponent } from '@app/rolls/advantage-select/advantage-select.component';
import { LuckSelectComponent } from '@app/rolls/luck-select/luck-select.component';
import { getAsForm } from '@app/tokens/EditorExtension';

@Component({
  selector: 'rr-attack',
  imports: [
    NgIf,
    ReactiveFormsModule,
    Select,
    CreatureSelectComponent,
    PropertyByIdSelectorComponent,
    PropertySelectorComponent,
    ButtonModule,
    FormFieldWrapperComponent,
    FieldTitleDirective,
    AdvantageSelectComponent,
    LuckSelectComponent,
    ManeuverStancesComponent
  ],
  templateUrl: './attack.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './attack.component.scss'
})
export class AttackComponent {
  public attacker = input.required<Creature>();
  public showMe = input.required<boolean>();
  public campaign = input.required<Campaign>();
  public scene = input.required<CampaignScene>();
  public targets: Creature[] = [];
  public slotOptions: RROption<EquipableSlot>[] = [];
  public propertyType = PropertyType;
  public form = signal<FormGroup | null>(null);
  public maneuvers = signal<CombatManeuvers>({ maneuvers: [], stances: [] });
  public target = signal<Creature | null>(null);
  private rangedWeapon = signal(false);
  public availableManeuvers = computed(() => this.maneuvers().maneuvers
    .filter(maneuver => !maneuver.requiresRangedWeapon || this.rangedWeapon()));
  public sending = signal(false);
  protected readonly describeManeuver = describeManeuver;
  protected readonly unarmedOptions = unarmedOptions;

  private formSubscriptions = new Subscription();

  constructor(
    private pocketCampaignDetailsService: CampaignSessionService,
    private readonly campaignService: CampaignsService,
  ) {
    effect(() => {
      const attacker = this.attacker();
      const campaign = this.campaign();

      if (!attacker || !campaign) {
        this.formSubscriptions.unsubscribe();
        this.formSubscriptions = new Subscription();
        this.form.set(null);
        return;
      }

      this.slotOptions = this.buildSlotOptions(attacker);
      this.resolveTargets();
      this.initializeForm(attacker, campaign);
      this.target.set(null);
      void this.loadManeuvers();
    });
  }

  ngOnDestroy() {
    this.formSubscriptions.unsubscribe();
  }

  targetSelected(creature: Creature) {
    this.form()?.get('targetId')?.setValue(creature?.id ?? null);
    this.target.set(creature ?? null);
  }

  /** Read on each change detection: the selection lives in the form. */
  get maneuver(): CombatManeuver | null {
    const id = this.form()?.get('maneuverId')?.value;
    return this.maneuvers().maneuvers.find(maneuver => maneuver.id === id) ?? null;
  }

  get allies(): Creature[] {
    return this.targets.filter(creature => creature.id !== this.attacker().id);
  }

  get isUnarmed(): boolean {
    return !attackWeapon(this.attacker(), EquipableSlot.MainHand);
  }

  get canAct(): boolean {
    const form = this.form();
    const maneuver = this.maneuver;
    if (!form || this.sending()) {
      return false;
    }

    if (maneuver?.needsAlly && !form.get('maneuverAllyId')?.value) {
      return false;
    }

    const missingGrip = this.isUnarmed && !form.get('unarmedCategory')?.value;
    return !!maneuver?.isFullAction || (form.valid && !missingGrip);
  }

  async endManeuver() {
    await firstValueFrom(this.campaignService.useManeuver(
      this.campaign().id, this.scene().id, this.attacker().id, { maneuverId: null, allyId: null }));
    await this.loadManeuvers();
  }

  private async loadManeuvers() {
    this.maneuvers.set(await firstValueFrom(
      this.campaignService.getManeuvers(this.campaign().id, this.scene().id)));
  }

  async attack() {
    const form = this.form();
    if (!form || !this.canAct) {
      return;
    }

    const input = form.getRawValue() as AttackInput;
    const maneuver = this.maneuver;
    const allyId = maneuver?.needsAlly ? input.maneuverAllyId : null;
    this.sending.set(true);
    try {
      if (maneuver?.isFullAction) {
        await firstValueFrom(this.campaignService.useManeuver(
          this.campaign().id, this.scene().id, this.attacker().id, { maneuverId: maneuver.id, allyId }));
      } else {
        await firstValueFrom(this.campaignService.attack(this.campaign().id, this.scene().id, this.attacker().id, {
          ...input,
          maneuverAllyId: allyId,
          // The names the API reads.
          weaponSlot: input.slot,
          defenseId: input.defense,
          vitalityId: input.vitality
        } as AttackInput));
      }

      // A maneuver is worth one action.
      form.patchValue({ maneuverId: null, maneuverAllyId: null });
      await this.loadManeuvers();
    } finally {
      this.sending.set(false);
    }
  }

  private initializeForm(attacker: Creature, campaign: Campaign) {
    this.formSubscriptions.unsubscribe();
    this.formSubscriptions = new Subscription();
    const itemConfiguration = campaign.campaignTemplate.itemConfiguration;

    const initialSlot = this.slotOptions[0].value;
    const form = getAsForm({
      slot: initialSlot,
      unarmedCategory: null,
      vitality: this.resolveDefaultVitality(campaign),
      defense: itemConfiguration.armorDefense1 ?? null,
      hitProperty: null,
      hitAttribute: null,
      targetId: null,
      advantage: 0,
      luck: 0,
      maneuverId: null,
      maneuverAllyId: null
    } as AttackInput, {
      requiredFields: ['targetId', 'slot']
    });

    this.form.set(form);
    this.syncDerivedFields(form, attacker, itemConfiguration, initialSlot);

    const slotControl = form.get('slot') as FormControl;
    const hitPropertyControl = form.get('hitProperty') as FormControl;

    this.formSubscriptions.add(
      slotControl.valueChanges.subscribe((slot: EquipableSlot | null) => {
        this.syncDerivedFields(form, attacker, itemConfiguration, slot ?? EquipableSlot.MainHand);
      })
    );

    this.formSubscriptions.add(
      form.get('unarmedCategory')!.valueChanges.subscribe(() =>
        this.syncDerivedFields(form, attacker, itemConfiguration, slotControl.value))
    );

    this.formSubscriptions.add(
      hitPropertyControl.valueChanges.subscribe((property: Property | null) => {
        this.syncAttributeControl(
          form.get('hitAttribute') as FormControl,
          property,
          attacker,
          true
        );
      })
    );
  }

  private syncDerivedFields(
    form: FormGroup,
    attacker: Creature,
    itemConfiguration: ItemConfigurationModel,
    slot: EquipableSlot = EquipableSlot.MainHand
  ) {
    const weapon = attackWeapon(attacker, slot)?.template as WeaponTemplateModel | undefined;
    const category = weapon?.category ?? form.get('unarmedCategory')?.value ?? null;
    const ranged = !!weapon?.isRanged;
    const hitProperty = this.resolveHitProperty(category, ranged, itemConfiguration);
    this.rangedWeapon.set(ranged);
    // Untracked: this runs inside the effect that loads the maneuvers, which would otherwise run again forever.
    if (!ranged && untracked(this.maneuvers).maneuvers
      .some(item => item.requiresRangedWeapon && item.id === form.get('maneuverId')?.value)) {
      form.patchValue({ maneuverId: null }, { emitEvent: false });
    }

    form.patchValue({
      hitProperty
    }, { emitEvent: false });

    this.syncAttributeControl(
      form.get('hitAttribute') as FormControl,
      hitProperty,
      attacker,
      true
    );
  }

  private syncAttributeControl(
    control: FormControl,
    property: Property | null,
    attacker: Creature,
    requiredForSkill: boolean
  ) {
    control.clearValidators();

    if (!property || property.type === PropertyType.Attribute) {
      control.setValue(null, { emitEvent: false });
      control.updateValueAndValidity({ emitEvent: false });
      return;
    }

    const resolvedAttribute = this.resolveSpecificSkillAttribute(property, attacker);
    if (resolvedAttribute) {
      control.setValue(resolvedAttribute, { emitEvent: false });
      control.updateValueAndValidity({ emitEvent: false });
      return;
    }

    if (requiredForSkill && property.type === PropertyType.Skill) {
      control.addValidators(Validators.required);
    }

    const currentValue = control.value as Property | null;
    if (!currentValue || currentValue.type !== PropertyType.Attribute) {
      control.setValue(null, { emitEvent: false });
    }

    control.updateValueAndValidity({ emitEvent: false });
  }

  private buildSlotOptions(attacker: Creature): RROption<EquipableSlot>[] {
    const option = (value: EquipableSlot) =>
      ({ label: EquipableSlot[value].toString(), value } as RROption<EquipableSlot>);
    const { mainHand, offHand } = attacker.equipment ?? {};
    const options = mainHand || !offHand ? [option(EquipableSlot.MainHand)] : [];
    if (offHand) {
      options.push(option(EquipableSlot.OffHand));
    }

    return options;
  }

  private resolveTargets() {
    const targets = this.attacker().category === CreatureCategory.Ally ?
      this.pocketCampaignDetailsService.monsters().concat(this.pocketCampaignDetailsService.heroes())
      : this.pocketCampaignDetailsService.heroes().concat(this.pocketCampaignDetailsService.monsters());
    this.targets = targets;
  }

  private resolveHitProperty(
    category: WeaponCategory | null,
    ranged: boolean,
    itemConfiguration: ItemConfigurationModel
  ): Property | null {
    switch (category) {
      case WeaponCategory.Light:
      case WeaponCategory.None:
      case WeaponCategory.LightShield:
        return (ranged ? itemConfiguration.rangedLightWeaponHitProperty : null) ?? itemConfiguration.meleeLightWeaponHitProperty ?? null;
      case WeaponCategory.Medium:
      case WeaponCategory.MediumShield:
        return (ranged ? itemConfiguration.rangedMediumWeaponHitProperty : null) ?? itemConfiguration.meleeMediumWeaponHitProperty ?? null;
      case WeaponCategory.Heavy:
      case WeaponCategory.HeavyShield:
        return (ranged ? itemConfiguration.rangedHeavyWeaponHitProperty : null) ?? itemConfiguration.meleeHeavyWeaponHitProperty ?? null;
      default:
        return null;
    }
  }

  private resolveDefaultVitality(campaign: Campaign): Property | null {
    const firstOrderedVitality = (campaign.campaignTemplate.vitalities ?? [])
      .filter(vitality => Number(vitality.basicAttackOrder) > 0)
      .sort((left, right) => {
        const leftOrder = Number(left.basicAttackOrder);
        const rightOrder = Number(right.basicAttackOrder);
        if (leftOrder === rightOrder) {
          return left.name.localeCompare(right.name);
        }
        return leftOrder - rightOrder;
      })[0];

    if (firstOrderedVitality?.id) {
      return {
        id: firstOrderedVitality.id,
        type: PropertyType.Vitality
      } as Property;
    }

    return null;
  }

  private resolveSpecificSkillAttribute(property: Property | null, attacker: Creature): Property | null {
    if (!property || property.type !== PropertyType.SpecificSkill) {
      return null;
    }

    const specificSkill = attacker.skills
      .flatMap(skill => skill.specificSkills)
      .find(skill => skill.specificSkillTemplateId === property.id);

    if (!specificSkill?.attributeId) {
      return null;
    }

    return this.toAttributeProperty(specificSkill.attributeId);
  }

  private toAttributeProperty(attributeId: string): Property | null {
    const attributeTemplateId = this.attacker().attributes.find(a => a.id === attributeId)?.attributeTemplateId;
    return attributeTemplateId ? {
      id: attributeTemplateId,
      type: PropertyType.Attribute
    } : null;
  }
}
