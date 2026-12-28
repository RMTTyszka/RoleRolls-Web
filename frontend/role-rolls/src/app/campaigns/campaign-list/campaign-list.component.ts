import { Component, EventEmitter, signal, TemplateRef, ViewChild, ChangeDetectionStrategy } from '@angular/core';
import { Dialog } from 'primeng/dialog';
import { Popover } from 'primeng/popover';
import { AuthenticationService } from '../../authentication/services/authentication.service';
import { ConfirmationService } from 'primeng/api';
import { ConfirmDialog } from 'primeng/confirmdialog';
import { Router } from '@angular/router';
import {finalize, Observable} from 'rxjs';
import { Campaign } from '../models/campaign';
import { RRAction } from '../../models/RROption';
import { CampaignsService } from '../services/campaigns.service';
import { FormsModule } from '@angular/forms';
import { CdkCopyToClipboard } from '@angular/cdk/clipboard';
import { GridComponent, RRColumns, RRHeaderAction } from '../../components/grid/grid.component';
import { safeCast } from '../../tokens/utils.funcs';
import { CampaignView } from '@app/models/campaigns/campaign-view';
import {GetListInput} from '@app/tokens/get-list-input';
import {PagedOutput} from '@app/models/PagedOutput';
import { InputGroupAddonModule } from 'primeng/inputgroupaddon';
import { ButtonModule } from 'primeng/button';

@Component({
  selector: 'rr-campaign-list',
  imports: [
    Dialog,
    Popover,
    FormsModule,
    CdkCopyToClipboard,
    GridComponent,
    InputGroupAddonModule,
    ButtonModule,
    ConfirmDialog
  ],
  templateUrl: './campaign-list.component.html',
  changeDetection: ChangeDetectionStrategy.Eager,
  styleUrl: './campaign-list.component.scss'
})
export class CampaignListComponent {
  @ViewChild('invitationCodeOverlay') public invitationCodeOverlay!: Popover;
  @ViewChild('invitationButton') public invitationButton!: TemplateRef<any>;

  public displayInsertInvitationCode: boolean = false;
  public invitationCode: string = '';

  public columns = signal<RRColumns[]>([
    {
      header: 'Name',
      property: 'name',
    } as RRColumns,
    {
      header: 'Template',
      property: 'templateName',
    } as RRColumns,
  ]);

  public rowActions = signal<RRAction<CampaignView>[]>([
    {
      icon: 'pi pi-arrow-circle-right',
      callBack: (entity: CampaignView) => {
        this.router.navigate([`campaigns/${entity.id}/session`]);
      },
      condition: (entity: CampaignView) => true,
      csClass: null,
      tooltip: 'Start Session',
    },
    {
      icon: 'pi pi-times-circle',
      callBack: (entity: CampaignView) => {
        this.delete(entity);
      },
      condition: (entity: CampaignView) => this.isMaster(entity.masterId),
      csClass: 'p-button-danger',
      tooltip: 'Remove',
    },
    {
      icon: 'pi pi-plus',
      callBack: (entity: CampaignView, target: any) => {
        this.invitePlayer(entity, target);
      },
      condition: (entity: CampaignView) => this.isMaster(entity.masterId),
      csClass: null,
      tooltip: 'Invite',
    },
  ]);

  public headerActions = signal<RRHeaderAction[]>([
    {
      callBack: () => this.toggleAcceptInvitation(),
      icon: 'pi pi-thumbs-up',
      condition: () => true,
      tooltip: 'Accept Invitation',
      csClass: null,
    } as RRHeaderAction,
    {
      callBack: () => this.toCampaignDetails({} as CampaignView),
      icon: 'pi pi-plus',
      condition: () => true,
      tooltip: 'Create',
      csClass: null,
    } as RRHeaderAction,
  ]);

  public refreshGrid = new EventEmitter<void>();
  public rowSelected = (campaign: CampaignView) => this.toCampaignDetails(campaign);

  constructor(
    public service: CampaignsService,
    private readonly authenticationService: AuthenticationService,
    private readonly confirmationService: ConfirmationService,
    public router: Router,
  ) {}

  ngOnInit(): void {}

  getList = (input: GetListInput) => {
    return this.service.getList(input);
  };

  public toggleAcceptInvitation() {
    this.displayInsertInvitationCode = true;
  }

  public openAcceptInvitation() {
    this.displayInsertInvitationCode = true;
  }

  public acceptInvitation() {
    this.service
      .acceptInvitation(safeCast<string>(this.invitationCode))
      .pipe(
        finalize(() => {
          this.displayInsertInvitationCode = false;
          this.invitationCode = '';
        }),
      )
      .subscribe(() => {
        this.refreshGrid.next();
      });
  }

  private invitePlayer(entity: CampaignView, target: any) {
    this.service.invitePlayer(entity.id).subscribe((code: string) => {
      this.invitationCode = code;
      this.invitationCodeOverlay.toggle(event, target);
    });
  }

  private isMaster(userId: string): boolean {
    return this.authenticationService.userId === userId;
  }

  private delete(entity: CampaignView): void {
    this.confirmationService.confirm({
      key: 'campaign-delete',
      header: `Delete ${entity.name}?`,
      message: 'The campaign and everything in it will be removed. This cannot be undone.',
      acceptLabel: 'Delete',
      rejectLabel: 'Cancel',
      accept: () => this.service.delete(entity.id).subscribe(() => this.refreshGrid.next()),
    });
  }

  private toCampaignDetails(campaign: CampaignView) {
    const id = campaign.id ?? 'new';
    this.router.navigate([`campaigns/${id}`]);
  }
}
