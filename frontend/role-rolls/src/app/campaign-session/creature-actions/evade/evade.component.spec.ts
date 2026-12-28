import { signal } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { of, Subject } from 'rxjs';

import { CampaignSessionService } from '@app/campaign-session/campaign-session.service';
import { CampaignsService } from '@app/campaigns/services/campaigns.service';
import { WeaponCategory } from '@app/models/itens/ItemTemplateModel';
import { EvadeComponent } from './evade.component';

describe('EvadeComponent', () => {
  const setup = (equipment: object) => {
    const sent: any[] = [];
    TestBed.configureTestingModule({
      imports: [EvadeComponent],
      providers: [
        { provide: CampaignSessionService, useValue: {
          monsters: signal([{ id: 'orc', name: 'Orc', equipment }]), heroes: signal([]), heroTookDamage: new Subject<void>()
        } },
        { provide: CampaignsService, useValue: {
          getManeuvers: () => of({ maneuvers: [], stances: [] }),
          evade: (_c: string, _s: string, _d: string, input: unknown) => {
            sent.push(input);
            return of({ success: true, keptResults: [], vitalityDamage: [] });
          }
        } }
      ]
    });
    const fixture = TestBed.createComponent(EvadeComponent);
    fixture.componentRef.setInput('defender', { id: 'hero', name: 'Hero' });
    fixture.componentRef.setInput('campaign', { id: 'campaign' });
    fixture.componentRef.setInput('scene', { id: 'scene' });
    fixture.detectChanges();
    return { fixture, component: fixture.componentInstance, sent };
  };

  it('asks how an unarmed attacker fights and sends the choice', async () => {
    const { fixture, component, sent } = setup({});
    expect(fixture.nativeElement.querySelector('#evade-unarmed')).not.toBeNull();

    await component.evade();
    expect(sent).toEqual([]);

    component.unarmedCategory.set(WeaponCategory.Heavy);
    await component.evade();
    expect(sent[0].unarmedCategory).toBe(WeaponCategory.Heavy);
  });

  it('does not ask when the attacker holds a weapon in the off hand', async () => {
    const { fixture, component, sent } = setup({ offHand: { name: 'Dagger', template: {} } });
    expect(fixture.nativeElement.querySelector('#evade-unarmed')).toBeNull();
    expect(component.weapons().map(option => option.label)).toEqual(['Dagger']);

    await component.evade();
    expect(sent[0].unarmedCategory).toBeNull();
  });
});
