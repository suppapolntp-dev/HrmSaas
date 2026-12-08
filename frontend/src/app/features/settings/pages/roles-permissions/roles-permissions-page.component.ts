import { HttpErrorResponse } from '@angular/common/http';
import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  OnInit,
  computed,
  inject,
  signal,
} from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { forkJoin } from 'rxjs';
import { AuthService } from '../../../../core/auth/auth.service';
import { ProblemDetails } from '../../../../shared/models/api-response.model';
import { FormFieldComponent } from '../../../../shared/ui/form-field/form-field.component';
import { SlideDrawerComponent } from '../../../../shared/ui/slide-drawer/slide-drawer.component';
import { StateContainerComponent } from '../../../../shared/ui/state-container/state-container.component';
import { applyProblemDetailsErrors } from '../../../../shared/utils/form-error.helper';
import { extractProblemDetailsMessage } from '../../../../shared/utils/http-error.helper';
import { SettingsService } from '../../data-access/settings.service';
import { PermissionDto, RoleDto } from '../../models/settings.models';

interface PermissionGroup {
  module: string;
  permissions: PermissionDto[];
}

@Component({
  selector: 'app-roles-permissions-page',
  standalone: true,
  imports: [ReactiveFormsModule, StateContainerComponent, SlideDrawerComponent, FormFieldComponent],
  templateUrl: './roles-permissions-page.component.html',
  styleUrl: './roles-permissions-page.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class RolesPermissionsPageComponent implements OnInit {
  private readonly authService = inject(AuthService);
  private readonly settingsService = inject(SettingsService);
  private readonly formBuilder = inject(FormBuilder);
  private readonly destroyRef = inject(DestroyRef);

  readonly roles = signal<RoleDto[]>([]);
  readonly permissions = signal<PermissionDto[]>([]);
  readonly selectedRoleId = signal<string | null>(null);
  readonly draftRoleName = signal('');
  readonly draftPermissionCodes = signal<string[]>([]);
  readonly roleSearchQuery = signal('');
  readonly permissionSearchQuery = signal('');
  readonly moduleFilter = signal('');
  readonly expandedModules = signal<Set<string>>(new Set());
  readonly page = signal(1);
  readonly groupsPerPage = 4;

  readonly isLoading = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly feedbackSuccess = signal<string | null>(null);
  readonly isSavingRole = signal(false);

  readonly isCreateDrawerOpen = signal(false);
  readonly isCreating = signal(false);
  readonly createError = signal<string | null>(null);
  readonly isRoleDropdownOpen = signal(false);

  readonly selectedRoleIndex = computed(() => {
    const id = this.selectedRoleId();
    const list = this.roles();
    if (!id || list.length === 0) {
      return -1;
    }
    return list.findIndex((r) => r.id === id);
  });

  readonly canSelectPrevRole = computed(() => this.selectedRoleIndex() > 0);
  readonly canSelectNextRole = computed(() => {
    const idx = this.selectedRoleIndex();
    const list = this.roles();
    return idx >= 0 && idx < list.length - 1;
  });

  readonly visibleAvatarRoles = computed(() => {
    const list = this.roles();
    if (list.length <= 5) {
      return list;
    }
    const idx = Math.max(0, this.selectedRoleIndex());
    let start = Math.max(0, idx - 2);
    if (start + 5 > list.length) {
      start = list.length - 5;
    }
    return list.slice(start, start + 5);
  });

  readonly createRoleForm = this.formBuilder.nonNullable.group({
    code: ['', [Validators.required, Validators.maxLength(50)]],
    name: ['', [Validators.required, Validators.maxLength(120)]],
  });

  readonly filteredRoles = computed(() => {
    const q = this.roleSearchQuery().trim().toLowerCase();
    if (q.length === 0) {
      return this.roles();
    }
    return this.roles().filter(
      (r) => r.name.toLowerCase().includes(q) || r.code.toLowerCase().includes(q),
    );
  });

  readonly filteredTreeGroups = computed<PermissionGroup[]>(() => {
    const mod = this.moduleFilter().trim();
    const q = this.permissionSearchQuery().trim().toLowerCase();
    const groups: PermissionGroup[] = [];

    for (const grp of this.permissionGroups()) {
      if (mod.length > 0 && grp.module !== mod) {
        continue;
      }
      if (q.length === 0) {
        groups.push(grp);
        continue;
      }
      const matchedPerms: PermissionDto[] = [];
      const moduleMatches = grp.module.toLowerCase().includes(q);
      for (const perm of grp.permissions) {
        if (
          moduleMatches ||
          perm.code.toLowerCase().includes(q) ||
          perm.description.toLowerCase().includes(q)
        ) {
          matchedPerms.push(perm);
        }
      }
      if (matchedPerms.length > 0) {
        groups.push({ module: grp.module, permissions: matchedPerms });
      }
    }
    return groups;
  });

  isModuleExpanded(moduleName: string): boolean {
    if (this.permissionSearchQuery().trim().length > 0) {
      return true;
    }
    return this.expandedModules().has(moduleName);
  }

  toggleModuleExpand(moduleName: string): void {
    const next = new Set(this.expandedModules());
    if (next.has(moduleName)) {
      next.delete(moduleName);
    } else {
      next.add(moduleName);
    }
    this.expandedModules.set(next);
  }

  expandAllModules(): void {
    const next = new Set<string>();
    for (const grp of this.permissionGroups()) {
      next.add(grp.module);
    }
    this.expandedModules.set(next);
  }

  collapseAllModules(): void {
    this.expandedModules.set(new Set());
  }

  readonly areAllModulesExpanded = computed(() => {
    const groups = this.permissionGroups();
    return groups.length > 0 && this.expandedModules().size >= groups.length;
  });

  toggleAllModulesExpand(): void {
    if (this.areAllModulesExpanded()) {
      this.collapseAllModules();
      return;
    }
    this.expandAllModules();
  }

  toggleRoleDropdown(): void {
    this.isRoleDropdownOpen.update((open) => !open);
  }

  closeRoleDropdown(): void {
    this.isRoleDropdownOpen.set(false);
  }

  selectRoleFromDropdown(role: RoleDto): void {
    this.closeRoleDropdown();
    this.selectRole(role);
  }

  onSelectPrevRole(): void {
    const idx = this.selectedRoleIndex();
    const list = this.roles();
    if (idx > 0 && list[idx - 1]) {
      this.selectRole(list[idx - 1]);
    }
  }

  onSelectNextRole(): void {
    const idx = this.selectedRoleIndex();
    const list = this.roles();
    if (idx >= 0 && idx < list.length - 1 && list[idx + 1]) {
      this.selectRole(list[idx + 1]);
    }
  }

  getRoleBadgeCode(code: string): string {
    const clean = code.trim().toUpperCase();
    return clean.length > 0 ? clean.slice(0, 2) : 'RL';
  }

  readonly filteredPermissions = computed(() => {
    const mod = this.moduleFilter().trim();
    if (mod.length === 0) {
      return this.permissions();
    }
    return this.permissions().filter((p) => p.module === mod);
  });

  readonly allFilteredEnabled = computed(() => {
    const list = this.filteredPermissions();
    if (list.length === 0) {
      return false;
    }
    const draft = this.draftPermissionCodes();
    return list.every((p) => draft.includes(p.code));
  });

  readonly someFilteredEnabled = computed(() => {
    const list = this.filteredPermissions();
    if (list.length === 0) {
      return false;
    }
    const draft = this.draftPermissionCodes();
    let count = 0;
    for (const p of list) {
      if (draft.includes(p.code)) {
        count += 1;
      }
    }
    return count > 0 && count < list.length;
  });

  readonly selectedRole = computed(() => {
    const id = this.selectedRoleId();
    return this.roles().find((r) => r.id === id) ?? null;
  });

  readonly permissionGroups = computed<PermissionGroup[]>(() => {
    const byModule = new Map<string, PermissionDto[]>();
    for (const perm of this.permissions()) {
      const list = byModule.get(perm.module) ?? [];
      list.push(perm);
      byModule.set(perm.module, list);
    }

    const groups: PermissionGroup[] = [];
    for (const [moduleName, list] of byModule.entries()) {
      groups.push({ module: moduleName, permissions: list });
    }
    return groups;
  });

  ngOnInit(): void {
    this.loadRbac();
  }

  loadRbac(): void {
    this.isLoading.set(true);
    this.errorMessage.set(null);

    forkJoin({
      roles: this.settingsService.getRoles(),
      permissions: this.settingsService.getPermissions(),
    })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (res) => {
          this.roles.set(res.roles);
          this.permissions.set(res.permissions);
          this.collapseAllModules();
          if (res.roles.length > 0) {
            const existing = res.roles.find((r) => r.id === this.selectedRoleId()) ?? res.roles[0];
            this.selectRole(existing);
          } else {
            this.selectedRoleId.set(null);
            this.draftPermissionCodes.set([]);
          }
          this.isLoading.set(false);
        },
        error: (err: unknown) => {
          this.roles.set([]);
          this.permissions.set([]);
          this.errorMessage.set(
            extractProblemDetailsMessage(err, 'ไม่สามารถโหลดข้อมูลบทบาทและสิทธิ์ได้'),
          );
          this.isLoading.set(false);
        },
      });
  }

  selectRole(role: RoleDto): void {
    this.selectedRoleId.set(role.id);
    this.draftRoleName.set(role.name);
    this.draftPermissionCodes.set([...role.permissionCodes]);
  }

  hasDraftPermission(code: string): boolean {
    return this.draftPermissionCodes().includes(code);
  }

  toggleDraftPermission(code: string): void {
    const current = this.draftPermissionCodes();
    if (current.includes(code)) {
      this.draftPermissionCodes.set(current.filter((c) => c !== code));
    } else {
      this.draftPermissionCodes.set([...current, code]);
    }
  }

  toggleAllFilteredPermissions(): void {
    const visibleCodes = this.filteredPermissions().map((p) => p.code);
    const current = new Set(this.draftPermissionCodes());
    if (this.allFilteredEnabled()) {
      for (const code of visibleCodes) {
        current.delete(code);
      }
    } else {
      for (const code of visibleCodes) {
        current.add(code);
      }
    }
    this.draftPermissionCodes.set([...current]);
  }

  getGroupEnabledCount(group: PermissionGroup): number {
    const draft = this.draftPermissionCodes();
    let count = 0;
    for (const perm of group.permissions) {
      if (draft.includes(perm.code)) {
        count += 1;
      }
    }
    return count;
  }

  isGroupAllEnabled(group: PermissionGroup): boolean {
    return group.permissions.length > 0 && this.getGroupEnabledCount(group) === group.permissions.length;
  }

  isGroupPartiallyEnabled(group: PermissionGroup): boolean {
    const count = this.getGroupEnabledCount(group);
    return count > 0 && count < group.permissions.length;
  }

  toggleGroupPermissions(group: PermissionGroup): void {
    const current = new Set(this.draftPermissionCodes());
    if (this.isGroupAllEnabled(group)) {
      for (const perm of group.permissions) {
        current.delete(perm.code);
      }
    } else {
      for (const perm of group.permissions) {
        current.add(perm.code);
      }
    }
    this.draftPermissionCodes.set([...current]);
  }

  saveSelectedRole(): void {
    const role = this.selectedRole();
    if (!role) {
      return;
    }

    this.isSavingRole.set(true);
    this.errorMessage.set(null);
    this.feedbackSuccess.set(null);

    this.settingsService
      .updateRole(role.id, {
        name: this.draftRoleName().trim() || role.name,
        permissionCodes: this.draftPermissionCodes(),
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (updated) => {
          this.isSavingRole.set(false);
          this.roles.update((list) => list.map((r) => (r.id === updated.id ? updated : r)));
          this.selectRole(updated);
          this.feedbackSuccess.set(`บันทึกสิทธิ์ของบทบาท ${updated.name} เรียบร้อยแล้ว`);
          this.authService.refreshMe().pipe(takeUntilDestroyed(this.destroyRef)).subscribe({ error: () => {} });
        },
        error: (err: unknown) => {
          this.isSavingRole.set(false);
          this.errorMessage.set(extractProblemDetailsMessage(err, 'ไม่สามารถบันทึกสิทธิ์ของบทบาทได้'));
        },
      });
  }

  openCreateDrawer(): void {
    this.createError.set(null);
    this.createRoleForm.reset({ code: '', name: '' });
    this.isCreateDrawerOpen.set(true);
  }

  submitCreateRole(): void {
    if (this.createRoleForm.invalid) {
      this.createRoleForm.markAllAsTouched();
      return;
    }

    const raw = this.createRoleForm.getRawValue();
    this.isCreating.set(true);
    this.createError.set(null);

    this.settingsService
      .createRole({
        code: raw.code.trim().toUpperCase(),
        name: raw.name.trim(),
        permissionCodes: [],
      })
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (created) => {
          this.isCreating.set(false);
          this.isCreateDrawerOpen.set(false);
          this.roles.update((list) => [...list, created]);
          this.selectRole(created);
          this.feedbackSuccess.set(`สร้างบทบาท ${created.name} เรียบร้อยแล้ว`);
        },
        error: (err: unknown) => {
          this.isCreating.set(false);
          if (err instanceof HttpErrorResponse && err.error && typeof err.error === 'object') {
            const unmapped = applyProblemDetailsErrors(
              err.error as ProblemDetails,
              this.createRoleForm,
            );
            if (unmapped.length > 0) {
              this.createError.set(unmapped[0]);
              return;
            }
          }
          this.createError.set(extractProblemDetailsMessage(err, 'ไม่สามารถสร้างบทบาทใหม่ได้'));
        },
      });
  }
}
