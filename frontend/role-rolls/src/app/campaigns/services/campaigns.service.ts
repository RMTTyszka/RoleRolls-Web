import {HttpClient, HttpParams, HttpResponse } from '@angular/common/http';
import {Injectable, Injector} from '@angular/core';
import {Observable, of} from 'rxjs';
import {switchMap, tap} from 'rxjs/operators';
import { AuthenticationService } from '../../authentication/services/authentication.service';
import { Campaign } from '../models/campaign';
import {v4 as uuidv4} from 'uuid';
import { CreatureCategory } from 'app/campaigns/models/CreatureCategory';
import { Creature } from 'app/campaigns/models/creature';
import { TakeDamageApiInput } from '../models/TakeDamageApiInput';
import { CampaignScene } from '../models/campaign-scene-model';
import { SceneCreature } from '../models/scene-creature.model';
import { SimulateCdInput } from '../models/SimulateCdInput';
import { SimulateCdResult } from '../models/simulate-cd-result';
import { RollInput } from '../models/RollInput';
import { Roll } from '../models/pocket-roll.model';
import { CampaignPlayer } from '../models/CampaignPlayer.model';
import { AcceptInvitationInput } from '../models/accept-invitation-input';
import { PagedOutput } from '../../models/PagedOutput';
import { AttackInput } from '../models/TakeDamangeInput';
import { CombatManeuverInput, CombatManeuvers } from '../models/combat-maneuvers';
import { EvadeInput, EvadeResult, SpecialAttackInput, SpecialAttackResult } from '../models/combat-actions';
import { TemplateImportInput } from '../models/TemplateImportInput';
import { safeCast } from '../../tokens/utils.funcs';
import { ItemConfigurationModel } from '../models/item-configuration-model';
import { BaseCrudService } from '../../services/base-service/base-crud-service';
import {
  AttributeTemplate,
  CampaignTemplate,
  CreatureCondition,
  DefenseTemplate,
  VitalityTemplate,
  SpecificSkillsTemplate,
  SkillTemplate
} from 'app/campaigns/models/campaign.template';
import { CampaignView } from '@app/models/campaigns/campaign-view';
import {RR_API} from '@app/tokens/loh.api';

@Injectable({
  providedIn: 'root'
})
export class CampaignsService {
  public path() {
  return 'campaigns'
};
  protected get completePath(): string {
    return RR_API.backendUrl + this.path();
  }
  constructor(
    private http: HttpClient,
    private authenticationService: AuthenticationService,
  ) {
   }

   public getNew(): Observable<Campaign> {
    const campaignModel = {
      id: uuidv4(),
      name: 'New Campaign',
      campaignTemplate: new CampaignTemplate(),
      masterId: safeCast<string>(this.authenticationService.userId),
      copy: false,
      campaignTemplateId: null,
      itemConfiguration: new ItemConfigurationModel(),
      isMaster: true
    } as Campaign;
      return of<Campaign>(campaignModel);
   }

  getList(query: { [key: string]: any }): Observable<PagedOutput<CampaignView>> {
    const params = Object.entries(query).reduce((httpParams, [key, value]) => {
      if (value !== undefined && value !== null) {
        return httpParams.set(key, value.toString());
      }
      return httpParams;
    }, new HttpParams());
    return this.http.get<PagedOutput<CampaignView>>(`${RR_API.backendUrl}${this.path()}`, { params });
  }
  get(id: string): Observable<Campaign> {
    return this.http.get<Campaign>(RR_API.backendUrl + this.path() + `/${id}`);
  }
  create(entity: Campaign): Observable<Campaign> {
    return this.http.post<never>(`${RR_API.backendUrl}${this.path()}`, entity).pipe(
      switchMap(() =>
        this.get(entity.id)
      )
    );
  }
  update(entity: Campaign): Observable<never> {
    return this.http.put<never>( RR_API.backendUrl + this.path() + `/${entity.id}`, entity);
  }
  public updateInitiativeProperty(templateId: string, propertyId: string): Observable<void> {
    const path = `${RR_API.backendUrl}campaign-templates/${templateId}`;
    // The template PUT replaces nested collections. Never send the editor's stale arrays.
    return this.http.get<CampaignTemplate>(path).pipe(
      switchMap(template => this.http.put<void>(path, { ...template, iniciativePropertyId: propertyId }))
    );
  }
  delete(id: string): Observable<never> {
    return this.http.delete<never>(RR_API.backendUrl + this.path() + `/${id}`);
  }

