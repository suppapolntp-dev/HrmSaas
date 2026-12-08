import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  HostListener,
  computed,
  inject,
  input,
  output,
  signal,
  viewChild,
} from '@angular/core';
import { ThemeMode } from '../theme/theme.service';

export interface TopNavbarSearchItem {
  label: string;
  groupLabel: string;
  route: string;
  keywords: readonly string[];
}

@Component({
  selector: 'app-top-navbar',
  standalone: true,
  templateUrl: './top-navbar.component.html',
  styleUrl: './top-navbar.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class TopNavbarComponent {
  private readonly hostRef = inject(ElementRef<HTMLElement>);

  readonly enableApiToggle = input<boolean>(false);
  readonly isApiEnabled = input<boolean>(true);
  readonly theme = input<ThemeMode>('light');
  readonly isLoggingOut = input<boolean>(false);
  readonly breadcrumbGroup = input<string | null>(null);
  readonly breadcrumbPage = input<string | null>(null);
  readonly searchableItems = input<readonly TopNavbarSearchItem[]>([]);
  readonly userName = input<string>('');
  readonly userEmail = input<string>('');
  readonly userEmployeeCode = input<string | null>(null);
  readonly userInitials = input<string>('U');
  readonly profileRoute = input<string>('/portal/dashboard');

  readonly mobileNavToggle = output<void>();
  readonly apiToggle = output<void>();
  readonly themeToggle = output<void>();
  readonly navigateRoute = output<string>();
  readonly logout = output<void>();

  readonly globalSearchInput = viewChild<ElementRef<HTMLInputElement>>('globalSearchInput');

  readonly searchQuery = signal('');
  readonly isSearchOpen = signal(false);
  readonly activeSearchIndex = signal(0);
  readonly isProfileMenuOpen = signal(false);

  readonly filteredSearchItems = computed<readonly TopNavbarSearchItem[]>(() => {
    const items = this.searchableItems();
    const q = this.searchQuery().trim().toLowerCase();
    if (q.length === 0) {
      return items.slice(0, 6);
    }

    const matched: TopNavbarSearchItem[] = [];
    for (const item of items) {
      const inLabel = item.label.toLowerCase().includes(q);
      const inGroup = item.groupLabel.toLowerCase().includes(q);
      const inRoute = item.route.toLowerCase().includes(q);
      const inKeywords = item.keywords.some((k) => k.toLowerCase().includes(q));
      if (inLabel || inGroup || inRoute || inKeywords) {
        matched.push(item);
      }
      if (matched.length >= 8) {
        break;
      }
    }
    return matched;
  });

  readonly autocompleteHint = computed<string>(() => {
    const q = this.searchQuery().trim();
    if (q.length === 0) {
      return '';
    }
    const first = this.filteredSearchItems()[0];
    if (!first) {
      return '';
    }
    if (first.label.toLowerCase().startsWith(q.toLowerCase())) {
      return first.label;
    }
    return '';
  });

  onSearchFocus(): void {
    this.isSearchOpen.set(true);
    this.isProfileMenuOpen.set(false);
    this.activeSearchIndex.set(0);
  }

  onSearchInput(event: Event): void {
    const target = event.target as HTMLInputElement;
    this.searchQuery.set(target.value);
    this.isSearchOpen.set(true);
    this.activeSearchIndex.set(0);
  }

  onSearchKeydown(event: KeyboardEvent): void {
    const results = this.filteredSearchItems();
    if (event.key === 'Escape') {
      this.isSearchOpen.set(false);
      return;
    }
    if (event.key === 'Tab' && results.length > 0 && this.searchQuery().trim().length > 0) {
      event.preventDefault();
      this.searchQuery.set(results[0].label);
      this.activeSearchIndex.set(0);
      return;
    }
    if (event.key === 'ArrowDown' && results.length > 0) {
      event.preventDefault();
      this.isSearchOpen.set(true);
      this.activeSearchIndex.set((this.activeSearchIndex() + 1) % results.length);
      return;
    }
    if (event.key === 'ArrowUp' && results.length > 0) {
      event.preventDefault();
      this.isSearchOpen.set(true);
      this.activeSearchIndex.set((this.activeSearchIndex() - 1 + results.length) % results.length);
      return;
    }
    if (event.key === 'Enter' && results.length > 0) {
      event.preventDefault();
      const idx = Math.min(this.activeSearchIndex(), results.length - 1);
      this.selectSearchItem(results[idx]);
    }
  }

  selectSearchItem(item: TopNavbarSearchItem): void {
    this.isSearchOpen.set(false);
    this.searchQuery.set('');
    this.navigateRoute.emit(item.route);
  }

  clearSearch(): void {
    this.searchQuery.set('');
    this.activeSearchIndex.set(0);
    this.globalSearchInput()?.nativeElement.focus();
  }

  toggleProfileMenu(): void {
    this.isProfileMenuOpen.set(!this.isProfileMenuOpen());
    if (this.isProfileMenuOpen()) {
      this.isSearchOpen.set(false);
    }
  }

  onSelectProfile(): void {
    this.isProfileMenuOpen.set(false);
    this.navigateRoute.emit(this.profileRoute());
  }

  onSelectSettings(): void {
    this.isProfileMenuOpen.set(false);
    this.navigateRoute.emit('/settings/theme');
  }

  onSelectLogout(): void {
    this.isProfileMenuOpen.set(false);
    this.logout.emit();
  }

  @HostListener('document:keydown', ['$event'])
  onDocumentKeydown(event: KeyboardEvent): void {
    if ((event.ctrlKey || event.metaKey) && event.key.toLowerCase() === 'k') {
      event.preventDefault();
      this.isProfileMenuOpen.set(false);
      this.isSearchOpen.set(true);
      this.globalSearchInput()?.nativeElement.focus();
    }
  }

  @HostListener('document:click', ['$event'])
  onDocumentClick(event: MouseEvent): void {
    if (!this.hostRef.nativeElement.contains(event.target as Node)) {
      this.isSearchOpen.set(false);
      this.isProfileMenuOpen.set(false);
    }
  }
}
