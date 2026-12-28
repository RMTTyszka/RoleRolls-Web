import { ChangeDetectorRef, Component, ChangeDetectionStrategy } from '@angular/core';
import { Campaign } from '@app/campaigns/models/campaign';
import { CreatureCategory } from '@app/campaigns/models/CreatureCategory';
import { EditorAction } from '@app/models/EntityActionData';
import {
  AbstractControl,
  FormArray,
  FormControl,
  FormGroup,
  ReactiveFormsModule,
  UntypedFormGroup,
  ValidationErrors,
  ValidatorFn
} from '@angular/forms';
import { Creature, CreatureOption } from '@app/campaigns/models/creature';
import { Inventory } from '@app/campaigns/models/inventory';
import { Equipment } from '@app/campaigns/models/equipment';
import { SubscriptionManager } from '@app/tokens/subscription-manager';
import { getAsForm, ultraPatchValue } from '@app/tokens/EditorExtension';
import { HttpErrorResponse, HttpStatusCode } from '@angular/common/http';
import { ConfirmationService, MessageService, ToastMessageOptions } from 'primeng/api';
import { ConfirmDialog } from 'primeng/confirmdialog';
import { finalize, firstValueFrom } from 'rxjs';
import { CampaignsService } from '@app/campaigns/services/campaigns.service';
import { CreatureDetailsService } from '@app/creatures/creature-details.service';
import { DynamicDialogConfig, DynamicDialogRef } from 'primeng/dynamicdialog';
import { Message } from 'primeng/message';
import { TabsModule } from 'primeng/tabs';
import { Panel } from 'primeng/panel';
import { NgForOf, NgIf } from '@angular/common';
import { InputNumber } from 'primeng/inputnumber';
import {
  CreatureInventoryComponent
} from '@app/creatures/creature-editor/creature-inventory/creature-inventory.component';
import { InputText } from 'primeng/inputtext';
import { Tooltip } from 'primeng/tooltip';
import { ButtonModule } from 'primeng/button';
import {
  PropertyByIdSelectorComponent
} from '@app/components/property-by-id-selector/property-by-id-selector.component';
import { PropertyType } from '@app/campaigns/models/propertyType';
import { InputGroupAddonModule } from 'primeng/inputgroupaddon';
import { Select } from 'primeng/select';
import { CreatureTypesService } from '@services/creature-types/creature-types.service';
import { ArchetypesService } from '@services/archetypes/archetypes.service';

@Component({
  selector: 'rr-creature-editor',
  imports: [
    Message,
    TabsModule,
    ReactiveFormsModule,
    Panel,
    NgForOf,
    InputNumber,
    CreatureInventoryComponent,
    InputText,
    Tooltip,
    NgIf,
    InputGroupAddonModule,
    ButtonModule,
    ConfirmDialog,
    Select,
  ],
  templateUrl: './creature-editor.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './creature-editor.component.scss'
})
export class CreatureEditorComponent {

  public get attributes(): FormArray<FormGroup> {
    return this.form.get('attributes') as FormArray<FormGroup>;
  }

  public get skills(): FormArray<FormGroup> {
    return this.form.get('skills') as FormArray<FormGroup>;
  }

  public get vitalities(): FormArray<FormGroup> {
    return this.form.get('vitalities') as FormArray<FormGroup>;
  }

  public get defenses(): FormArray<FormGroup> {
    return this.form.get('defenses') as FormArray<FormGroup>;
  }

  constructor(
    private campaignService: CampaignsService,
    public config: DynamicDialogConfig,
    public dialogRef: DynamicDialogRef,
    public detectChanges: ChangeDetectorRef,
    public messageService: MessageService,
    public creatureDetailsService: CreatureDetailsService,
    private confirmationService: ConfirmationService,
    private creatureTypesService: CreatureTypesService,
    private archetypesService: ArchetypesService,
  ) {
    this.campaign = config.data.campaign;
    this.editorAction = config.data.action;
    this.creatureCategory = config.data.creatureCategory ?? config.data.creatureType;
    this.readOnly = Boolean(config.data?.readOnly);
    if (this.editorAction === EditorAction.update) {
      this.creatureId = config.data.creatureId;
    }
  }

  public loaded = false;
  public form: UntypedFormGroup;
  public campaign: Campaign;
  // public template: PocketCreature;
  public creature: Creature;
  public editorAction: EditorAction;
  public minorsSkillBySkill = new Map<string, FormArray<FormGroup>>();
  public creatureId: string;
  public creatureCategory: CreatureCategory;
  public readOnly: boolean;