   public addAttribute(campaignId: string, attribute: AttributeTemplate): Observable<never> {
    return this.http.post<never>(`${this.completePath}/${campaignId}/attributes`, attribute);
   }
   public updateAttribute(campaignId: string, attributeId: string, attribute: AttributeTemplate): Observable<never> {
    return this.http.put<never>(`${this.completePath}/${campaignId}/attributes/${attributeId}`, attribute);
   }
   public removeAttribute(campaignId: string, attributeId: string): Observable<never> {
    return this.http.delete<never>(`${this.completePath}/${campaignId}/attributes/${attributeId}`);
   }

   // Unified skill endpoints (use attributeless routes)
   public addAttributelessSkill(campaignId: string, skill: SkillTemplate): Observable<never> {
    return this.http.post<never>(`${this.completePath}/${campaignId}/attributeless-skills`, skill);
   }
   public updateAttributelessSkill(campaignId: string, skill: SkillTemplate): Observable<never> {
    return this.http.put<never>(`${this.completePath}/${campaignId}/attributeless-skills/${skill.id}`, skill);
   }
   public removeAttributelessSkill(campaignId: string, skill: SkillTemplate): Observable<never> {
    return this.http.delete<never>(`${this.completePath}/${campaignId}/attributeless-skills/${skill.id}`);
   }
   // Minor skills under unified route
   public addSpecificSkill(campaignId: string, skillId: string, specificSkill: SpecificSkillsTemplate): Observable<never> {
    return this.http.post<never>(`${this.completePath}/${campaignId}/attributeless-skills/${skillId}/minor-skills`, specificSkill);
  }

   public updateSpecificSkill(campaignId: string, skillId: string, specificSkillId: string, specificSkill: SpecificSkillsTemplate): Observable<never> {
    return this.http.put<never>(`${this.completePath}/${campaignId}/attributeless-skills/${skillId}/minor-skills/${specificSkillId}`, specificSkill);
  }
   public removeSpecificSkill(campaignId: string, skillId: string, specificSkillId: string): Observable<never> {
    return this.http.delete<never>(`${this.completePath}/${campaignId}/attributeless-skills/${skillId}/minor-skills/${specificSkillId}`);
  }

  public addVitality(campaignId: string, vitality: VitalityTemplate): Observable<never> {
    return this.http.post<never>(`${this.completePath}/${campaignId}/vitalities`, vitality);
   }
   public updateVitality(campaignId: string, vitalityId: string, vitality: VitalityTemplate): Observable<never> {
    return this.http.put<never>(`${this.completePath}/${campaignId}/vitalities/${vitalityId}`, vitality);
   }
  public removeVitality(campaignId: string, vitalityId: string): Observable<never> {
    return this.http.delete<never>(`${this.completePath}/${campaignId}/vitalities/${vitalityId}`);
   }

  public addCreatureCondition(campaignId: string, creatureCondition: CreatureCondition): Observable<never> {
    return this.http.post<never>(`${this.completePath}/${campaignId}/creature-conditions`, creatureCondition);
  }

  public updateCreatureCondition(campaignId: string, creatureConditionId: string,
    creatureCondition: CreatureCondition): Observable<never> {
    return this.http.put<never>(
      `${this.completePath}/${campaignId}/creature-conditions/${creatureConditionId}`,
      creatureCondition);
  }

