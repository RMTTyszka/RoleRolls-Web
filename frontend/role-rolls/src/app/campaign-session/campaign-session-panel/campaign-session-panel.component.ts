import { Component, OnDestroy, ChangeDetectionStrategy } from '@angular/core';
import { CampaignPlayer } from '@app/campaigns/models/CampaignPlayer.model';
import { CampaignScene } from '@app/campaigns/models/campaign-scene-model';
import { MenuItem } from 'primeng/api';
import { ActivatedRoute } from '@angular/router';
import { AuthenticationService } from '@app/authentication/services/authentication.service';
import { DialogService } from 'primeng/dynamicdialog';
import { forkJoin } from 'rxjs';
import { EditorAction } from '@app/models/EntityActionData';
import { Campaign } from '@app/campaigns/models/campaign';
import { CreatureCategory } from '@app/campaigns/models/CreatureCategory';
import { CampaignSessionService } from '@app/campaign-session/campaign-session.service';
import { CampaignsService } from '@app/campaigns/services/campaigns.service';
import { CreatureEditorComponent } from '@app/creatures/creature-editor/creature-editor.component';
import { Panel } from 'primeng/panel';
import { Select } from 'primeng/select';
import { SceneCreaturesComponent } from '@app/campaign-session/scene-creatures/scene-creatures.component';
import { SceneLogComponent } from '@app/campaign-session/scene-log/scene-log.component';
import { FormsModule } from '@angular/forms';
import { NgIf } from '@angular/common';
import { switchMap } from 'rxjs/operators';
import { ButtonModule } from 'primeng/button';
import { InputText } from 'primeng/inputtext';
import { Toolbar } from 'primeng/toolbar';
import { SceneBoardComponent } from '@app/campaign-session/scene-board/scene-board.component';
import { SceneInitiativeComponent } from '@app/campaign-session/scene-initiative/scene-initiative.component';

@Component({
  selector: 'rr-campaign-session-panel',
  imports: [
    Panel,
    Select,
    SceneCreaturesComponent,
    SceneLogComponent,
    FormsModule,
    NgIf,
    ButtonModule,
    InputText,
    Toolbar,
    SceneBoardComponent,
    SceneInitiativeComponent
  ],
  templateUrl: './campaign-session-panel.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './campaign-session-panel.component.scss'
})
export class CampaignSessionPanelComponent implements OnDestroy {
  public invitationCode: string;
  public get campaignId() {
    return this.campaign?.id;
  }
  public loadMe = false;
  public campaign: Campaign;
  public campaignPlayers: CampaignPlayer[] = [];

  public selectedScene: CampaignScene;
  public newSceneName: string;
  public scenes: CampaignScene[] = [];
  public menuItens: MenuItem[] = [];

  public isMaster: boolean;
  public notInvited: boolean;
  public creatureTypeEnum = CreatureCategory;

  constructor(
    private readonly route: ActivatedRoute,
    private readonly campaignService: CampaignsService,
    private readonly detailsService: CampaignSessionService,
    private readonly authenticationService: AuthenticationService,
    private readonly dialogService: DialogService,
  ) {
  }

  ngOnDestroy(): void {
    this.detailsService.clear();
  }

  ngOnInit(): void {
    this.route.data.pipe(
      switchMap(data => {
        this.campaign = data['campaign'];
        this.detailsService.campaignLoaded.next(this.campaign);
        this.isMaster = this.authenticationService.userId === this.campaign.masterId;
        return forkJoin({
          scenes: this.campaignService.getScenes(this.campaignId),
          players: this.campaignService.getPlayers(this.campaignId)
        });
      })
    ).subscribe(result => {
      this.scenes = result.scenes;
      this.campaignPlayers = result.players;
      this.notInvited = !this.campaignPlayers.some(c => c.playerId === this.authenticationService.userId);

      if (this.scenes.length > 0) {
        const currentScene = this.detailsService.currentScene;
        const selectedScene = currentScene ?
          this.scenes.find(s => s.id === currentScene.id) || this.scenes[0] :
          this.scenes[0];
        this.selectScene(selectedScene);
      }
    });

    this.menuItens = [
      {
        icon: 'fist-raised'
      } as MenuItem,
    ];

    setTimeout(() => {
      this.loadMe = true;
    }, 500);
  }

  public newScene() {
    const newScene = {
      id: crypto.randomUUID(),
      name: this.newSceneName,
      campaignId: this.campaignId
    } as CampaignScene;
    this.campaignService.addScene(this.campaignId, newScene)
      .subscribe(() => {
        this.newSceneName = '';
        this.scenes.push(newScene);
        this.selectScene(newScene);
      });
  }

  public selectScene(scene: CampaignScene) {
    this.selectedScene = scene;
    this.detailsService.sceneChanged.next(this.selectedScene);
  }

  public invitePlayer() {
    this.campaignService.invitePlayer(this.campaign.id).subscribe((code: string) => {
      this.invitationCode = code;
      if (navigator?.clipboard?.writeText) {
        navigator.clipboard.writeText(code).catch(() => {
          console.log('Invitation code:', code);
        });
      } else {
        console.log('Invitation code:', code);
      }
    });
  }

  public createHero() {
    this.dialogService.open(CreatureEditorComponent, {
      width: '100vw',
      height: '100vh',
      data: {
        campaign: this.campaign,
        action: EditorAction.create,
        creatureType: CreatureCategory.Ally,
      },
      focusOnShow: false
    });
  }
}