  public levelingUp = false;
  public creatureTypeOptions: CreatureOption[] = [];
  public archetypeOptions: CreatureOption[] = [];

  private subscriptionManager = new SubscriptionManager();

  // attributeSkills mapping removed; iterate directly over skills FormArray in template

  public get totalSkillPoints(): number {
    const raw = this.form?.get('totalSkillsPoints')?.value;
    const source = (raw === '' || raw === null || raw === undefined)
      ? this.creature?.totalSkillsPoints
      : raw;
    const n = Number(source);
    return Number.isFinite(n) ? n : 0;
  }

  public get usedSkillPoints(): number {
    if (!this.form) { return 0; }
    const allSkills = (this.form.get('skills') as FormArray<FormGroup>)?.controls ?? [];
    return allSkills
      .flatMap((s: FormGroup) => (s.get('specificSkills') as FormArray)?.controls ?? [])
      .map((c: AbstractControl) => Number(c.get('points').value))
      .reduce((prev: number, cur: number) => prev + cur, 0);
  }

  public get remainingSkillPoints(): number {   const rem = this.totalSkillPoints - this.usedSkillPoints;   return Math.max(0, rem); }

  public getSpecificSkillMax(skill: FormGroup, specificSkill: FormGroup): number {
    const maxPer = Number(this.creature?.maxPointsPerSpecificSkill ?? this.form?.get('maxPointsPerSpecificSkill')?.value ?? 0);
    const current = Number(specificSkill?.get('points')?.value ?? 0);
    const remaining = Math.max(this.getSkillPointsLimit(skill) - this.getSkillUsedPoints(skill), 0);
    return Math.min(maxPer, current + remaining);
  }

  public getSkillPointsLimit(skill: FormGroup): number {
    return Number(skill.get('pointsLimit')?.value ?? 0);
  }

  public getSkillUsedPoints(skill: AbstractControl): number {
    return ((skill.get('specificSkills') as FormArray)?.controls ?? [])
      .map((c: AbstractControl) => Number(c.get('points')?.value) || 0)
      .reduce((prev: number, cur: number) => prev + cur, 0);
  }

  public get canLevelUp(): boolean {
    return this.editorAction === EditorAction.update && !this.readOnly && this.creature.level < maxLevel;
  }

  public confirmLevelUp(): void {
    this.confirmationService.confirm({
      key: 'level-up',
      header: 'Level up',
      message: `Go to level ${this.creature.level + 1}? This cannot be undone.`,
      acceptLabel: 'Level up',
      rejectLabel: 'Cancel',
      accept: () => this.levelUp()
    });
  }

  public get usedAttributePoints(): number {
    return this.attributes.controls.reduce((total, attribute) => total + (Number(attribute.get('value').value) || 0), 0);
  }

  public getAttributeMax(attribute: AbstractControl): number {
    // An attribute already saved above the cap keeps its value.
    const saved = this.creature.attributes
      .find(a => a.attributeTemplateId === attribute.get('attributeTemplateId')?.value);
    const cap = Math.max(this.creature.maxAttributePoints, Number(saved?.value ?? 0));
    const limit = this.creature.attributePointsLimit;
    if (limit == null) {
      return cap;
    }

    // A creature already saved above the budget can move points around, not add them.
    const savedTotal = this.creature.attributes.reduce((total, a) => total + Number(a.value), 0);
    const remaining = Math.max(Math.max(limit, savedTotal) - this.usedAttributePoints, 0);
    const current = Number(attribute.get('value').value) || 0;
    return Math.max(current, Math.min(cap, current + remaining));
  }

  ngOnDestroy(): void {
    this.subscriptionManager.clear();
  }

