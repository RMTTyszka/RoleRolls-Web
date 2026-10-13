import { ComponentFixture, TestBed } from '@angular/core/testing';

import { PropertyByIdSelectorComponent } from './property-by-id-selector.component';
import { Campaign } from '@app/campaigns/models/campaign';
import { CampaignTemplate } from '@app/campaigns/models/campaign.template';
import { PropertyType } from '@app/campaigns/models/propertyType';

describe('PropertyByIdSelectorComponent', () => {
  let component: PropertyByIdSelectorComponent;
  let fixture: ComponentFixture<PropertyByIdSelectorComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      imports: [PropertyByIdSelectorComponent]
    })
    .compileComponents();

    fixture = TestBed.createComponent(PropertyByIdSelectorComponent);
    component = fixture.componentInstance;
    fixture.componentRef.setInput('campaign', { campaignTemplate: Object.assign(new CampaignTemplate(), {
      attributes: [{ id: 'agility', name: 'Agilidade' }]
    }) } as Campaign);
    fixture.componentRef.setInput('propertyType', [PropertyType.All]);
    fixture.detectChanges();
    await fixture.whenStable();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });

  it('loads a form value without reporting a user edit or touching the form', () => {
    const change = vi.fn();
    const touched = vi.fn();
    component.registerOnChange(change);
    component.registerOnTouched(touched);
    component.writeValue('agility');
    expect(component.value).toBe('agility');
    expect(change).not.toHaveBeenCalled();
    expect(touched).not.toHaveBeenCalled();
  });

  it('reports a selected property only once to the parent form', () => {
    const change = vi.fn();
    component.registerOnChange(change);
    component.onInput('agility');
    expect(change).toHaveBeenCalledExactlyOnceWith('agility');
  });
});
