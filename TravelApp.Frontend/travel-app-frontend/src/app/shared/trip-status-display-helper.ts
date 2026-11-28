import { TripStatus } from '../api';

export function tripStatusLabel(status: TripStatus | null | undefined): string {
  const tripIsStarted = status === TripStatus.Started;
  const tripIsCompleted = status === TripStatus.Completed;

  if (tripIsStarted) {
    return 'Startet';
  }

  if (tripIsCompleted) {
    return 'Afsluttet';
  }

  return 'Planlagt';
}

export function tripStatusClass(status: TripStatus | null | undefined): string {
  const tripIsStarted = status === TripStatus.Started;
  const tripIsCompleted = status === TripStatus.Completed;

  if (tripIsStarted) {
    return 'badge text-bg-warning';
  }

  if (tripIsCompleted) {
    return 'badge text-bg-success';
  }

  return 'badge text-bg-secondary';
}