  async ngOnInit(): Promise<void> {
    if (this.editorAction === EditorAction.create) {
      this.creature = await this.campaignService.instantiateNewCreature(this.campaign.id, this.creatureCategory).toPromise();
    } else {
      this.creature = await this.campaignService.getCreature(this.campaign.id, this.creatureId).toPromise();
    }
    this.form = getAsForm(this.creature);
    this.form.setControl('creatureType', new FormControl(this.creature.creatureType ?? null));
    this.form.setControl('archetype', new FormControl(this.creature.archetype ?? null));
    this.attributes.controls.forEach(attribute => {
      attribute.get('name').disable();
    });
    this.skills.controls.forEach((skill: FormGroup) => {
      skill.get('name').disable();
      skill.get('pointsLimit').disable();
      skill.get('usedPoints').disable();
      skill.addControl('remainingPoints', new FormControl());
      skill.get('remainingPoints').disable();
      this.setRemainingPoints(skill);
      skill.setValidators(validateSkillValue);
      (skill.get('specificSkills') as FormArray).controls.forEach(specificSkill => {
        specificSkill.get('name').disable();
        // specificSkill.get('points').setValidators([Validators.max(3),  Validators.min(-1)]);
        let previous = Number(specificSkill.get('points').value) || 0;
        this.subscriptionManager.add(specificSkill.get('name').value, specificSkill.get('points').valueChanges.subscribe((val) => {
          const value = Number(val) || 0;
          let clamped = value;

          // Points belong to their skill. A skill already saved above its limit can go down, not up.
          const overflow = this.getSkillUsedPoints(skill) - this.getSkillPointsLimit(skill);
          if (value > previous && overflow > 0) {
            clamped = Math.max(previous, value - overflow);
          }
          if (clamped > previous) {
            clamped = Math.min(clamped, Math.max(previous, this.creature.maxPointsPerSpecificSkill));
          }
          clamped = Math.max(clamped, this.creature.minPointsPerSpecificSkill);

          if (clamped !== value) {
            specificSkill.get('points').setValue(clamped, { emitEvent: false });
          }
          previous = clamped;

          this.setRemainingPoints(skill);
          skill.get('usedPoints').updateValueAndValidity();
        }));
      });
    });
    this.buildSkills();
    (this.form.get('vitalities') as FormArray).disable();
    (this.form.get('defenses') as FormArray).disable();
    if (this.readOnly) {
      this.form.disable();
    }
    this.lockChosen();
    this.subscribeToRefreshCreature();
    this.loaded = true;
    await this.loadOptions();
  }

  // Once saved, the race/type and the class cannot be changed.
  private lockChosen(): void {
    if (this.creature.creatureType) {
      this.form.get('creatureType').disable();
    }
    if (this.creature.archetype) {
      this.form.get('archetype').disable();
    }
  }

  // The server only lists the content of the campaign: base and active expansions.
  private async loadOptions(): Promise<void> {
    const templateId = this.campaign.campaignTemplate?.id ?? this.campaign.campaignTemplateId;
    const query = { campaignId: this.campaign.id, skipCount: 0, maxResultCount: 1000 };
    const [creatureTypes, archetypes] = await Promise.all([
      firstValueFrom(this.creatureTypesService.getList(templateId, query)),
      firstValueFrom(this.archetypesService.getList(templateId, query)),
    ]);
    const isHero = this.creatureCategory === CreatureCategory.Ally;
    // A type marked neither way is offered to both, as the server does.
    const allowed = creatureTypes.items
      .filter(type => isHero ? type.canBeAlly || !type.canBeEnemy : type.canBeEnemy || !type.canBeAlly);
    this.creatureTypeOptions = this.withSaved(allowed, this.creature.creatureType);
    this.archetypeOptions = this.withSaved(archetypes.items, this.creature.archetype);
    this.detectChanges.detectChanges();
  }

  private withSaved(items: CreatureOption[], saved?: CreatureOption | null): CreatureOption[] {
    const options = items.map(({ id, name }) => ({ id, name }));
    return !saved || options.some(option => option.id === saved.id) ? options : [saved, ...options];
  }

  public print() {
   // console.log(this.form);
  }

  public canSave() {
    return this.form ? this.form.valid && !this.readOnly : false;
  }

  public save() {
    if (this.readOnly) {
      return;
    }
    const creature = this.form.getRawValue() as Creature;
    creature.category = this.creatureCategory;
    // Items are saved by their own endpoints, and the server cannot read them back from this body.
    creature.inventory = new Inventory();
    creature.equipment = new Equipment();
    if (this.creatureCategory === CreatureCategory.Enemy) {
      creature.isTemplate = true;
    }
    const saveAction = this.editorAction === EditorAction.create ? this.campaignService.createCreature(this.campaign.id, creature)
      : this.campaignService.updateCreature(this.campaign.id, creature);
    saveAction.subscribe(() => {
      this.dialogRef.close(true);
    }, (error: HttpErrorResponse) => {
      if (error.status === HttpStatusCode.UnprocessableEntity) {
        this.messageService.add({
          severity: 'error',
          summary: `The ${error.error.invalidProperty} has invalid points`,
          detail: 'Allocated points greater than available points.'
        } as ToastMessageOptions);
      }
    });
  }

