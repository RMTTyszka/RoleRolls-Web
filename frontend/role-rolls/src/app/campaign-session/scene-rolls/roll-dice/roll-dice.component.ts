import {Component, Input, ChangeDetectionStrategy} from '@angular/core';
import {RollInput} from '@app/campaigns/models/RollInput';
import {FormGroup, ReactiveFormsModule, Validators} from '@angular/forms';
import {getAsForm} from '@app/tokens/EditorExtension';
import {Subject} from 'rxjs';
import {CampaignScene} from '@app/campaigns/models/campaign-scene-model';
import {Campaign} from '@app/campaigns/models/campaign';
import {Roll} from '@app/campaigns/models/pocket-roll.model';
import {CampaignsService} from '@app/campaigns/services/campaigns.service';
import {InputNumber} from 'primeng/inputnumber';
import {NgIf} from '@angular/common';
import {InputText} from 'primeng/inputtext';
import {ButtonModule} from 'primeng/button';
import {FormFieldWrapperComponent} from '@app/components/form-field-wrapper/form-field-wrapper.component';
import {FieldTitleDirective} from '@app/components/form-field-wrapper/field-title.directive';
import {AutoCompleteModule} from 'primeng/autocomplete';
import {IntegerOnlyDirective} from '@app/directives/integer-only.directive';
import {AdvantageSelectComponent} from '@app/rolls/advantage-select/advantage-select.component';
import {LuckSelectComponent} from '@app/rolls/luck-select/luck-select.component';
import {PropertyType} from '@app/campaigns/models/propertyType';
import {PropertySelectorComponent} from '@app/components/property-selector/property-selector.component';
import {Property} from '@app/models/bonuses/bonus';
import { InputGroupAddonModule } from 'primeng/inputgroupaddon';

@Component({
  selector: 'rr-roll-dice',
  imports: [
    ReactiveFormsModule,
    InputNumber,
    NgIf,
    InputText,
    ButtonModule,
    FormFieldWrapperComponent,
    FieldTitleDirective,
    AutoCompleteModule,
    IntegerOnlyDirective,
    AdvantageSelectComponent,
    LuckSelectComponent,
    PropertySelectorComponent,
    InputGroupAddonModule,

  ],
  templateUrl: './roll-dice.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './roll-dice.component.scss'
})
export class RollDiceComponent {

  @Input() public rollInputEmitter: Subject<RollInput>;
  @Input() public rollResultEmitter: Subject<boolean>;
  @Input() public campaign: Campaign;
  @Input() public scene: CampaignScene;
  public rollInput: RollInput;
  public form: FormGroup;
  public rollResult: Roll;
  public hasProperty: boolean;
  public propertyType = PropertyType;

  constructor(
    private readonly campaignsService: CampaignsService
  ) { }

  ngOnInit(): void {
    this.rollInputEmitter.subscribe((rollInput: RollInput) => {
      this.rollInput = rollInput;
      this.rollInput.complexity = 10;
      this.rollInput.difficulty = 2;
      this.rollInput.advantage = 0;
      this.rollInput.luck = 0;
      this.rollInput.bonus = 0;
      this.rollInput.rollsAsString = null;
      this.rollInput.description = '';
      this.rollInput.attribute ??= null;
      this.hasProperty = Boolean(this.rollInput.propertyName);
      this.form = getAsForm(rollInput, {
        disabledFields: ['propertyName']
      });
      this.syncAttributeControl();
    });
  }

  public roll() {
    const rollInput = this.form.value as RollInput;
    rollInput.rolls = rollInput.rollsAsString ? rollInput.rollsAsString.map(a => Number(a)) : [];
    this.campaignsService.rollForCreature(this.campaign.id, this.scene.id, rollInput.creature.id, rollInput)
      .subscribe((roll: Roll) => {
        this.rollResult = roll;
        if (this.rollResultEmitter) {
          this.rollResultEmitter.next(true);
        }
      });
  }
  public cleanRolls() {
    this.form.get('rollsAsString').reset();
  }

  private syncAttributeControl() {
    const attributeControl = this.form.get('attribute');
    attributeControl.clearValidators();
    attributeControl.enable({ emitEvent: false });

    if (!this.rollInput?.property || this.rollInput.property.type === PropertyType.Attribute) {
      attributeControl.setValue(null);
      attributeControl.updateValueAndValidity({ emitEvent: false });
      return;
    }

    if (this.rollInput.property.type === PropertyType.Skill) {
      const linkedAttributeId = this.campaign.campaignTemplate.skills
        .find(skill => skill.id === this.rollInput.property.id)?.attributeId;
      if (linkedAttributeId) {
        // A linked skill is always tested with its attribute.
        attributeControl.setValue({ type: PropertyType.Attribute, id: linkedAttributeId } as Property);
        attributeControl.disable({ emitEvent: false });
        return;
      }
      attributeControl.addValidators(Validators.required);
      attributeControl.updateValueAndValidity({ emitEvent: false });
      return;
    }

    if (this.rollInput.property.type === PropertyType.SpecificSkill) {
      const attribute = this.resolveSpecificSkillAttribute(this.rollInput.property.id);
      if (attribute) {
        attributeControl.setValue(attribute);
      }
      attributeControl.updateValueAndValidity({ emitEvent: false });
    }
  }

  private resolveSpecificSkillAttribute(specificSkillTemplateId: string): Property | null {
    const specificSkill = this.rollInput.creature.skills
      .flatMap(skill => skill.specificSkills)
      .find(skill => skill.specificSkillTemplateId === specificSkillTemplateId);

    if (!specificSkill?.attributeId) {
      return null;
    }

    const attributeTemplateId = this.rollInput.creature.attributes
      .find(attribute => attribute.id === specificSkill.attributeId)
      ?.attributeTemplateId;

    return attributeTemplateId ? {
      type: PropertyType.Attribute,
      id: attributeTemplateId,
    } as Property : null;
  }

}
