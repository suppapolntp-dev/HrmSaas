import {
  AfterViewInit,
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  ElementRef,
  effect,
  inject,
  input,
  output,
  signal,
  viewChild,
} from '@angular/core';
import * as L from 'leaflet';
import {
  SelectDropdownComponent,
  SelectDropdownOption,
} from '../../../../shared/ui/select-dropdown/select-dropdown.component';
import { BranchDto } from '../../models/organization.models';

@Component({
  selector: 'app-branch-map-view',
  standalone: true,
  imports: [SelectDropdownComponent],
  templateUrl: './branch-map-view.component.html',
  styleUrl: './branch-map-view.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class BranchMapViewComponent implements AfterViewInit {
  private readonly destroyRef = inject(DestroyRef);

  readonly branches = input.required<BranchDto[]>();
  readonly searchQuery = input<string>('');

  readonly searchChange = output<string>();
  readonly editBranch = output<BranchDto>();

  readonly mapContainer = viewChild<ElementRef<HTMLDivElement>>('mapContainer');
  readonly selectedBranchId = signal<string | null>(null);

  private map: L.Map | null = null;
  private markersLayer: L.LayerGroup | null = null;

  constructor() {
    effect(() => {
      const list = this.filteredBranches();
      const currentSelected = this.selectedBranchId();

      if (list.length > 0 && (!currentSelected || !list.some((b) => b.id === currentSelected))) {
        this.selectedBranchId.set(list[0].id);
      } else if (list.length === 0) {
        this.selectedBranchId.set(null);
      }

      this.syncMapLayers(list, this.selectedBranchId());
    });

    this.destroyRef.onDestroy(() => {
      if (this.map) {
        this.map.remove();
        this.map = null;
      }
    });
  }

  filteredBranches(): BranchDto[] {
    const q = this.searchQuery().trim().toLowerCase();
    if (q.length === 0) {
      return this.branches();
    }
    return this.branches().filter(
      (b) => b.code.toLowerCase().includes(q) || b.name.toLowerCase().includes(q),
    );
  }

  selectedBranch(): BranchDto | null {
    const id = this.selectedBranchId();
    if (!id) {
      return null;
    }
    return this.filteredBranches().find((b) => b.id === id) ?? null;
  }

  branchDropdownOptions(): SelectDropdownOption[] {
    return this.filteredBranches().map((branch) => ({
      value: branch.id,
      label: `${branch.code} · ${branch.name} · รัศมี ${branch.geofenceRadiusMeters} ม.`,
    }));
  }

  onSelectBranchById(branchId: string): void {
    const found = this.filteredBranches().find((b) => b.id === branchId);
    if (found) {
      this.selectBranch(found);
    }
  }

  ngAfterViewInit(): void {
    const container = this.mapContainer()?.nativeElement;
    if (!container) {
      return;
    }

    try {
      const first = this.selectedBranch();
      const centerLat = first ? first.latitude : 13.7563;
      const centerLng = first ? first.longitude : 100.5018;

      this.map = L.map(container, {
        center: [centerLat, centerLng],
        zoom: 14,
        zoomControl: false,
      });

      L.control.zoom({ position: 'topright' }).addTo(this.map);

      L.tileLayer('https://tile.openstreetmap.org/{z}/{x}/{y}.png', {
        attribution: '&copy; OpenStreetMap contributors',
        maxZoom: 19,
      }).addTo(this.map);

      this.markersLayer = L.layerGroup().addTo(this.map);
      this.syncMapLayers(this.filteredBranches(), this.selectedBranchId());
    } catch {
      // Fallback cleanly in headless/test environments without full DOM layout
      this.map = null;
    }
  }

  selectBranch(branch: BranchDto): void {
    this.selectedBranchId.set(branch.id);
    if (this.map) {
      this.map.flyTo([branch.latitude, branch.longitude], 15, { duration: 0.5 });
    }
  }

  private syncMapLayers(list: BranchDto[], activeId: string | null): void {
    if (!this.map || !this.markersLayer) {
      return;
    }

    this.markersLayer.clearLayers();

    for (const branch of list) {
      const isSelected = branch.id === activeId;
      const pinHtml = `<span class="branch-map-pin${isSelected ? ' is-selected' : ''}"></span>`;
      const icon = L.divIcon({
        className: 'branch-pin-wrapper',
        html: pinHtml,
        iconSize: [24, 24],
        iconAnchor: [12, 12],
      });

      const marker = L.marker([branch.latitude, branch.longitude], { icon });
      marker.on('click', () => this.selectBranch(branch));
      marker.bindTooltip(`${branch.code} · ${branch.name}`, { direction: 'top', offset: [0, -10] });
      marker.addTo(this.markersLayer);

      const circle = L.circle([branch.latitude, branch.longitude], {
        radius: branch.geofenceRadiusMeters,
        color: isSelected ? '#f97316' : '#64748b',
        weight: isSelected ? 2 : 1,
        fillColor: isSelected ? '#f97316' : '#94a3b8',
        fillOpacity: isSelected ? 0.16 : 0.08,
      });
      circle.addTo(this.markersLayer);
    }
  }
}
