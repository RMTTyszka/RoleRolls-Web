import { TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { firstValueFrom } from 'rxjs';
import { RR_API } from '@app/tokens/loh.api';
import { SceneInitiativeApiService } from './scene-initiative-api.service';

describe('SceneInitiativeApiService', () => {
  let service: SceneInitiativeApiService;
  let http: HttpTestingController;
  const path = `${RR_API.backendUrl}campaigns/campaign/scenes/scene/initiative`;
  const entry = { creatureId: 'hero', creatureName: 'Hero', position: 1, score: 18, propertyValue: 3, diceResults: [7, 18, 2, 14] };

  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
    service = TestBed.inject(SceneInitiativeApiService);
    http = TestBed.inject(HttpTestingController);
  });
  afterEach(() => http.verify());

  it('loads the persisted initiative list', async () => {
    const result = firstValueFrom(service.getInitiative('campaign', 'scene'));
    http.expectOne({ method: 'GET', url: path }).flush([entry]);
    expect(await result).toEqual([entry]);
  });

  it('rolls all creatures on the server without sending client dice', async () => {
    const result = firstValueFrom(service.rollAll('campaign', 'scene'));
    const request = http.expectOne({ method: 'POST', url: `${path}/roll-all` });
    expect(request.request.body).toEqual({});
    request.flush([entry]);
    expect(await result).toEqual([entry]);
  });

  it('uses the single-creature route and response contract', async () => {
    const result = firstValueFrom(service.rollCreature('campaign', 'scene', 'hero'));
    http.expectOne({ method: 'POST', url: `${path}/hero/roll` }).flush(entry);
    expect(await result).toEqual(entry);
  });

  it('removes only the initiative entry, not the creature from the scene', async () => {
    const result = firstValueFrom(service.removeCreature('campaign', 'scene', 'hero'));
    http.expectOne({ method: 'DELETE', url: `${path}/hero` }).flush(null);
    expect(await result).toBeNull();
  });
});
