import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { AuthenticationService } from '@app/authentication/services/authentication.service';
import { Campaign } from '@app/campaigns/models/campaign';
import { CampaignTemplate } from '@app/campaigns/models/campaign.template';
import { Creature } from '@app/campaigns/models/creature';
import { CampaignSessionService } from '../campaign-session.service';
import { RR_API } from '@app/tokens/loh.api';
import { SceneInitiativeComponent } from './scene-initiative.component';

describe('SceneInitiativeComponent', () => {
  let fixture: ComponentFixture<SceneInitiativeComponent>;
  let component: SceneInitiativeComponent;
  let http: HttpTestingController;
  let session: CampaignSessionService;
  const path = `${RR_API.backendUrl}campaigns/campaign/scenes/scene/initiative`;
  const hero = { id: 'hero', name: 'Ari', ownerId: 'player' } as Creature;
  const enemy = { id: 'enemy', name: 'Raider', ownerId: 'master' } as Creature;
  const first = { creatureId: 'hero', creatureName: 'Ari', position: 1, score: 16, propertyValue: 3, diceResults: [16, 8, 4, 2] };
  const second = { creatureId: 'enemy', creatureName: 'Raider', position: 2, score: 16, propertyValue: 3, diceResults: [16, 1, 6, 4] };
  let campaign: Campaign;

  beforeEach(async () => {
    campaign = { id: 'campaign', name: 'Campaign', isMaster: true, campaignTemplateId: 'template', copy: true,
      masterId: 'master', campaignTemplate: Object.assign(new CampaignTemplate(), {
      iniciativePropertyId: 'agility', attributes: [{ id: 'agility', name: 'Agilidade' }]
    }) } as Campaign;
    await TestBed.configureTestingModule({
      imports: [SceneInitiativeComponent],
      providers: [provideHttpClient(), provideHttpClientTesting(),
        { provide: AuthenticationService, useValue: { userId: 'player' } }]
    }).compileComponents();
    http = TestBed.inject(HttpTestingController);
    session = TestBed.inject(CampaignSessionService);
    fixture = TestBed.createComponent(SceneInitiativeComponent);
    component = fixture.componentInstance;
    fixture.componentRef.setInput('campaign', campaign);
    fixture.componentRef.setInput('scene', { id: 'scene', campaignId: 'campaign', name: 'Arena' });
    fixture.componentRef.setInput('isMaster', true);
    fixture.detectChanges();
  });
  afterEach(() => { fixture.destroy(); http.verify({ ignoreCancelled: true }); vi.useRealTimers(); });

  function flushLoad(entries = [first, second], sceneId = 'scene') {
    http.expectOne(`${RR_API.backendUrl}campaigns/campaign/scenes/${sceneId}/initiative`).flush(entries);
    const requests = http.match(request => request.url.endsWith(`/scenes/${sceneId}/creatures`));
    for (const request of requests) {
      if (!request.cancelled) request.flush(request.request.params.get('creatureCategory') === '0' ? [hero] : [enemy]);
    }
    fixture.detectChanges();
  }

  it('renders persisted order, property and original dice, using position for ties', () => {
    flushLoad([second, first]);
    const rows = [...fixture.nativeElement.querySelectorAll('tbody tr')] as HTMLElement[];
    expect(rows[0].textContent).toContain('Ari');
    expect(rows[1].textContent).toContain('Raider');
    expect(rows[0].textContent).toContain('16, 8, 4, 2');
    expect(fixture.nativeElement.textContent).toContain('Agilidade');
    expect(component.entries.map(entry => entry.creatureId)).toEqual(['hero', 'enemy']);
  });

  it('rolls everyone and rereads the authoritative list', () => {
    flushLoad();
    (fixture.nativeElement.querySelector('[data-action="roll-all"] button') as HTMLButtonElement).click();
    http.expectOne({ method: 'POST', url: `${path}/roll-all` }).flush([first]);
    http.expectOne({ method: 'GET', url: path }).flush([first]);
    expect(component.entries).toEqual([first]);
  });

  it('rereads all positions after rolling one creature, without local tie breaking', () => {
    flushLoad();
    component.rollCreature('hero');
    http.expectOne({ method: 'POST', url: `${path}/hero/roll` }).flush({ ...first, position: 2 });
    http.expectOne(path).flush([{ ...second, position: 1 }, { ...first, position: 2 }]);
    expect(component.entries.map(entry => entry.creatureId)).toEqual(['enemy', 'hero']);
  });

  it('removes initiative without removing a scene creature', () => {
    flushLoad();
    component.removeCreature('hero');
    http.expectOne({ method: 'DELETE', url: `${path}/hero` }).flush(null);
    http.expectOne(path).flush([{ ...second, position: 1 }]);
    expect(component.entries[0].creatureId).toBe('enemy');
    http.expectNone(request => request.url.includes('/creatures/') && request.method === 'DELETE');
  });

  it('lets a player roll only their creatures and hides master controls', () => {
    flushLoad();
    fixture.componentRef.setInput('isMaster', false);
    fixture.detectChanges();
    expect(component.eligibleCreatures.map(creature => creature.id)).toEqual(['hero']);
    expect(fixture.nativeElement.querySelector('[data-action="roll-all"]')).toBeNull();
    component.rollAll();
    component.rollCreature('enemy');
    component.removeCreature('hero');
    http.expectNone(request => request.method !== 'GET');
    component.rollCreature('hero');
    http.expectOne(`${path}/hero/roll`).flush(first);
    http.expectOne(path).flush([first]);
  });

  it('prevents spectator mutations and rolls without a configured property', () => {
    flushLoad([]);
    fixture.componentRef.setInput('readOnly', true);
    fixture.detectChanges();
    component.rollAll(); component.rollCreature('hero'); component.removeCreature('hero');
    http.expectNone(request => request.method !== 'GET');
    fixture.componentRef.setInput('readOnly', false);
    campaign.campaignTemplate.iniciativePropertyId = null;
    fixture.detectChanges();
    component.rollAll(); component.rollCreature('hero');
    http.expectNone(request => request.method !== 'GET');
    expect(fixture.nativeElement.textContent).toContain('Configure a propriedade');
  });

  it('blocks duplicate requests and preserves the list on mutation failure', () => {
    flushLoad();
    component.rollAll(); component.rollAll(); component.removeCreature('hero');
    http.expectOne(`${path}/roll-all`).flush({}, { status: 500, statusText: 'Server Error' });
    fixture.detectChanges();
    expect(component.entries).toEqual([first, second]);
    expect(component.busy).toBe(false);
    expect(fixture.nativeElement.querySelector('[role="alert"]')).not.toBeNull();
  });

  it('cancels an old scene request and clears state when switching scenes', () => {
    const oldRequest = http.expectOne(path);
    fixture.componentRef.setInput('scene', { id: 'next', campaignId: 'campaign', name: 'Next' });
    fixture.detectChanges();
    expect(oldRequest.cancelled).toBe(true);
    expect(component.entries).toEqual([]);
    flushLoad([second], 'next');
    expect(component.entries).toEqual([second]);
  });

  it('refreshes after creatures change and periodically without rerolling', async () => {
    flushLoad();
    session.heroAddedToScene.next();
    flushLoad();
    vi.useFakeTimers();
    // Create a fresh scene subscription with the fake clock active.
    fixture.componentRef.setInput('scene', { id: 'next', campaignId: 'campaign', name: 'Next' });
    fixture.detectChanges(); flushLoad([], 'next');
    await vi.advanceTimersByTimeAsync(15000);
    flushLoad([first], 'next');
    http.expectNone(request => request.method !== 'GET');
    fixture.destroy();
    await vi.advanceTimersByTimeAsync(30000);
    http.expectNone(() => true);
  });

  it('shows initial loading failures and supports retry', () => {
    http.expectOne(path).flush({}, { status: 404, statusText: 'Not Found' });
    fixture.detectChanges();
    expect(fixture.nativeElement.querySelector('[role="alert"]')).not.toBeNull();
    component.refresh(); flushLoad([]);
    expect(component.errorMessage).toBe('');
    expect(fixture.nativeElement.textContent).toContain('Nenhuma iniciativa');
  });

  it('queues participant changes during a roll and refreshes candidates afterwards', () => {
    flushLoad();
    component.rollCreature('hero');
    session.monsterRemovedToScene.next();
    http.expectOne(`${path}/hero/roll`).flush(first);
    http.expectOne(path).flush([first]);
    http.expectOne(path).flush([first]);
    for (const request of http.match(request => request.url.endsWith('/scene/creatures'))) {
      request.flush(request.request.params.get('creatureCategory') === '0' ? [hero] : []);
    }
    expect(component.creatures.map(creature => creature.id)).toEqual(['hero']);
    expect(component.busy).toBe(false);
  });

  it('cancels an in-flight mutation when moving to another scene', () => {
    flushLoad();
    component.rollCreature('hero');
    const oldRoll = http.expectOne(`${path}/hero/roll`);
    fixture.componentRef.setInput('scene', { id: 'next', campaignId: 'campaign', name: 'Next' });
    fixture.detectChanges();
    expect(oldRoll.cancelled).toBe(true);
    flushLoad([], 'next');
    http.expectNone(path);
    expect(component.entries).toEqual([]);
  });
});
