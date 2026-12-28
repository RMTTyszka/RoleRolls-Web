import { Component, Input, ChangeDetectionStrategy } from '@angular/core';
import { EquipInput } from '@app/models/creatures/equip-input';
import { firstValueFrom } from 'rxjs';
import {EquipableSlot} from '@app/models/itens/equipable-slot';
import {ItemModel} from '@app/models/itens/instances/item-model';
import { ItemType } from '@app/models/itens/ItemTemplateModel';
import { createForm } from '@app/tokens/EditorExtension';
import { UntypedFormArray, UntypedFormGroup } from '@angular/forms';
import { ItemInstantiatorComponent } from '@app/itens/item-instantiator/item-instantiator.component';
import { debounceTime } from 'rxjs/operators';
import { CreatureDetailsService } from '@app/creatures/creature-details.service';
import { DialogService } from 'primeng/dynamicdialog';
import { ItemInstanceService } from '@services/itens/instances/item-instance.service';
import { ConfirmationService, ConfirmEventType } from 'primeng/api';
import { ConfirmDialog } from 'primeng/confirmdialog';
import { Creature } from '@app/campaigns/models/creature';
import { SubscriptionManager } from '@app/tokens/subscription-manager';
import { Panel } from 'primeng/panel';
import {
  CreatureEquipmentComponent
} from '@app/creatures/creature-editor/creature-equipment/creature-equipment.component';
import { TableModule } from 'primeng/table';
import { ButtonModule } from 'primeng/button';
import { NgIf } from '@angular/common';
import { Tooltip } from 'primeng/tooltip';

@Component({
  selector: 'rr-creature-inventory',
  imports: [
    ConfirmDialog,
    Panel,
    CreatureEquipmentComponent,
    TableModule,
    ButtonModule,
    NgIf,
    Tooltip
  ],
  templateUrl: './creature-inventory.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './creature-inventory.component.scss'
})
export class CreatureInventoryComponent {

  @Input() public form: UntypedFormGroup;
  public itens: ItemModel[] = [];
  public itemType = ItemType;
  public subscriptionManager = new SubscriptionManager();
  @Input() public creature: Creature;
  @Input() public campaignId: string;
  public get itensArray() {
    return this.form?.get('inventory.items') as UntypedFormArray;
  }
  constructor(
    private itemInstanceService: ItemInstanceService,
    private dialogService: DialogService,
    private confirmationService: ConfirmationService,
    private creatureDetailsService: CreatureDetailsService,
  ) {
  }

  public ngOnInit(): void {
    this.populateItens();
    this.subscriptionManager.add('itensArray', this.itensArray.valueChanges
      .pipe(debounceTime(100))
      .subscribe(() => {
        this.populateItens();
      }));
  }
  public instanteItem() {
    this.dialogService.open(ItemInstantiatorComponent, {
      width: '80%',
      height: '95%',
      baseZIndex: 10000,
      data: {
        creature: this.creature,
        campaignId: this.campaignId
      }
    }).onClose.subscribe((item: ItemModel) => {
      if (item) {
        const newItemForm = new UntypedFormGroup({});
        createForm(newItemForm, item);
        this.itensArray.push(newItemForm);
      }
    });
  }
  ngOnDestroy(): void {
    this.subscriptionManager.clear();
  }

  private populateItens() {
    this.itens = this.itensArray.value;
  }

  async remove(item: ItemModel, index: number) {
    this.confirmationService.confirm({
      key: 'inventory',
      header: 'Remove Item?',
      acceptLabel: 'Confirm',
      rejectLabel: 'Cancel',
      message: 'The item will be destroyed',

      accept: async () => {
        await this.itemInstanceService.removeItem(this.campaignId, this.creature.id, item.id).toPromise();
        this.itensArray.removeAt(index);
      }
    });

  }

  equip(item: ItemModel, index: number) {
    switch (item.template.type) {
      case ItemType.Consumable:
        break;
      case ItemType.Weapon:
        this.equipWeapon(item, index);
        break;
      case ItemType.Armor:
        break;
    }
  }

  private equipWeapon(item: ItemModel, index: number) {
    this.confirmationService.confirm({
      key: 'inventory',
      header: 'Equip ' + item.name,
      acceptLabel: 'MainHand',
      rejectLabel: 'OffHand',
      message: 'In which hand would you like to equip it?',

      accept: async () => {
        await this.equipItem(index, {
          itemId: item.id,
          slot: EquipableSlot.MainHand
        } as EquipInput);
      },
      // The second button reuses "reject". Closing the dialog arrives here too, as CANCEL.
      reject: async (type?: unknown) => {
        if (type === ConfirmEventType.REJECT) {
          await this.equipItem(index, {
            itemId: item.id,
            slot: EquipableSlot.OffHand
          } as EquipInput);
        }
      }
    });
  }
  private async equipItem(index: number, input: EquipInput) {
    await firstValueFrom(this.itemInstanceService.equip(this.campaignId, this.creature.id, input));
    this.creatureDetailsService.refreshCreature.next();
  }
}
