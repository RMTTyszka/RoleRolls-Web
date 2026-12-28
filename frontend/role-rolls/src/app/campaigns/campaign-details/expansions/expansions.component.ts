import { ChangeDetectionStrategy, Component, inject, OnInit, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { HttpErrorResponse } from '@angular/common/http';
import { MessageService } from 'primeng/api';
import { firstValueFrom } from 'rxjs';
import { ToggleSwitch } from 'primeng/toggleswitch';
import { Campaign } from '@app/campaigns/models/campaign';
import { Expansion } from '@app/models/expansions/expansion';
import { ExpansionsService } from '@services/expansions/expansions.service';
import { canEditCampaign } from '@app/tokens/utils.funcs';

@Component({
  selector: 'rr-expansions',
  imports: [FormsModule, ToggleSwitch],
  templateUrl: './expansions.component.html',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ExpansionsComponent implements OnInit {
  public readonly expansions = signal<Expansion[]>([]);
  public readonly loaded = signal(false);
  public canEdit = false;
  private campaign: Campaign;
  private readonly route = inject(ActivatedRoute);
  private readonly service = inject(ExpansionsService);
  private readonly messages = inject(MessageService);

  async ngOnInit(): Promise<void> {
    this.campaign = this.route.snapshot.data['campaign'];
    this.canEdit = canEditCampaign(this.campaign);
    await this.load();
  }

  async toggle(expansion: Expansion, active: boolean): Promise<void> {
    // Records what the switch shows, so that reloading moves it back when the change is refused.
    this.expansions.update(list => list.map(item => item.id === expansion.id ? { ...item, active } : item));
    try {
      await firstValueFrom(this.service.setActive(this.campaign.id, expansion.id, active));
    } catch (error) {
      const usedBy: string[] | undefined = (error as HttpErrorResponse).error?.usedBy;
      if (!usedBy) {
        throw error;
      }
      this.messages.add({
        severity: 'warn',
        summary: `${expansion.name} is in use`,
        detail: `Used by: ${usedBy.join(', ')}`,
        life: 8000
      });
    } finally {
      await this.load();
    }
  }

  private async load(): Promise<void> {
    this.expansions.set(await firstValueFrom(this.service.getList(this.campaign.id)));
    this.loaded.set(true);
  }
}
