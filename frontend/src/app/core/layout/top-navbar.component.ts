import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { ThemeMode } from '../theme/theme.service';

@Component({
  selector: 'app-top-navbar',
  standalone: true,
  templateUrl: './top-navbar.component.html',
  styleUrl: './top-navbar.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class TopNavbarComponent {
  readonly enableApiToggle = input<boolean>(false);
  readonly isApiEnabled = input<boolean>(true);
  readonly theme = input<ThemeMode>('light');
  readonly isLoggingOut = input<boolean>(false);
  readonly breadcrumbGroup = input<string | null>(null);
  readonly breadcrumbPage = input<string | null>(null);

  readonly mobileNavToggle = output<void>();
  readonly apiToggle = output<void>();
  readonly themeToggle = output<void>();
  readonly logout = output<void>();
}
