import { Component, computed, forwardRef, input, model, ChangeDetectionStrategy } from '@angular/core';
import { SelectButtonModule } from 'primeng/selectbutton';
import { ControlValueAccessor, FormsModule, NG_VALUE_ACCESSOR, ReactiveFormsModule } from '@angular/forms';
import { Property } from '@app/models/bonuses/bonus';
import { RROption } from '@app/models/RROption';

@Component({
  selector: 'rr-advantage-select',
  imports: [SelectButtonModule, FormsModule, ReactiveFormsModule],
  templateUrl: './advantage-select.component.html',
  styleUrl: './advantage-select.component.scss',
  changeDetection: ChangeDetectionStrategy.Eager,
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => AdvantageSelectComponent),
      multi: true
    }
  ],
})
export class AdvantageSelectComponent implements ControlValueAccessor {
  public _value: Property | null = null;
  public disabled: boolean = false;
  /** Turn off where the rules do not use disadvantage. */
  public allowNegative = input(true);
  public visibleOptions = computed(() => this.allowNegative() ? this.options : this.options.filter(o => o.value >= 0));
  public options = [
    {
      label: '- V',
      value: -5,
      csClass: 'danger-color'
    } as RROption<number>,
    {
      label: '- IV',
      value: -4
    } as RROption<number>,
    {
      label: '- III',
      value: -3
    } as RROption<number>,
    {
      label: '- II',
      value: -2
    } as RROption<number>,
    {
      label: '- I',
      value: -1
    } as RROption<number>,
    {
      label: 'Normal',
      value: 0
    } as RROption<number>,
    {
      label: '+ I',
      value: 1
    } as RROption<number>,
    {
      label: '+ II',
      value: 2
    } as RROption<number>,
    {
      label: '+ III',
      value: 3
    } as RROption<number>,
    {
      label: '+ IV',
      value: 4
    } as RROption<number>,
    {
      label: '+ V',
      value: 5
    } as RROption<number>
  ];

  get value(): Property | null {
    return this._value;
  }

  set value(val: Property | null) {
    if (val !== this._value) {
      this._value = val;
      if (this.onChange) {
        this.onChange(val);
      }
      this.onTouched();
    }
  }

  onChange = (value: Property | null) => {};
  onTouched = () => {};

  onInput(value: Property): void {
    this.value = value;
    this.onChange(value);
    this.onTouched();
  }

  writeValue(value: Property | null): void {
    this.value = value;
  }

  registerOnChange(fn: (value: Property | null) => void): void {
    this.onChange = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.onTouched = fn;
  }

  setDisabledState(isDisabled: boolean): void {
    this.disabled = isDisabled;
  }

  protected readonly model = model;
}
