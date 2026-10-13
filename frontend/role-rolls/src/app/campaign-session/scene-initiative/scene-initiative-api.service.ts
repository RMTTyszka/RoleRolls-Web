import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { RR_API } from '@app/tokens/loh.api';
import { SceneInitiativeEntry } from './scene-initiative.model';

@Injectable({ providedIn: 'root' })
export class SceneInitiativeApiService {
  constructor(private readonly http: HttpClient) {}

  public getInitiative(campaignId: string, sceneId: string): Observable<SceneInitiativeEntry[]> {
    return this.http.get<SceneInitiativeEntry[]>(this.path(campaignId, sceneId));
  }

  public rollAll(campaignId: string, sceneId: string): Observable<SceneInitiativeEntry[]> {
    return this.http.post<SceneInitiativeEntry[]>(`${this.path(campaignId, sceneId)}/roll-all`, {});
  }

  public rollCreature(campaignId: string, sceneId: string, creatureId: string): Observable<SceneInitiativeEntry> {
    return this.http.post<SceneInitiativeEntry>(`${this.path(campaignId, sceneId)}/${creatureId}/roll`, {});
  }

  public removeCreature(campaignId: string, sceneId: string, creatureId: string): Observable<void> {
    return this.http.delete<void>(`${this.path(campaignId, sceneId)}/${creatureId}`);
  }

  private path(campaignId: string, sceneId: string): string {
    return `${RR_API.backendUrl}campaigns/${campaignId}/scenes/${sceneId}/initiative`;
  }
}