  public removeCreatureCondition(campaignId: string, creatureConditionId: string): Observable<never> {
    return this.http.delete<never>(`${this.completePath}/${campaignId}/creature-conditions/${creatureConditionId}`);
  }

   public addDefense(campaignId: string, defense: DefenseTemplate) {
    return this.http.post<never>(`${this.completePath}/${campaignId}/defenses`, defense);
  }
  public updateDefense(campaignId: string, defenseId: string, defense: DefenseTemplate): Observable<never> {
    return this.http.put<never>(`${this.completePath}/${campaignId}/defenses/${defenseId}`, defense);
   }
   public removeDefense(campaignId: string, defenseId: string): Observable<never> {
    return this.http.delete<never>(`${this.completePath}/${campaignId}/defenses/${defenseId}`);
   }

   public getCreatureTemplate(id: string): Observable<CampaignTemplate> {
    return this.http.get<CampaignTemplate>(`${RR_API.backendUrl}creature-templates/${id}`);
  }
  public getCreatures(campaignId: string, creatureCategory: CreatureCategory, onlyTemplates?: boolean): Observable<PagedOutput<Creature>> {
    let params = new HttpParams()
      .set('creatureCategory', creatureCategory)
      .set('maxResultCount', 999);

    if (onlyTemplates !== undefined && onlyTemplates !== null) {
      params = params.set('onlyTemplates', onlyTemplates);
    }

    return this.http.get<PagedOutput<Creature>>(`${this.completePath}/${campaignId}/creatures`, {
      params
    });
  }
  public getCreature(campaignId: string, creatureId: string): Observable<Creature> {
    return this.http.get<Creature>(`${this.completePath}/${campaignId}/creatures/${creatureId}`);
  }
  public instantiateNewCreature(campaignId: string, creatureType: CreatureCategory):  Observable<Creature> {
    const params = new HttpParams().set('creatureCategory', creatureType)
    return this.http.get<Creature>(`${this.completePath}/${campaignId}/creatures/new`, {
      params
    }, );
  }
  public createCreature(campaignId: string, creature: Creature) {
    return this.http.post<never>(`${this.completePath}/${campaignId}/creatures`, creature);
  }
  public updateCreature(campaignId: string, creature: Creature) {
    return this.http.put<never>(`${this.completePath}/${campaignId}/creatures/${creature.id}`, creature);
  }
  public levelUpCreature(campaignId: string, creatureId: string): Observable<Creature> {
    return this.http.post<Creature>(`${this.completePath}/${campaignId}/creatures/${creatureId}/level-up`, {});
  }
  public takeDamage(campaignId: string, sceneId: string, creatureId: string, input: TakeDamageApiInput) {
    return this.http.post<never>(`${this.completePath}/${campaignId}/scenes/${sceneId}/creatures/${creatureId}/damage`, input);
  }
  public heal(campaignId: string, sceneId: string, creatureId: string, input: TakeDamageApiInput) {
    return this.http.post<never>(`${this.completePath}/${campaignId}/scenes/${sceneId}/creatures/${creatureId}/heal`, input);
  }
  public getScenes(campaignId: string): Observable<CampaignScene[]> {
    return this.http.get<CampaignScene[]>(`${this.completePath}/${campaignId}/scenes`);
  }

  public addScene(campaignId: string, newScene: CampaignScene): Observable<CampaignScene> {
    return this.http.post<never>(`${this.completePath}/${campaignId}/scenes`, newScene);
  }

