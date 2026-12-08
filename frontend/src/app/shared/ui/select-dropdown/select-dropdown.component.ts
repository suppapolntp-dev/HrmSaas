import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  computed,
  forwardRef,
  inject,
  input,
  output,
  signal,
} from '@angular/core';
import { ControlValueAccessor, NG_VALUE_ACCESSOR } from '@angular/forms';

export interface SelectDropdownOption {
  value: string | number;
  label: string;
  description?: string;
  disabled?: boolean;
}

@Component({
  selector: 'app-select-dropdown',
  standalone: true,
  templateUrl: './select-dropdown.component.html',
  styleUrl: './select-dropdown.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
  providers: [
    {
      provide: NG_VALUE_ACCESSOR,
      useExisting: forwardRef(() => SelectDropdownComponent),
      multi: true,
    },
  ],
  host: {
    '(document:click)': 'onDocumentClick($event)',
    '(document:keydown.escape)': 'closeMenu()',
  },
})
export class SelectDropdownComponent implements ControlValueAccessor {
  private readonly hostRef = inject(ElementRef<HTMLElement>);

  readonly options = input.required<readonly SelectDropdownOption[]>();
  readonly value = input<string | number | null | undefined>(undefined);
  readonly placeholder = input<string>('เลือก...');
  readonly size = input<'sm' | 'md'>('md');
  readonly disabled = input<boolean>(false);
  readonly searchable = input<boolean>(false);
  readonly ariaLabel = input<string>('');
  readonly inputId = input<string>('');
  readonly align = input<'left' | 'right'>('left');
  readonly invalid = input<boolean>(false);

  readonly valueChange = output<string>();

  readonly isOpen = signal(false);
  readonly searchQuery = signal('');
  readonly focusedIndex = signal(-1);
  readonly cvaValue = signal<string | number | null>(null);
  readonly isCvaBound = signal(false);
  readonly cvaDisabled = signal(false);

  private onChange: (val: string | number | null) => void = () => {};
  private onTouched: () => void = () => {};

  readonly isDisabled = computed(() => this.disabled() || this.cvaDisabled());

  readonly resolvedValue = computed<string | number | null>(() => {
    if (this.isCvaBound()) {
      return this.cvaValue();
    }
    const inputVal = this.value();
    return inputVal === undefined ? null : inputVal;
  });

  readonly selectedOption = computed<SelectDropdownOption | null>(() => {
    const current = this.resolvedValue();
    if (current === null || current === undefined) {
      return null;
    }
    const targetStr = String(current);
    for (const opt of this.options()) {
      if (String(opt.value) === targetStr) {
        return opt;
      }
    }
    return null;
  });

  readonly displayLabel = computed(() => {
    const selected = this.selectedOption();
    return selected ? selected.label : this.placeholder();
  });

  readonly filteredOptions = computed(() => {
    const list = this.options();
    const q = this.searchQuery().trim().toLowerCase();
    if (!this.searchable() || q.length === 0) {
      return list;
    }
    return list.filter(
      (opt) =>
        opt.label.toLowerCase().includes(q) ||
        (opt.description ? opt.description.toLowerCase().includes(q) : false),
    );
  });

  writeValue(val: string | number | null): void {
    this.cvaValue.set(val);
  }

  registerOnChange(fn: (val: string | number | null) => void): void {
    this.isCvaBound.set(true);
    this.onChange = fn;
  }

  registerOnTouched(fn: () => void): void {
    this.onTouched = fn;
  }

  setDisabledState(isDisabled: boolean): void {
    this.cvaDisabled.set(isDisabled);
  }

  toggleMenu(): void {
    if (this.isDisabled()) {
      return;
    }
    const next = !this.isOpen();
    this.isOpen.set(next);
    if (next) {
      this.searchQuery.set('');
      const idx = this.filteredOptions().findIndex(
        (opt) => String(opt.value) === String(this.resolvedValue() ?? ''),
      );
      this.focusedIndex.set(idx >= 0 ? idx : 0);
    } else {
      this.onTouched();
    }
  }

  closeMenu(): void {
    if (!this.isOpen()) {
      return;
    }
    this.isOpen.set(false);
    this.searchQuery.set('');
    this.onTouched();
  }

  selectOption(opt: SelectDropdownOption): void {
    if (opt.disabled) {
      return;
    }
    this.cvaValue.set(opt.value);
    this.onChange(opt.value);
    this.onTouched();
    this.valueChange.emit(String(opt.value));
    this.isOpen.set(false);
    this.searchQuery.set('');
  }

  isSelected(opt: SelectDropdownOption): boolean {
    const current = this.resolvedValue();
    if (current === null || current === undefined) {
      return false;
    }
    return String(opt.value) === String(current);
  }

  onSearchInput(event: Event): void {
    this.searchQuery.set((event.target as HTMLInputElement).value);
    this.focusedIndex.set(0);
  }

  onTriggerKeydown(event: KeyboardEvent): void {
    if (this.isDisabled()) {
      return;
    }
    const opts = this.filteredOptions();
    if (event.key === 'ArrowDown') {
      event.preventDefault();
      if (!this.isOpen()) {
        this.toggleMenu();
        return;
      }
      if (opts.length > 0) {
        this.focusedIndex.set((this.focusedIndex() + 1) % opts.length);
      }
    } else if (event.key === 'ArrowUp') {
      event.preventDefault();
      if (!this.isOpen()) {
        this.toggleMenu();
        return;
      }
      if (opts.length > 0) {
        this.focusedIndex.set((this.focusedIndex() - 1 + opts.length) % opts.length);
      }
    } else if (event.key === 'Enter' || event.key === ' ') {
      if (this.isOpen() && event.key === 'Enter') {
        event.preventDefault();
        const target = opts[this.focusedIndex()];
        if (target && !target.disabled) {
          this.selectOption(target);
        }
      } else if (!this.isOpen()) {
        event.preventDefault();
        this.toggleMenu();
      }
    }
  }

  onDocumentClick(event: MouseEvent): void {
    if (!this.isOpen()) {
      return;
    }
    const target = event.target as Node | null;
    if (target && !this.hostRef.nativeElement.contains(target)) {
      this.closeMenu();
    }
  }
}
