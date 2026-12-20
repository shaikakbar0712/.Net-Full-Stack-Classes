import { Pipe, PipeTransform } from '@angular/core';

@Pipe({
  name: 'runtimeFormat',
  standalone: true,
})
export class RuntimeFormatPipe implements PipeTransform {
  transform(runtime: number | null | undefined): string {
    if (!runtime) return 'Not Available';

    const hours = Math.floor(runtime / 60);
    const minutes = runtime % 60;

    if (hours === 0) return `${minutes} minutes`;
    if (minutes === 0) return `${hours} hour${hours > 1 ? 's' : ''}`;

    return `${hours}h ${minutes}m`;
  }
}
