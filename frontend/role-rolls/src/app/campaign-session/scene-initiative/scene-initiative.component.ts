import { ChangeDetectionStrategy, Component, Input, OnChanges, OnDestroy, OnInit, SimpleChanges } from '@angular/core';
import { NgFor, NgIf } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { ButtonModule } from 'primeng/button';
import { Panel } from 'primeng/panel';
import { Select } from 'primeng/select';
import { finalize, forkJoin, merge, Observable, Subscription, switchMap, timer } from 'rxjs';
import { AuthenticationService } from '@app/authentication/services/authentication.service';
import { Campaign } from '@app/campaigns/models/campaign';
import { CampaignScene } from '@app/campaigns/models/campaign-scene-model';
import { Creature } from '@app/campaigns/models/creature';
import { CreatureCategory } from '@app/campaigns/models/CreatureCategory';
import { CampaignsService } from '@app/campaigns/services/campaigns.service';
import { CampaignSessionService } from '../campaign-session.service';
import { SceneInitiativeApiService } from './scene-initiative-api.service';
import { SceneInitiativeEntry } from './scene-initiative.model';

@Component({
  selector: 'rr-scene-initiative',
  imports: [NgFor, NgIf, FormsModule, Panel, ButtonModule, Select],
  templateUrl: './scene-initiative.component.html',
  styleUrl: './scene-initiative.component.scss',
  changeDetection: ChangeDetectionStrategy.Eager
})
export class SceneInitiativeComponent implements OnChanges, OnInit, OnDestroy {
  @Input() public campaign: Campaign | null = null;
  @Input() public scene: CampaignScene | null = null;
  @Input() public isMaster = false;
  @Input() public readOnly = false;
  public entries: SceneInitiativeEntry[] = [];
  public creatures: Creature[] = [];
  public selectedCreatureId: string | null = null;
  public loading = false;
  public mutating = false;
  public errorMessage = '';
  private scope = new Subscription();
  private readonly subscriptions = new Subscription();
  private refreshPending = false;

  constructor(
    private readonly api: SceneInitiativeApiService,
    private readonly campaigns: CampaignsService,
    private readonly session: CampaignSessionService,
    private readonly authentication: AuthenticationService
  ) {}

  public get busy(): boolean { return this.loading || this.mutating; }

  public get hasScene(): boolean {
    return !!this.campaign?.id && !!this.scene?.id && this.scene.campaignId === this.campaign.id;
  }

  public get configured(): boolean {
    const id = this.campaign?.campaignTemplate?.iniciativePropertyId;
    return !!id && id !== '00000000-0000-0000-0000-000000000000';
  }

  public get propertyName(): string {
    const template = this.campaign?.campaignTemplate;
    const properties = [...(template?.attributes ?? []), ...(template?.skills ?? []),
      ...(template?.skills ?? []).flatMap(skill => skill.specificSkillTemplates ?? []),
      ...(template?.defenses ?? []), ...(template?.vitalities ?? [])];
    return properties.find(property => property.id === template?.iniciativePropertyId)?.name ?? 'Propriedade configurada';
  }

  public get eligibleCreatures(): Creature[] {
    return this.creatures.filter(creature => this.canRollCreature(creature.id));
  }

  public ngOnChanges(changes: SimpleChanges): void {
    if (!changes['campaign'] && !changes['scene']) return;
    // Cancel old HTTP subscriptions as well as the old scene's refresh timer.
    this.scope.unsubscribe();
    this.scope = new Subscription();
    this.refreshPending = false;
    this.entries = [];
    this.creatures = [];
    this.selectedCreatureId = null;
    this.errorMessage = '';
    this.loading = false;
    this.mutating = false;
    if (this.hasScene) {
      this.refresh();
      this.scope.add(timer(15000, 15000).subscribe(() => this.refresh()));
    }
  }

  public ngOnInit(): void {
    this.subscriptions.add(merge(this.session.heroAddedToScene, this.session.heroRemovedToScene,
      this.session.monsterAddedToScene, this.session.monsterRemovedToScene).subscribe(() => this.refresh()));
  }

  public ngOnDestroy(): void {
    this.scope.unsubscribe();
    this.subscriptions.unsubscribe();
  }

  public refresh(): void {
    if (!this.hasScene) return;
    if (this.busy) { this.refreshPending = true; return; }
    this.loading = true;
    this.scope.add(forkJoin({
      entries: this.api.getInitiative(this.campaign.id, this.scene.id),
      allies: this.campaigns.getSceneCreatures(this.campaign.id, this.scene.id, CreatureCategory.Ally),
      enemies: this.campaigns.getSceneCreatures(this.campaign.id, this.scene.id, CreatureCategory.Enemy)
    }).pipe(finalize(() => {
      this.loading = false;
      this.drainPendingRefresh();
    })).subscribe({
      next: result => {
        this.setEntries(result.entries);
        this.creatures = [...new Map([...result.allies, ...result.enemies].map(creature => [creature.id, creature])).values()];
        if (!this.eligibleCreatures.some(creature => creature.id === this.selectedCreatureId)) this.selectedCreatureId = null;
        this.errorMessage = '';
      },
      error: () => this.errorMessage = 'Não foi possível carregar a iniciativa. Use Atualizar para tentar novamente.'
    }));
  }

  public canRollCreature(creatureId: string): boolean {
    const creature = this.creatures.find(item => item.id === creatureId);
    return !this.readOnly && !!creature && (this.isMaster || (!!this.authentication.userId && creature.ownerId === this.authentication.userId));
  }

  public rollAll(): void {
    if (!this.hasScene || !this.configured || this.readOnly || !this.isMaster || this.busy || !this.creatures.length) return;
    this.mutate(this.api.rollAll(this.campaign.id, this.scene.id));
  }

  public rollCreature(creatureId: string | null = this.selectedCreatureId): void {
    if (!this.hasScene || !this.configured || this.busy || !creatureId || !this.canRollCreature(creatureId)) return;
    this.mutate(this.api.rollCreature(this.campaign.id, this.scene.id, creatureId));
  }

  public removeCreature(creatureId: string): void {
    if (!this.hasScene || this.readOnly || !this.isMaster || this.busy || !this.entries.some(entry => entry.creatureId === creatureId)) return;
    this.mutate(this.api.removeCreature(this.campaign.id, this.scene.id, creatureId));
  }

  private mutate(operation: Observable<unknown>): void {
    this.mutating = true;
    this.errorMessage = '';
    const campaignId = this.campaign.id;
    const sceneId = this.scene.id;
    this.scope.add(operation.pipe(
      // Single-creature rolls can change every position, including server-resolved ties.
      switchMap(() => this.api.getInitiative(campaignId, sceneId)),
      finalize(() => {
        this.mutating = false;
        this.drainPendingRefresh();
      })
    ).subscribe({
      next: entries => this.setEntries(entries),
      error: () => this.errorMessage = 'Não foi possível confirmar a ordem de iniciativa. Atualize antes de repetir a ação.'
    }));
  }

  private setEntries(entries: SceneInitiativeEntry[]): void {
    this.entries = [...entries].sort((left, right) => left.position - right.position);
  }

  private drainPendingRefresh(): void {
    if (!this.scope.closed && this.refreshPending) {
      this.refreshPending = false;
      this.refresh();
    }
  }

  public trackEntry(_index: number, entry: SceneInitiativeEntry): string { return entry.creatureId; }
}