  private levelUp(): void {
    this.levelingUp = true;
    this.campaignService.levelUpCreature(this.campaign.id, this.creatureId)
      .pipe(finalize(() => this.levelingUp = false))
      .subscribe({
        next: creature => {
          this.applyServerValues(creature);
          this.messageService.add({ severity: 'success', summary: `Level ${creature.level}` });
        },
        error: () => this.messageService.add({ severity: 'error', summary: 'Could not level up' })
      });
  }

  // Only what the server computes is replaced, so unsaved edits stay on the sheet.
  private applyServerValues(creature: Creature): void {
    this.creature = creature;
    this.form.patchValue({
      level: creature.level,
      maxAttributePoints: creature.maxAttributePoints,
      maxPointsPerSpecificSkill: creature.maxPointsPerSpecificSkill,
      totalSkillsPoints: creature.totalSkillsPoints
    });
    this.skills.controls.forEach((skill: FormGroup) => {
      const updated = creature.skills.find(s => s.skillTemplateId === skill.get('skillTemplateId').value);
      skill.get('pointsLimit').setValue(updated.pointsLimit);
      this.setRemainingPoints(skill);
    });
    this.vitalities.controls.forEach((vitality: FormGroup) => {
      const updated = creature.vitalities.find(v => v.id === vitality.get('id').value);
      vitality.patchValue({ value: updated.value, maxValue: updated.maxValue });
    });
    this.defenses.controls.forEach((defense: FormGroup) => {
      const updated = creature.defenses.find(d => d.id === defense.get('id').value);
      defense.patchValue({ value: updated.value });
    });
  }

  private setRemainingPoints(skill: FormGroup): void {
    // Global remaining points across all skills
    const allSkills = (this.form.get('skills') as FormArray<FormGroup>).controls;
    const totalUsed = allSkills
      .flatMap((s: FormGroup) => (s.get('specificSkills') as FormArray).controls)
      .map((c: AbstractControl) => {
        const v = c.get('points')?.value;
        const n = Number(v);
        return Number.isFinite(n) ? n : 0;
      })
      .reduce((prev: number, cur: number) => prev + cur, 0);
    const rawLimit = this.form.get('totalSkillsPoints')?.value;
    const limitSource = (rawLimit === '' || rawLimit === null || rawLimit === undefined)
      ? this.creature.totalSkillsPoints
      : rawLimit;
    const totalLimit = Number(limitSource);
    const remaining = totalLimit - totalUsed;
    skill.get('remainingPoints').setValue(remaining);
  }

  private buildSkills() {
    // Build minorsSkillBySkill map for quick access in template
    this.minorsSkillBySkill = new Map<string, FormArray<FormGroup>>();
    this.creature.skills.forEach(skill => {
      const skillForm = (this.form.get('skills') as FormArray<FormGroup>).controls
        .find(control => control.get('skillTemplateId').value === skill.skillTemplateId);
      if (!skillForm) { return; }
      const specificSkillsArray = new FormArray<FormGroup>([]);
      (skillForm.get('specificSkills') as FormArray<FormGroup>).controls.forEach(specificSkillForm => {
        specificSkillsArray.push(specificSkillForm);
      });
      this.minorsSkillBySkill.set(skill.id, specificSkillsArray);
    });
  }

  private subscribeToRefreshCreature() {
    this.subscriptionManager.add('refreshCreature', this.creatureDetailsService.refreshCreature.subscribe(async () => {
      const creature = await firstValueFrom(this.campaignService.getCreature(this.campaign.id, this.creatureId));
      // Attributes and skills are left alone: replacing their controls would detach the inputs on screen.
      ultraPatchValue(this.form, { inventory: creature.inventory, equipment: creature.equipment } as Partial<Creature> as Creature);
      // An emptied item list emits nothing by itself.
      this.form.get('inventory.items').updateValueAndValidity();
      this.applyServerValues(creature);
    }));
  }


  public incrementSpecific(skill: FormGroup, specificSkill: FormGroup): void {
    const ctrl = specificSkill.get('points');
    const current = Number(ctrl?.value ?? 0);
    const proposed = current + 1;
    ctrl?.setValue(proposed);
  }

  public decrementSpecific(skill: FormGroup, specificSkill: FormGroup): void {
    const ctrl = specificSkill.get('points');
    const current = Number(ctrl?.value ?? 0);
    const proposed = current - 1;
    ctrl?.setValue(proposed);
  }  protected readonly PropertyType = PropertyType;
}
const maxLevel = 20;
const validateSkillValue: ValidatorFn = (control: AbstractControl): ValidationErrors | null => {
  // Validation now handled at creature-level server-side. Always valid here.
  return null;
};