  public removeScene(campaignId: string, sceneId: string): Observable<CampaignScene> {
    return this.http.delete<never>(`${this.completePath}/${campaignId}/scenes/${sceneId}`);
  }
  public getSceneCreatures(campaignId: string, sceneId: string, creatureType: CreatureCategory): Observable<Creature[]> {
    const params = new HttpParams().set('creatureCategory', creatureType);
    return this.http.get<Creature[]>(`${this.completePath}/${campaignId}/scenes/${sceneId}/creatures`, { params});
  }
  public addHeroToScene(campaignId: string, sceneId: string, input: SceneCreature) {
    input.creatureType = CreatureCategory.Ally;
    return this.http.post<never>(`${this.completePath}/${campaignId}/scenes/${sceneId}/creatures`, [input]);
  }
  public addMonsterToScene(campaignId: string, sceneId: string, input: SceneCreature) {
    input.creatureType = CreatureCategory.Enemy;
    return this.http.post<never>(`${this.completePath}/${campaignId}/scenes/${sceneId}/creatures`, [input]);
  }
  public removeCreatureFromScene(campaignId: string, sceneId: string, creatureId: string) {
    return this.http.delete<never>(`${this.completePath}/${campaignId}/scenes/${sceneId}/creatures/${creatureId}`);
  }

  public simulateCd(campaignId: string, sceneId: string, input: SimulateCdInput): Observable<SimulateCdResult[]> {
    return this.http.post<SimulateCdResult[]>(`${this.completePath}/${campaignId}/scenes/${sceneId}/creatures/${input.creatureId}/roll-simulations`, input)
  }
  public rollForCreature(campaignId: string, sceneId: string, creatureId: string, rollInput: RollInput) {
    return this.http.post<never>(`${this.completePath}/${campaignId}/scenes/${sceneId}/creatures/${creatureId}/rolls`, rollInput, {observe: 'response'})
    .pipe(
      switchMap((response: HttpResponse<never>) => {
        const location = response.headers.get('Location')
        return this.http.get<Roll>(safeCast<string>(location))
      }))
  }

  public getPlayers(campaignId: string): Observable<CampaignPlayer[]> {
    return this.http.get<CampaignPlayer[]>(`${this.completePath}/${campaignId}/players`, {});
  }
  public invitePlayer(campaignId: string): Observable<string> {
    return this.http.post<string>(`${this.completePath}/${campaignId}/players`, {});
  }
  public acceptInvitation(invitationCode: string): Observable<never> {
    const input = {
      invitationCode: invitationCode
    } as AcceptInvitationInput;
    return this.http.put<never>(`${this.completePath}/invitations`, input);
  }


  public getSceneRolls(campaignId: string, sceneId: string, skipCount: number, maxResultCount: number) {
    const params = new HttpParams().set('skipCount', skipCount).set('maxResultCount', maxResultCount);
    return this.http.get<PagedOutput<Roll>>(`${this.completePath}/${campaignId}/scenes/${sceneId}/rolls`, {params});
  }

  public attack(campaignId: string, sceneId: string, creatureId: string, input: AttackInput) {
    return this.http.post<never>(`${this.completePath}/${campaignId}/scenes/${sceneId}/creatures/${creatureId}/attacks`, input);
  }

  public getManeuvers(campaignId: string, sceneId: string) {
    return this.http.get<CombatManeuvers>(`${this.completePath}/${campaignId}/scenes/${sceneId}/maneuvers`);
  }

  /** Takes a full action maneuver, or ends the current one when no maneuver is given. */
  public useManeuver(campaignId: string, sceneId: string, creatureId: string, input: CombatManeuverInput) {
    return this.http.put<void>(`${this.completePath}/${campaignId}/scenes/${sceneId}/creatures/${creatureId}/maneuver`, input);
  }

  public evade(campaignId: string, sceneId: string, defenderId: string, input: EvadeInput) {
    return this.http.post<EvadeResult>(`${this.completePath}/${campaignId}/scenes/${sceneId}/creatures/${defenderId}/evades`, input);
  }

  public specialAttack(campaignId: string, sceneId: string, creatureId: string, input: SpecialAttackInput) {
    return this.http.post<SpecialAttackResult>(`${this.completePath}/${campaignId}/scenes/${sceneId}/creatures/${creatureId}/special-attacks`, input);
  }

  importTemplate(template: TemplateImportInput) {
    return this.http.post<never>(`${this.completePath}/campaigns/import`, template);
  }
}

