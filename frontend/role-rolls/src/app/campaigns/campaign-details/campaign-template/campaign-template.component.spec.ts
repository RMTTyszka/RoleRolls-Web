import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ActivatedRoute } from '@angular/router';
import { of } from 'rxjs';
import { By } from '@angular/platform-browser';
import { CampaignTemplateComponent } from './campaign-template.component';
import { CampaignTemplate } from '@app/campaigns/models/campaign.template';
import { Campaign } from '@app/campaigns/models/campaign';
import { PropertyType } from '@app/campaigns/models/propertyType';
import { AuthenticationService } from '@app/authentication/services/authentication.service';
import { LoggerService } from '@services/logger/logger.service';
import { PropertyByIdSelectorComponent } from '@app/components/property-by-id-selector/property-by-id-selector.component';
import { RR_API } from '@app/tokens/loh.api';

describe('CampaignTemplateComponent initiative settings', () => {
  let fixture: ComponentFixture<CampaignTemplateComponent>;
  let component: CampaignTemplateComponent;
  let http: HttpTestingController;
  let campaign: Campaign;
  const auth = { isMaster: (id: string) => id === 'master' };

  beforeEach(async () => {
    vi.stubGlobal('ResizeObserver', class {
      observe() {} unobserve() {} disconnect() {}
    });
    campaign = { id: 'campaign', name: 'Campaign', masterId: 'master', isMaster: true, copy: true,
      campaignTemplateId: 'template', campaignTemplate: Object.assign(new CampaignTemplate(), {
        id: 'template', name: 'Template', iniciativePropertyId: 'agility',
        attributes: [{ id: 'agility', name: 'Agilidade' }, { id: 'intuition', name: 'Intuição' }]
      }) };
    await TestBed.configureTestingModule({
      imports: [CampaignTemplateComponent],
      providers: [provideHttpClient(), provideHttpClientTesting(),
        { provide: ActivatedRoute, useValue: { data: of({ campaign }) } },
        { provide: AuthenticationService, useValue: auth },
        { provide: LoggerService, useValue: {} }]
    }).compileComponents();
    http = TestBed.inject(HttpTestingController);
    fixture = TestBed.createComponent(CampaignTemplateComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });
  afterEach(() => {
    fixture.destroy();
    try { http.verify(); } finally { vi.unstubAllGlobals(); TestBed.resetTestingModule(); }
  });

  function flushTemplateRead() {
    http.expectOne({ method: 'GET', url: `${RR_API.backendUrl}campaign-templates/template` }).flush(campaign.campaignTemplate);
  }

  it('loads the persisted property and exposes every supported property kind', () => {
    expect(component.form.get('campaignTemplate.iniciativePropertyId')?.value).toBe('agility');
    const selector = fixture.debugElement.query(By.css('.initiative-settings rr-property-by-id-selector'))
      .componentInstance as PropertyByIdSelectorComponent;
    expect(selector.propertyType()).toEqual([PropertyType.All]);
    expect(selector.properties().map(property => property.value)).toContain('intuition');
  });

  it('persists the property using the template PUT, preserving the aggregate', async () => {
    component.form.get('campaignTemplate.iniciativePropertyId').setValue('intuition');
    const saved = component.saveInitiativeProperty();
    flushTemplateRead();
    const request = http.expectOne({ method: 'PUT', url: `${RR_API.backendUrl}campaign-templates/template` });
    expect(request.request.body.iniciativePropertyId).toBe('intuition');
    expect(request.request.body.attributes).toEqual(campaign.campaignTemplate.attributes);
    expect(request.request.body.skills).toEqual([]);
    request.flush(null);
    await saved;
    expect(campaign.campaignTemplate.iniciativePropertyId).toBe('intuition');
    expect(component.initiativeSaved).toBe(true);
  });

  it('does not clear the persisted setting when saving fails', async () => {
    component.form.get('campaignTemplate.iniciativePropertyId').setValue('intuition');
    const saved = component.saveInitiativeProperty();
    flushTemplateRead();
    http.expectOne(`${RR_API.backendUrl}campaign-templates/template`).flush({}, { status: 422, statusText: 'Invalid property' });
    await saved;
    fixture.detectChanges();
    expect(campaign.campaignTemplate.iniciativePropertyId).toBe('agility');
    expect(component.initiativeSaving).toBe(false);
    expect(fixture.nativeElement.querySelector('.initiative-settings [role="alert"]')).not.toBeNull();
  });

  it('rejects a missing property and duplicate saves', async () => {
    component.form.get('campaignTemplate.iniciativePropertyId').setValue(null);
    await component.saveInitiativeProperty();
    http.expectNone(() => true);
    component.form.get('campaignTemplate.iniciativePropertyId').setValue('agility');
    const firstSave = component.saveInitiativeProperty();
    await component.saveInitiativeProperty();
    flushTemplateRead();
    http.expectOne(`${RR_API.backendUrl}campaign-templates/template`).flush(null);
    await firstSave;
  });

  it('reads the latest template so a stale form cannot delete newly added specialties', async () => {
    const latest: CampaignTemplate = { ...campaign.campaignTemplate, skills: [{ id: 'combat', name: 'Combate', attributeId: null,
      specificSkillTemplates: [{ id: 'evasion', name: 'Evasão', skillTemplateId: 'combat', attributeTemplateId: 'agility' }] }] };
    expect(component.form.get('campaignTemplate.skills').value).toEqual([]);
    component.form.get('campaignTemplate.iniciativePropertyId').setValue('intuition');
    const saved = component.saveInitiativeProperty();
    http.expectOne({ method: 'GET', url: `${RR_API.backendUrl}campaign-templates/template` }).flush(latest);
    const request = http.expectOne({ method: 'PUT', url: `${RR_API.backendUrl}campaign-templates/template` });
    expect(request.request.body).toEqual({ ...latest, iniciativePropertyId: 'intuition' });
    request.flush(null);
    await saved;
  });

  it('offers newly created properties and removes deleted ones without a page reload', () => {
    component.attributeForm.patchValue({ id: 'new-attribute', name: 'Novo atributo' });
    component.addAttribute();
    http.expectOne({ method: 'POST', url: `${RR_API.backendUrl}campaigns/campaign/attributes` }).flush(null);
    fixture.detectChanges();
    const selector = fixture.debugElement.query(By.css('.initiative-settings rr-property-by-id-selector'))
      .componentInstance as PropertyByIdSelectorComponent;
    expect(selector.properties().map(property => property.value)).toContain('new-attribute');
    component.removeAttribute(component.attributes.controls[2], 2);
    http.expectOne({ method: 'DELETE', url: `${RR_API.backendUrl}campaigns/campaign/attributes/new-attribute` }).flush(null);
    fixture.detectChanges();
    expect(selector.properties().map(property => property.value)).not.toContain('new-attribute');
  });

  it('keeps default templates and non-master settings read-only', async () => {
    campaign.campaignTemplate.default = true;
    component.init();
    fixture.detectChanges();
    expect(component.form.get('campaignTemplate.iniciativePropertyId').disabled).toBe(true);
    await component.saveInitiativeProperty();
    campaign.campaignTemplate.default = false;
    campaign.masterId = 'other-master';
    component.init();
    await component.saveInitiativeProperty();
    http.expectNone(() => true);
  });

  it('does not apply an old save result to another campaign', async () => {
    component.form.get('campaignTemplate.iniciativePropertyId').setValue('intuition');
    const saved = component.saveInitiativeProperty();
    const nextCampaign: Campaign = { ...campaign, id: 'next', campaignTemplate: { ...campaign.campaignTemplate, id: 'next-template' } };
    component.campaign = nextCampaign;
    component.init();
    flushTemplateRead();
    http.expectOne({ method: 'PUT', url: `${RR_API.backendUrl}campaign-templates/template` }).flush(null);
    await saved;
    expect(nextCampaign.campaignTemplate.iniciativePropertyId).toBe('agility');
    expect(component.initiativeSaved).toBe(false);
  });
});
