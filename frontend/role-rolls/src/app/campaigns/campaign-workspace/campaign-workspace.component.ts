import { Component, inject, input, ChangeDetectionStrategy } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { Tab, TabList, TabPanel, TabPanels, Tabs } from 'primeng/tabs';
import {
  CampaignItemConfigurationComponent
} from '@app/campaigns/campaign-details/campaign-item-configuration/campaign-item-configuration.component';
import { CampaignItensComponent } from '@app/campaigns/campaign-details/campaign-itens/campaign-itens.component';
import { CampaignTemplateComponent } from '@app/campaigns/campaign-details/campaign-template/campaign-template.component';
import { CreatureTypesComponent } from '@app/campaigns/campaign-details/creature-types/creature-types.component';
import { ArchetypesComponent } from '@app/campaigns/campaign-details/archetypes/archetypes.component';
import {
  CampaignCreaturesComponent
} from '@app/campaigns/campaign-details/campaign-creatures/campaign-creatures.component';
import { CreatureCategory } from '@app/campaigns/models/CreatureCategory';
import { EncountersComponent } from '@app/encounters/components/encounters/encounters.component';
import {
  CampaignSessionPanelComponent
} from '@app/campaign-session/campaign-session-panel/campaign-session-panel.component';
import {
  CampaignCreatureConditionsComponent
} from '@app/campaigns/campaign-details/campaign-creature-conditions/campaign-creature-conditions.component';

import { ExpansionsComponent } from '@app/campaigns/campaign-details/expansions/expansions.component';

@Component({
  selector: 'rr-campaign-workspace',
  standalone: true,
  imports: [
    TabPanel,
    CampaignItemConfigurationComponent,
    CampaignItensComponent,
    CampaignTemplateComponent,
    Tabs,
    TabPanels,
    TabList,
    Tab,
    CreatureTypesComponent,
    ArchetypesComponent,
    CampaignCreaturesComponent,
    EncountersComponent,
    CampaignSessionPanelComponent,
    CampaignCreatureConditionsComponent,
    ExpansionsComponent
  ],
  templateUrl: './campaign-workspace.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './campaign-workspace.component.scss'
})
export class CampaignWorkspaceComponent {
  public readonly showSessionTab = input(false);
  public activeTab = 'template';
  public isMaster = false;
  public hasExpansions = false;
  private readonly route = inject(ActivatedRoute);

  ngOnInit(): void {
    this.isMaster = Boolean(this.route.snapshot.data['campaign']?.isMaster);
    // Only default campaigns are shared, and only they have expansions.
    this.hasExpansions = Boolean(this.route.snapshot.data['campaign']?.campaignTemplate?.default);
    if (this.showSessionTab()) {
      this.activeTab = 'session';
    }
  }

  protected readonly CreatureCategory = CreatureCategory;
}
