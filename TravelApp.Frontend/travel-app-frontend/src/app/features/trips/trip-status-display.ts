import { TripStatus } from '../../api';

export function tripStatusLabel(status: TripStatus | null | undefined): string {
  switch (status) {
    case TripStatus.Planned: return 'Planlagt';
    case TripStatus.Started: return 'Startet';
    case TripStatus.Completed: return 'Afsluttet';
    default: return 'Ukendt status';
  }
}

export function tripStatusClass(status: TripStatus | null | undefined): string {
  switch (status) {
    case TripStatus.Started: return 'badge text-bg-warning';
    case TripStatus.Completed: return 'badge text-bg-success';
    default: return 'badge text-bg-secondary';
  }
}
