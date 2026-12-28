import { HttpClient } from '@angular/common/http';
import { Injectable } from '@angular/core';
import { Observable } from 'rxjs';
import { Expansion } from '@app/models/expansions/expansion';
import { RR_API } from '@app/tokens/loh.api';

@Injectable({
  providedIn: 'root'
})
export class ExpansionsService {
  constructor(private http: HttpClient) {
  }

  private path(campaignId: string): string {
    return `${RR_API.backendUrl}campaigns/${campaignId}/expansions`;
  }

  public getList(campaignId: string): Observable<Expansion[]> {
    return this.http.get<Expansion[]>(this.path(campaignId));
  }

  public setActive(campaignId: string, expansionId: string, active: boolean): Observable<void> {
    const url = `${this.path(campaignId)}/${expansionId}`;
    return active ? this.http.put<void>(url, {}) : this.http.delete<void>(url);
  }
}
